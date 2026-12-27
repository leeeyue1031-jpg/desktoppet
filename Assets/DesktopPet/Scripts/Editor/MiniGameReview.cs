using PetGames;
using System;
using System.IO;
using System.Reflection;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using M=PetActivityMode;
using Object=UnityEngine.Object;

// Opt-in, editor-only review of synthetic input. Captures only the game render.
[InitializeOnLoad]
public static class MiniGameReview
{
    const string Flag="DesktopPet.MiniGameReview", Lab="Assets/DesktopPet/Scenes/MiniGamesPreview.unity";
    const string Dir="Docs/Validation/MiniGames/";
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static MiniGameReview(){
        EditorApplication.playModeStateChanged+=state=>{
            if(!SessionState.GetBool(Flag,false))return;
            if(state==PlayModeStateChange.EnteredPlayMode){
                var run=Guard(Run());
                void Tick(){
                    if(!EditorApplication.isPlaying){EditorApplication.update-=Tick;return;}
                    if(run.Current is CustomYieldInstruction wait && wait.keepWaiting)return;
                    if(run.Current is AsyncOperation op && !op.isDone)return;
                    if(!run.MoveNext())EditorApplication.update-=Tick;
                }
                EditorApplication.update+=Tick;
            }
            if(state==PlayModeStateChange.EnteredEditMode){
                SessionState.EraseBool(Flag);
                var prev=SessionState.GetString(Flag+"Prev","");
                EditorSceneManager.playModeStartScene=string.IsNullOrEmpty(prev)?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(prev);
                if(SessionState.GetBool(Flag+"Exit",false))EditorApplication.Exit(SessionState.GetInt(Flag+"Code",1));
            }
        };
    }
    public static void CommandLine()=>Start(true);
    [MenuItem("Desktop Pet/Run MiniGame Review")]
    public static void Manual()=>Start(false);
    static void Start(bool exit){
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        Directory.CreateDirectory(Dir);
        File.WriteAllText(Dir+"review.log","Unity "+Application.unityVersion+" / synthetic only"+Environment.NewLine);
        SessionState.SetBool(Flag,true);
        SessionState.SetBool(Flag+"Exit",exit);
        SessionState.SetInt(Flag+"Code",1);
        SessionState.SetString(Flag+"Prev",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene)??"");
        EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(Lab);
        EditorApplication.EnterPlaymode();
    }
    static void Record(string line)=>File.AppendAllText(Dir+"review.log",line+Environment.NewLine);
    static IEnumerator Guard(IEnumerator run){
        while(true){
            bool more;
            try{more=run.MoveNext();}
            catch(Exception e){Record("FAIL "+e);Debug.LogException(e);break;}
            if(!more){Record("PASS");SessionState.SetInt(Flag+"Code",0);break;}
            yield return run.Current;
        }
        EditorApplication.ExitPlaymode();
    }
    static void Verify(bool ok,string label){
        if(!ok)throw new InvalidOperationException(label);
        Record("OK "+label);
    }
    static void Set(object obj,string field,object value)=>obj.GetType().GetField(field,Flags).SetValue(obj,value);
    static T Get<T>(object obj,string field)=>(T)obj.GetType().GetField(field,Flags).GetValue(obj);
    static void Call(object obj,string method,params object[] args)=>obj.GetType().GetMethod(method,Flags).Invoke(obj,args);
    static IEnumerator Run(){
        yield return new WaitForSecondsRealtime(.8f);
        var d=Object.FindFirstObjectByType<DesktopInputActivity>();
        Verify(d && d.miniPreview && d.PlayingGames && d.miniSettings,"preview and settings");
        Verify(d.miniSettings.sounds.Length==6 && System.Array.TrueForAll(d.miniSettings.sounds,x=>x),"six sound cues");
        var before=JsonUtility.ToJson(d.pet.look);
        string frames="Logs/GameFrames/";
        Directory.CreateDirectory(frames);
        void Shot(string name)=>ScreenCapture.CaptureScreenshot(Dir+name+".png");
        Shot("choose");
        yield return new WaitForSecondsRealtime(.22f);
        var gameView=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
        var measured=Vector2.zero;
        var correction=Vector2.zero;
        d.PreviewPointer=p=>measured=p;
        void Click(float x,float y){
            float scale=Mathf.Min(Screen.width/960f,Screen.height/720f);
            var pixel=new Vector2((Screen.width-960*scale)*.5f+x*scale,(Screen.height-720*scale)*.5f+y*scale)+correction*scale;
            var center=gameView.position.size*.5f;
            var at=center+(pixel-new Vector2(Screen.width,Screen.height)*.5f)/EditorGUIUtility.pixelsPerPoint+new Vector2(0,10);
            foreach(var kind in new[]{EventType.MouseDown,EventType.MouseUp})
                gameView.SendEvent(new Event{type=kind,mousePosition=at,button=0,clickCount=1});
        }
        Record($"View {gameView.position.size} screen {Screen.width}x{Screen.height} dpi {EditorGUIUtility.pixelsPerPoint}");
        Click(750,378);yield return new WaitForSecondsRealtime(.32f);
        Record("UI click select "+Get<Step>(d,"screen")+" "+Get<Game>(d,"selected")+" "+measured);
        correction=new Vector2(750,378)-measured;
        if(Get<Step>(d,"screen")==Step.Rules){
            Click(802,610);yield return new WaitForSecondsRealtime(.38f);
            Record("UI click start "+Get<Step>(d,"screen")+" "+measured);
            Click(630,334);yield return new WaitForSecondsRealtime(.24f);
            Record("UI number button "+Get<string>(d,"entry")+" "+measured);
            gameView.SendEvent(new Event{type=EventType.KeyDown,keyCode=KeyCode.Alpha7,character='7'});
            gameView.SendEvent(new Event{type=EventType.KeyUp,keyCode=KeyCode.Alpha7});
            yield return new WaitForSecondsRealtime(.22f);
            Record("UI number keyboard "+Get<string>(d,"entry"));
            Click(852,490);yield return new WaitForSecondsRealtime(.19f);
            Record("UI confirm moves "+d.GameRound?.Turns);
            Verify(d.GameRound!=null && d.GameRound.Last==17 && d.GameRound.Turns==1,"GUI start, number pad, keyboard and submit");
        }
        Verify(Get<Step>(d,"screen")!=Step.Shelf,"UI clicked");
        d.PreviewPointer=null;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-miniInputOnly")>=0)yield break;
        Call(d,"Shelf");yield return new WaitForSecondsRealtime(.18f);
        foreach(var game in new[]{Game.Nine,Game.Bomb,Game.Water}){
            string tag=game.ToString();
            d.SelectGame(game);
            Set(d,"policy",PetGames.Mode.Fair);Set(d,"level",2);Set(d,"best",1);
            yield return new WaitForSecondsRealtime(.2f);
            d.NewMatch();
            var r=d.GameRound;
            yield return new WaitForSecondsRealtime(.2f);Shot(tag);yield return new WaitForSecondsRealtime(.25f);
            int i=0,done=0;
            while(i<220){
                if(r.State==Step.Human && r.Age>.45f){
                    var value=game==Game.Nine?Array.IndexOf(r.Board.Cells,0):game==Game.Bomb?(r.Bomb.Low+r.Bomb.High)/2:0;
                    if(!d.PlayValue(value) || d.PlayValue(value))throw new Exception("input gating "+tag);
                }
                if(r.State==Step.Over && ++done>14)break;
                ScreenCapture.CaptureScreenshot(frames+tag+(i++).ToString("000")+".png");
                yield return new WaitForSecondsRealtime(.10f);
            }
            Verify(r.State==Step.Over && r.Winner!=0,tag+" complete frames="+i+" moves="+r.Turns+" winner="+r.Winner);
            Shot(tag+"End");
            yield return new WaitForSecondsRealtime(.25f);
            d.NewMatch();
            Verify(d.GameRound!=r && d.GameRound.Winner==0,tag+" restart");
            d.CloseGames();yield return new WaitForSecondsRealtime(.12f);
            Verify(!d.PlayingGames && d.Mode==M.Idle,tag+" exit");
            d.OpenGames();yield return new WaitForSecondsRealtime(.15f);
        }
        d.SelectGame(Game.Nine);
        Set(d,"policy",PetGames.Mode.Trick);d.NewMatch();d.PlayValue(4);
        Verify(d.GameRound.Scheme(1),"stage theft");
        bool caught=false;
        for(int i=0;i<36;i++){
            if(!caught && d.GameRound.State==Step.Act && d.GameRound.Age>.65f){
                d.CatchPet();caught=true;
            }
            ScreenCapture.CaptureScreenshot(frames+"Catch"+i.ToString("000")+".png");
            yield return new WaitForSecondsRealtime(.1f);
        }
        Verify(caught && d.GameRound.Board.Cells[4]==1 && d.GameRound.Turns==2,"catch cancels theft and allows one legal move");
        Call(d,"Shelf");
        foreach(var move in new[]{Move.Celebrate,Move.Angry,Move.Sad,Move.Guilty,Move.Nervous,Move.Smug,Move.Shocked,Move.Cry,Move.Laugh,Move.CoverEars,Move.Beg,Move.TurnAway}){
            Call(d,"Say","",move,1f);
            yield return new WaitForSecondsRealtime(.19f);
            ScreenCapture.CaptureScreenshot(frames+"Face"+move+".png");
            yield return new WaitForSecondsRealtime(.10f);
        }
        Verify(JsonUtility.ToJson(d.pet.look)==before,"saved appearance unchanged");
        d.SelectGame(Game.Water);Set(d,"showDebug",true);yield return new WaitForSecondsRealtime(.21f);
        Shot("debug");yield return new WaitForSecondsRealtime(.28f);
        for(int n=0;n<3;n++){
            PetCatalog.Preset(d.pet.look,true,n*2);
            PetCatalog.Preset(d.pet.look,false,n==0?0:n==1?3:5);
            d.pet.look.modules[0].id=PetCatalog.Modules[0][n];d.pet.Apply();
            d.SelectGame((Game)n);d.NewMatch();
            yield return new WaitForSecondsRealtime(.28f);
            Verify(d.PlayingGames && d.pet.look.Valid(),"variant "+n);
        }
        d.CloseGames();
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/DesktopPet/Scenes/PetCreator.unity",new LoadSceneParameters(LoadSceneMode.Single));
        yield return new WaitForSecondsRealtime(.36f);
        d=Object.FindFirstObjectByType<DesktopInputActivity>();d.simulate=true;
        var ui=Object.FindFirstObjectByType<PetCreatorUI>();
        ui.editing=false;
        yield return new WaitForSecondsRealtime(.2f);
        Call(d,"Hit",31,0);
        yield return new WaitForSecondsRealtime(.22f);
        Verify(d.devices[0].activeSelf,"simulated keyboard before");
        foreach(Game game in System.Enum.GetValues(typeof(Game))){
            d.OpenGames();d.SelectGame(game);d.NewMatch();
            yield return new WaitForSecondsRealtime(.21f);
            Verify(d.Mode==M.Idle && System.Array.TrueForAll(d.devices,x=>!x.activeSelf),"desktop exclusivity "+game);
            d.CloseGames();yield return new WaitForSecondsRealtime(.09f);
            Call(d,"Hit",37,1);yield return new WaitForSecondsRealtime(.22f);
            Verify(d.devices[0].activeSelf,"desktop keyboard restored "+game);
        }
        d.OpenGames();d.SelectGame(Game.Bomb);d.NewMatch();
        yield return new WaitForSecondsRealtime(.22f);
    }
}
