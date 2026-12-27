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
        if(Counting){totals.keys++;diary.Key(local,Clock);}
        if(!ActiveForTyping)return;
        sessions.Touch(M.Keyboard,tune?.idle??keyboardIdle);
        if(deck!=null&&!tune.privacy)deck.Find(index,side).pulse=.145f;
        if(Active(M.Keyboard))beats[side].Strike(sessions.Now,index);
    }
    KeyDeck deck;
    readonly bool[] pushed=new bool[256];
    void EnsureDeck(){
        if(tune==null || (deck!=null&&deck.mini==tune.mini))return;
        deck?.Dispose();deck=new KeyDeck(tune.mini,typingProfile.keyMaterial);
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
                bool down=control!=null?control.isPressed:Down(b.vk);
                bool pressed=control!=null?control.wasPressedThisFrame:down&&!physicalDown[b.vk];
                physicalDown[b.vk]=down;
                if(deck!=null){
                    int side=System.Array.IndexOf(typingProfile.left,b.vk)>=0?0:1;
                    if(pressed)Hit(b.vk,side);
                    if(down)pushed[deck.Find(b.vk,side).vk]=true;
                }else if(pressed)Hit(b.cap,b.vk==66?0:b.cap%10<(b.cap/10+7)/2?0:1);
                seen[b.cap]|=down;
            }
        }
        if(deck!=null){
            if(Active(M.Keyboard)&&(!tune.hide||System.Array.IndexOf(pushed,true)>=0))sessions.Touch(M.Keyboard,tune.idle);
            if(Active(M.Keyboard)||motion[0].Weight>0)deck.Animate(dt,tune,pushed);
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
    }
}
