using PetGames;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;
using GM=PetGames.Mode;
using Random=System.Random;

public partial class DesktopInputActivity {
    public static readonly bool GameCheck=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--games-smoke")>=0;
    System.Collections.IEnumerator CheckWindow(){
        simulate=true;creator.editing=false;
        yield return new WaitForSecondsRealtime(1.2f);
        bool ok=desktop.Active;
        Debug.Log($"MINI desktop {Screen.width}x{Screen.height} overlay={desktop.Active}");
        OpenGames();
        yield return new WaitForSecondsRealtime(.8f);
        Debug.Log($"MINI games {Screen.width}x{Screen.height} overlay={desktop.Active}");
        ok&=!desktop.Active && Screen.width>600 && Screen.height>400;
        foreach(Game kind in System.Enum.GetValues(typeof(Game))){
            SelectGame(kind);NewMatch();gameSpeed=2;
            float deadline=Time.unscaledTime+24;
            while(GameRound.Winner==0 && Time.unscaledTime<deadline){
                var r=GameRound;
                if(r.State==Step.Human)PlayValue(kind==Game.Nine?System.Array.IndexOf(r.Board.Cells,0):kind==Game.Bomb?(r.Bomb.Low+r.Bomb.High)/2:0);
                if(r.Trying)CatchPet();
                yield return null;
            }
            Debug.Log($"MINI {kind} winner={GameRound.Winner} turns={GameRound.Turns}");
            ok&=GameRound.Winner!=0 && Mode==PetActivityMode.Idle;
        }
        CloseGames();yield return new WaitForSecondsRealtime(.7f);
        Debug.Log($"MINI restored overlay={desktop.Active}");
        diary=new DailyLedger();local=System.DateTime.Now;diary.Day(local);SeedMeals(diary);
        for(int i=0;i<6;i++){
            DailyOpen(i);yield return new WaitForSecondsRealtime(i==0?.85f:.28f);
            ok&=dailyPage==i && !desktop.Active;
            if(i==2){DrawFortune();string saved=Today.fortune;DrawFortune();ok&=Today.fortune==saved && saved.Length>10;}
            Debug.Log($"DAILY view={i} isolated={simulate} managed={System.GC.GetTotalMemory(false)}");
        }
        CloseGames();yield return new WaitForSecondsRealtime(.85f);
        Debug.Log($"DAILY checks={ok} restored={desktop.Active}");
        Application.Quit(ok && desktop.Active?0:1);
    }
    public Match GameRound {get;private set;}
    public IPlayPreferences PlayPreferences {get;set;}
    public event System.Action<Game,int> RoundFinished;
    readonly Random dice=new Random();
    Camera playCam;
    PlayTable table;
    AudioSource gameSound;
    AudioListener gameListener;
    bool ownsListener,showDebug,contacts;
    Game selected;
    GM policy=GM.Daily;
    int level=1,best=3,lower=1,upper=100,revision,seenTurns;
    string entry="",noticeGame="";
    float gameTime,gameDelta,noticeEnd,manualUntil,gameSpeed=1,pressEnd,nextClick;
    Step screen;
    Move currentMove=(Move)(-1),manualMove;
    PlayableGraph replacement;
    int debugMotion;
    bool wasTracking;
    public void SelectGame(Game kind){
        selected=kind;GameRound=null;screen=Step.Rules;entry="";manualUntil=noticeEnd=pressEnd=0;
        currentMove=(Move)(-1);
    }
    public void NewMatch(bool demonstrate=false){
        SelectGame(selected);
        var config=miniSettings;
        GameRound=new Match(selected,level,policy,lower,upper,best,dice){
            AttemptChance=Mathf.Clamp01(PlayPreferences?.AttemptRate(selected,config.attemptRate)??config.attemptRate),
            Window=Mathf.Max(.5f,config.interruptWindow),ThinkTime=Mathf.Max(.2f,config.thinking),
            Penalty=Mathf.Max(.1f,config.accusationCooldown)};
        GameRound.Settled+=winner=>RoundFinished?.Invoke(selected,winner);
        ContinueRound(demonstrate && miniPreview);
    }
    public void ContinueRound(bool demo=false){
        GameRound.StartRound(demo && miniPreview);revision=-1;seenTurns=0;
        noticeEnd=pressEnd=manualUntil=0;entry="";SyncTurn();
    }
    void OnApplicationPause(bool pausedBySystem){if(pausedBySystem && GameRound!=null)GameRound.Paused=true;}
    void Shelf(){SelectGame(selected);screen=Step.Shelf;}
    void Sound(int k){
        if(gameSound && miniSettings.sounds!=null && k<miniSettings.sounds.Length && miniSettings.sounds[k])
            gameSound.PlayOneShot(miniSettings.sounds[k],.38f);
    }
    partial void BeginGames(){
        if(!miniSettings)miniSettings=ScriptableObject.CreateInstance<MiniSettings>();
        lower=Mathf.Clamp(miniSettings.min,1,499);upper=Mathf.Clamp(miniSettings.max,lower+1,500);
        gameTime=nextClick=0;wasTracking=pet.tracking;pet.tracking=false;pet.expressionClock=0;
        pet.Expression(null,null,0);
        playCam=GetComponent<Camera>();table=new PlayTable(miniSettings);
        gameSound=gameObject.AddComponent<AudioSource>();gameSound.playOnAwake=false;
        ownsListener=!FindFirstObjectByType<AudioListener>();
        if(ownsListener)gameListener=gameObject.AddComponent<AudioListener>();
        showDebug=false;contacts=false;gameSpeed=1;
        Shelf();
    }
    partial void EndGames(){
        if(deck!=null)deck.Root.gameObject.SetActive(false);dailyPage=-1;selection="";giftAt=-12;SaveDaily();ClearDailyProps();
        if(replacement.IsValid())replacement.Destroy();
        table?.Dispose();table=null;GameRound=null;
        if(gameSound)Destroy(gameSound);if(ownsListener && gameListener)Destroy(gameListener);
        if(pet)pet.tracking=wasTracking;
        for(int i=0;i<2;i++)amount[i]=0;
        currentMove=(Move)(-1);if(playCam)playCam.rect=new Rect(0,0,1,1);
        if(gameFont)Destroy(gameFont);gameLabel=null;
    }
    void Say(string words,Move move,float seconds){
        noticeGame=words;noticeEnd=gameTime+seconds;manualMove=move;manualUntil=noticeEnd;
    }
    public void CatchPet(){
        var r=GameRound;
        if(r==null || r.Paused || r.State==Step.Over || r.Cooldown>0)return;
        if(r.Accuse()){
            if(Counting){diary.now.catches++;SaveDaily();}
            Say(dice.Next(2)==0?miniSettings.caught:miniSettings.excuse,Move.Guilty,1.3f);Sound(4);SyncTurn();
        }else {Say(miniSettings.protest,Move.Angry,1.3f);Sound(3);}
    }
    public bool PlayValue(int value){
        if(GameRound==null || !GameRound.Play(value))return false;
        entry="";SyncTurn();return true;
    }
    void SyncTurn(){
        var r=GameRound;if(r==null || revision==r.Revision)return;
        revision=r.Revision;screen=r.State;
        if(r.Turns!=seenTurns){seenTurns=r.Turns;pressEnd=gameTime+.33f;Sound(selected==Game.Water?2:5);}
        if(screen==Step.Over){
            manualUntil=noticeEnd=0;Sound(r.Winner==2?3:1);
            if(selected==Game.Water)Sound(2);
        }else if(screen==Step.Scheme)Sound(4);
        else if(screen==Step.Retreat && gameTime>=noticeEnd)Say("刚刚什么也没发生～",Move.Smug,.55f);
    }
    partial void GameUpdate(){
        var r=GameRound;
        gameDelta=r!=null && r.Paused?0:Mathf.Min(.08f,Time.unscaledDeltaTime)*gameSpeed;
        gameTime+=gameDelta;pet.expressionClock=gameTime;
        if(pet.animator)pet.animator.speed=gameDelta==0?0:gameSpeed;
        if(gameDelta>0 && r!=null){
            r.Tick(gameDelta);SyncTurn();
        }
        if(Application.isFocused && Input.GetKeyDown(KeyCode.Escape)){
            if(r!=null)r.Paused=!r.Paused;
            else if(screen==Step.Rules)Shelf();else CloseGames();
        }
    }
    float Tension(){
        var r=GameRound;
        if(r==null)return 0;
        if(r.Board!=null)return r.Turns/9f;
        if(r.Drum!=null)return (6-r.Drum.Remaining)*.2f;
        int n=r.Bomb.High-r.Bomb.Low+1;
        return n>50?0:n>=20?.18f:n>=10?.36f:n>=6?.52f:n>=3?.7f:n==2?.86f:1;
    }
    Move PlanMove(){
        if(gameTime<manualUntil)return manualMove;
        var r=GameRound;
        if(r==null)return Move.SitIdle;
        if(screen==Step.Over){
            if(r.Winner==3)return Move.Relief;
            if(r.Winner==2)return r.Streak>=5?Move.Beg:r.Streak>=3?Move.Laugh:r.Streak>=2?Move.Smug:selected==Game.Water?Move.Laugh:Move.Celebrate;
            if(selected==Game.Water && r.Age<1.6f)return Move.ShakeWater;
            if(selected==Game.Nine && policy!=GM.Fair && r.Age<.82f && r.Streak<=-2)return Move.FlipBoard;
            return r.Streak<=-5?Move.Cry:r.Streak<=-3?Move.TurnAway:r.Streak<=-2?Move.Angry:Move.Sad;
        }
        if(screen==Step.Scheme)return Move.LookAround;
        if(screen==Step.Act){
            if(selected==Game.Water)return r.Trick switch{0=>Move.Peek,1 or 4=>Move.Hide,2=>Move.PretendSleep,_=>Move.Grab};
            if(selected==Game.Bomb)return r.Trick switch{0=>Move.Peek,3=>Move.Shocked,5=>Move.PretendSleep,_=>Move.Reach};
            return r.Trick switch{1=>Move.Hide,4=>Move.Beg,5=>Move.LookAround,_=>Move.Grab};
        }
        if(screen==Step.Reach)return Move.Reach;
        if(screen==Step.Retreat)return Move.Smug;
        float stress=Tension();
        if(stress>=.98f)return Move.Shocked;
        if(stress>=.79f)return selected==Game.Water?Move.CoverEyes:Move.CoverEars;
        if(stress>=.68f && selected==Game.Bomb)return Move.CoverEyes;
        if(stress>=.39f)return Move.Nervous;
        return screen==Step.Think || stress>.15f?Move.Think:Move.SitIdle;
    }
    void SwitchMotion(Move move){
        if(move==currentMove)return;
        currentMove=move;
        if(replacement.IsValid())replacement.Destroy();
        int i=(int)move;
        if(pet.animator && i>=0 && miniSettings.clips!=null && i<miniSettings.clips.Length && miniSettings.clips[i] && !miniSettings.clips[i].legacy && !miniSettings.clips[i].humanMotion){
            AnimationPlayableUtilities.PlayClip(pet.animator,miniSettings.clips[i],out replacement);
            replacement.SetTimeUpdateMode(DirectorUpdateMode.Manual);
        }
        (string eye,string mouth) e=move switch{
            Move.Celebrate or Move.Laugh or Move.PatReaction=>("smile","grin"),
            Move.Sad or Move.Beg=>("droop","pout"),Move.Cry or Move.ShakeWater=>("cry","pout"),
            Move.Angry or Move.SlamTable or Move.FlipBoard=>("angry","fang"),
            Move.Think=>("round","tinyO"),Move.Nervous=>("surprise","nervous"),
            Move.Guilty=>("squint","nervous"),Move.Shocked=>("surprise","surprise"),
            Move.LookAround or Move.Peek or Move.Smug=>("squint","smirk"),
            Move.PretendSleep or Move.CoverEyes or Move.CoverEars=>("closed","pucker"),
            Move.Relief=>("closed","smile"),Move.TurnAway=>("deadpan","deadpan"),_=>(null,null)};
        pet.Expression(e.eye,e.mouth,600,move==Move.Guilty || move==Move.Smug);
    }
    partial void GameLate(){
        if(dailyPage>=0){DailyPose();return;}
        if(table==null || !playCam)return;
        var r=GameRound;
        SwitchMotion(PlanMove());
        if(replacement.IsValid())replacement.Evaluate(gameDelta);
        FrameGame();
        float t=gameTime,w=Mathf.Sin(t*7),stress=Tension();
        float press=Mathf.Clamp01((pressEnd-t)*4);
        table.Show(selected,r,t,press);
        table.Board.localRotation=Quaternion.Euler(9+(currentMove==Move.FlipBoard?24*Mathf.Abs(w):0),0,0);
        float hide=currentMove==Move.Hide?Mathf.Sin(r==null?0:r.Progress*Mathf.PI):0;
        table.Gun.localPosition=new Vector3(hide*.98f,.81f+hide*.35f,1.18f-hide*1.6f);
        table.Gun.localRotation=Quaternion.Euler(0,hide*84,0);
        table.Bomb.localPosition=new Vector3(0,.87f,.95f+(screen==Step.Act && r.Trick==4?(1-Mathf.Cos(r.Progress*6.28f))*.14f:0));
        foreach(var j in joints)j.Save();
        if(replacement.IsValid())return;
        if(joints[3].t)joints[3].t.localScale=Vector3.Scale(joints[3].t.localScale,new Vector3(1,.96f+.014f*Mathf.Sin(t*3),1));
        joints[4].Add(0,Mathf.Sin(4*t)*(8+stress*14),0);
        float twitch=stress*13+2*w;
        joints[5].Add(0,0,twitch);joints[6].Add(0,0,-twitch);
        float swing=0,up=0,forward=0;
        switch(currentMove){
            case Move.Think:joints[2].Add(9,0,11);forward=47;break;
            case Move.LookAround:case Move.Peek:joints[2].Add(7,w*23,6);break;
            case Move.Guilty:joints[2].Add(15,0,-7);forward=32;break;
            case Move.Nervous:joints[3].Add(0,0,Mathf.Sin(t*38)*stress*3);joints[2].Add(9,0,0);break;
            case Move.CoverEyes:case Move.CoverEars:forward=122;up=currentMove==Move.CoverEyes?-25:36;break;
            case Move.Celebrate:case Move.Laugh:case Move.PatReaction:up=75+24*w;forward=33;joints[3].Add(0,0,7*w);break;
            case Move.Sad:case Move.Cry:case Move.PretendSleep:joints[2].Add(19,0,6);break;
            case Move.Smug:up=29;joints[2].Add(-9,0,6);break;
            case Move.Angry:case Move.SlamTable:case Move.FlipBoard:forward=63+24*w;joints[8].Add(22*w,0,0);break;
            case Move.Shocked:up=48;break;
            case Move.TurnAway:if(joints[10].t)joints[10].t.Rotate(Vector3.up,164,Space.World);break;
            case Move.ShakeWater:joints[2].Add(0,17*Mathf.Sin(t*28),5*w);break;
            case Move.Beg:forward=80;up=-25;break;
            case Move.Relief:swing=5*w;break;
        }
        joints[2].Add(swing,0,0);
        joints[0].Add(-forward,0,-up);joints[1].Add(-forward,0,up);
        int cell=Mathf.Clamp(r?.Planned??4,0,8);
        var target=selected==Game.Nine?table.Sockets[cell].position: selected==Game.Bomb?new Vector3(.32f,.65f,1.60f):table.Gun.position+new Vector3(-.12f,.38f,0);
        table.Aim.position=target+Vector3.up*.08f;
        bool grasp=currentMove is Move.Grab or Move.Reach or Move.Hide;
        float u=screen==Step.Reach?r.Progress:.68f;
        for(int i=0;i<2;i++){
            bool use=grasp && joints[i].t && (joints[i].t.position.x>0)==(target.x>=0);
            amount[i]=Mathf.MoveTowards(amount[i],use?Mathf.SmoothStep(0,1,u*1.6f):0,gameDelta*7);
            var hand=paws[i];var arm=joints[i].t;
            if(amount[i]<=0 || !arm || !hand)continue;
            hand.BakeMesh(baked,true);
            var palm=Vector3.LerpUnclamped(arm.position,hand.transform.TransformPoint(baked.bounds.center),1.36f);
            var to=Vector3.Lerp(palm,table.Aim.position,amount[i]);
            var local=arm.InverseTransformPoint(palm);
            float extension=Mathf.Clamp((to-arm.position).magnitude/Mathf.Max(.01f,(palm-arm.position).magnitude),.9f,2.1f);
            arm.localScale=Vector3.Scale(arm.localScale,new Vector3(1,extension,1));
            arm.rotation=Quaternion.FromToRotation(arm.TransformPoint(local)-arm.position,to-arm.position)*arm.rotation;
            arm.position+=Vector3.ClampMagnitude(to-arm.TransformPoint(local),.17f);
            palmCenter[i]=arm.TransformPoint(local);
        }
    }
}
