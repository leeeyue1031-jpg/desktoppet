using UnityEngine;
using UnityEngine.InputSystem;
using M=PetActivityMode;

public partial class DesktopInputActivity
{
    // Existing compact model: 34 movable caps. Multiple physical keys share caps.
    readonly struct Binding {
        public readonly int vk, cap;
        public readonly Key key;
        public Binding(int vk, Key key,int cap){this.vk=vk;this.key=key;this.cap=cap;}
    }
    readonly System.Collections.Generic.List<Binding> bindings=new();
    readonly MovingKey[] caps=new MovingKey[40];
    readonly bool[] held=new bool[40],physicalDown=new bool[256];
    readonly bool[] seen=new bool[40];
    readonly PawBeat[] beats={new(),new()};
    sealed class PawBeat {
        float start=-1, length;
        float attack,fall,hold,recoil;
        public float height,impact;
        public string phase="垂放";
        public void Play(float now,int key,TypingProfile.Values cfg,float ready){
            float factor=Mathf.Clamp((now-start)*4,.58f,1);
            start=now+ready;cap=key;
            attack=cfg.lift*.001f*factor;fall=cfg.strike*.001f*factor;
            hold=cfg.hold*.001f*factor;recoil=cfg.returnMs*.001f*factor;
            length=attack+fall+hold+recoil;
        }
        public void Sample(float now,TypingProfile.Values cfg){
            float t=now-start;impact=0;height=0;
            if(cap<0||t>=length){phase="准备";cap=-1;return;}
            if(t<0){phase="就位";return;}
            if(t<attack){phase="抬手";height=cfg.rise*Mathf.SmoothStep(0,1,t/attack);return;}
            t-=attack;
            if(t<fall){phase="下落";impact=Mathf.SmoothStep(0,1,t/fall);height=cfg.rise*(1-impact);return;}
            t-=fall;
            if(t<hold){phase="接触";impact=1;return;}
            float u=(t-hold)/recoil;phase="回弹";impact=1-Mathf.SmoothStep(0,1,Mathf.Min(1,u*2));
            height=cfg.bounce*Mathf.Sin(u*Mathf.PI);
        }
        public int cap=-1;
        public void Strike(float now,int index){
            length=Mathf.Clamp((now-start)*.82f,.065f,.17f);
            start=now;cap=index;
        }
        public float Amount(float now){
            if(cap<0)return 0;
            float t=(now-start)/length;
            if(t>=1){cap=-1;return 0;}
            return t<.27f?Mathf.SmoothStep(.35f,1,t/.27f):Mathf.SmoothStep(1,0,(t-.27f)/.73f);
        }
    }
    sealed class MovingKey {
        public readonly Transform t;
        readonly Vector3 origin;
        float depth,velocity;
        public MovingKey(Transform target){t=target;if(t)origin=t.localPosition;}
        public void Move(float value,float delta){
            if(!t)return;
            depth=Mathf.SmoothDamp(depth,value,ref velocity,.028f,100,delta);
            t.localPosition=origin+t.parent.InverseTransformVector(Vector3.down*.024f)*(depth*Mathf.Max(.01f,t.lossyScale.x));
        }
        public void Clear(){depth=velocity=0;if(t)t.localPosition=origin;}
    }
    partial void InitKeys(){
        int[] sizes={7,8,9,10};
        for(int r=0;r<4;r++)for(int i=0;i<sizes[r];i++)
            caps[10*r+i]=new MovingKey(Part(0,r==0&&i==3?"Space":$"Key_{r+1}_{i+1:00}"));
        void Row(string keys,int offset,int width){
            for(int i=0;i<keys.Length;i++){
                char k=keys[i];
                var physical=char.IsDigit(k)?(k=='0'?Key.Digit0:Key.Digit1+(k-'1')):Key.A+(k-'A');
                bindings.Add(new Binding(k,physical,offset+Mathf.RoundToInt(i*(width-1f)/(keys.Length-1))));
            }
        }
        Row("1234567890",30,10);Row("QWERTYUIOP",30,10);Row("ASDFGHJKL",20,9);Row("ZXCVBNM",11,6);
        void Bind(int vk,Key k,int index)=>bindings.Add(new Binding(vk,k,index));
        Bind(36,Key.Home,30);Bind(35,Key.End,39);Bind(45,Key.Insert,37);Bind(46,Key.Delete,38);
        Bind(33,Key.PageUp,37);Bind(34,Key.PageDown,38);Bind(20,Key.CapsLock,20);
        Bind(91,Key.LeftMeta,1);Bind(92,Key.RightMeta,5);
        Bind(106,Key.NumpadMultiply,37);Bind(107,Key.NumpadPlus,38);Bind(109,Key.NumpadMinus,39);
        Bind(110,Key.NumpadPeriod,36);Bind(111,Key.NumpadDivide,35);
        Bind(32,Key.Space,3);Bind(13,Key.Enter,28);Bind(8,Key.Backspace,39);Bind(9,Key.Tab,20);
        Bind(160,Key.LeftShift,10);Bind(161,Key.RightShift,17);Bind(162,Key.LeftCtrl,0);
        Bind(163,Key.RightCtrl,6);Bind(164,Key.LeftAlt,2);Bind(165,Key.RightAlt,4);
        Bind(37,Key.LeftArrow,4);Bind(38,Key.UpArrow,17);Bind(39,Key.RightArrow,6);Bind(40,Key.DownArrow,5);
        Bind(188,Key.Comma,16);Bind(190,Key.Period,17);Bind(191,Key.Slash,17);
        Bind(186,Key.Semicolon,28);Bind(222,Key.Quote,28);Bind(27,Key.Escape,30);
        Bind(189,Key.Minus,39);Bind(187,Key.Equals,39);Bind(219,Key.LeftBracket,38);
        Bind(221,Key.RightBracket,39);Bind(220,Key.Backslash,39);Bind(192,Key.Backquote,30);
        for(int i=0;i<12;i++)Bind(112+i,Key.F1+i,30+i*9/11);
        for(int i=0;i<10;i++)Bind(96+i,Key.Numpad0+i,35+i%5);
    }
    #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    static bool Down(int key)=>(GetAsyncKeyState(key)&0x8000)!=0;
    #else
    static bool Down(int key)=>false;
    #endif
    bool ActiveForTyping=>!Active(M.Gamepad) && !Active(M.Tablet);
    void Hit(int index,int side){
        if(!keyboardEnabled)return;
        if(TypeTest&&OtherWindowActive())testHits++;
        if(Counting){totals.keys++;diary.Key(local,Clock);}
        if(chestRules)EarnPaw(chestRules.keyPoints);
        if(!ActiveForTyping)return;
        sessions.Touch(M.Keyboard,tune?.idle??keyboardIdle);
        if(deck!=null&&!tune.privacy)deck.Find(index,side).pulse=.21f;
        if(!Active(M.Keyboard))return;
        if(deck==null){beats[side].Strike(sessions.Now,index);return;}
        if(tune.sound&&miniSettings&&miniSettings.sounds.Length>0){
            if(!tapAudio){tapAudio=gameObject.AddComponent<AudioSource>();tapAudio.playOnAwake=false;}
            tapAudio.PlayOneShot(miniSettings.sounds[0],.15f);
        }
        var b=beats[side];b.Play(sessions.Now,tune.privacy?0:index,tune,(1-motion[0].Weight)*tune.appear*.7f);
        if(tune.bubble&&!tune.privacy){bubbleSide=side;bubbleTime=sessions.Now+.33f;bubbleName=deck.Find(index,side).label;}
        fxAt=sessions.Now+.18f;
    }
    AudioSource tapAudio;
    float bubbleTime,fxAt;int bubbleSide;string bubbleName;
    KeyDeck deck;
    readonly bool[] pushed=new bool[256];
    void EnsureDeck(){
        if(tune==null || (deck!=null&&deck.mini==tune.mini))return;
        deck?.Dispose();deck=new KeyDeck(tune.mini,typingProfile.keyMaterial,typingProfile.ink);
        motion[0]=new PropMotion(deck.Root);
    }
    partial void Keys(){
        EnsureDeck();
        System.Array.Clear(pushed,0,pushed.Length);
        System.Array.Clear(seen,0,seen.Length);
        if(keyboardEnabled && !simulate){
            var board=Keyboard.current;
            foreach(var b in bindings){
                var control=Application.isFocused && board!=null?board[b.key]:null;
                // Layered no-activate windows can retain Unity focus while another app is typing.
                // Never select the physical state source with Application.isFocused.
                #if UNITY_STANDALONE_WIN && !UNITY_EDITOR
                bool down=Down(b.vk);
                bool pressed=!physicalDown[b.vk]&&(down||(control!=null&&control.wasPressedThisFrame&&!control.isPressed));
                #else
                bool down=control!=null?control.isPressed:Down(b.vk);
                bool pressed=!physicalDown[b.vk]&&(down||(control!=null&&control.wasPressedThisFrame));
                #endif
                physicalDown[b.vk]=down;
                if(deck!=null&&tune!=null){
                    int side=System.Array.IndexOf(typingProfile.left,b.vk)>=0?0:1;
                    if(pressed)Hit(b.vk,side);
                    if(down)pushed[deck.Find(b.vk,side).vk]=true;
                }else if(pressed)Hit(b.cap,b.vk==66?0:b.cap%10<(b.cap/10+7)/2?0:1);
                seen[b.cap]|=down;
            }
        }
        if(deck!=null&&tune!=null){
            if(Active(M.Keyboard)&&(!tune.hide||System.Array.IndexOf(pushed,true)>=0))sessions.Touch(M.Keyboard,tune.idle);
            if(tune.privacy||sessions.Now>bubbleTime)bubbleName=null;
            if(Active(M.Keyboard)||motion[0].Weight>0)deck.Animate(dt,tune,pushed);
            foreach(var b in beats)b.Sample(sessions.Now,tune);
            return;
        }
        float l=beats[0].Amount(sessions.Now),r=beats[1].Amount(sessions.Now);
        for(int i=0;i<caps.Length;i++){
            if(caps[i]==null)continue;
            held[i]=seen[i];
            if(held[i] && Active(M.Keyboard))sessions.Touch(M.Keyboard,keyboardIdle);
            float depth=held[i]?1:Mathf.Max(i==beats[0].cap?l:0,i==beats[1].cap?r:0);
            if(depth>0 || motion[0].Weight>0)caps[i].Move(depth,dt);
        }
    }
    partial void ClearInput(){
        System.Array.Clear(held,0,held.Length);
        System.Array.Clear(physicalDown,0,physicalDown.Length);
        foreach(var key in caps)key?.Clear();
        foreach(var beat in beats)beat.cap=-1;
        bubbleName=null;
    }
}
