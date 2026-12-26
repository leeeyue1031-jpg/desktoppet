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
public static class CompanionReview
{
    const string Flag="DesktopPet.CompanionReview", Lab="Assets/DesktopPet/Scenes/AnimationLibraryLab.unity";
    const string Dir="Docs/Validation/Companion/";
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static CompanionReview(){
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
    [MenuItem("Desktop Pet/Run Companion Review")]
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
        yield return new WaitForSecondsRealtime(.65f);
        var d=Object.FindFirstObjectByType<DesktopInputActivity>();
        Verify(d && d.motionLab && d.lab && d.simulate,"motion library loaded in simulation");
        d.autonomous=false;
        Set(d,"anchors",false);
        Set(d,"bones",false);
        var saved=JsonUtility.ToJson(d.pet.look);
        var cam=d.GetComponent<Camera>();
        var tiny=new Texture2D(7*96,6*96,TextureFormat.RGB24,false);
        var frame=new Texture2D(420,420,TextureFormat.RGB24,false);
        Directory.CreateDirectory("Logs/CompanionFrames");
        void Capture(Texture2D output,int x,int y,int n){
            var prev=RenderTexture.active;
            var rt=RenderTexture.GetTemporary(n,n,24);
            var rect=cam.rect;
            float size=cam.orthographicSize;
            cam.targetTexture=rt;cam.rect=new Rect(0,0,1,1);
            cam.orthographicSize=1.89f;cam.backgroundColor=new Color32(185,220,211,255);
            cam.Render();RenderTexture.active=rt;
            output.ReadPixels(new Rect(0,0,n,n),x,y,false);
            cam.targetTexture=null;cam.rect=rect;cam.orthographicSize=size;RenderTexture.active=prev;
            RenderTexture.ReleaseTemporary(rt);
        }
        for(int i=0;i<DesktopInputActivity.LibraryNames.Length;i++){
            var name=DesktopInputActivity.LibraryNames[i];
            d.Perform(name,1);
            yield return new WaitForSecondsRealtime(.34f);
            if(d.CurrentMotion!=name)throw new Exception(name+" interrupted");
            Capture(tiny,i%7*96,(5-i/7)*96,96);
        }
        tiny.Apply();
        File.WriteAllBytes("Assets/DesktopPet/Resources/MotionSheet.png",tiny.EncodeToPNG());
        Verify(saved==JsonUtility.ToJson(d.pet.look),"42 motions preserve look");
        Set(d,"group",1);d.Perform("Read",6);
        yield return new WaitForSecondsRealtime(.35f);
        ScreenCapture.CaptureScreenshot(Dir+"library.png");
        yield return new WaitForSecondsRealtime(.5f);
        int id=0;
        d.paused=true;
        foreach(var name in new[]{"Wave","Run","Jump","Celebrate","Read","Struggle","LandingBounce"}){
            d.Perform(name,1.4f);
            for(int i=0;i<17;i++){
                Set(d,"step",true);
                Set(d,"reviewStep",1f/12);
                int f=Time.frameCount;
                yield return new WaitUntil(()=>Time.frameCount>=f+2);
                Capture(frame,0,0,420);frame.Apply();
                File.WriteAllBytes("Logs/CompanionFrames/"+(id++).ToString("000")+".png",frame.EncodeToPNG());
            }
        }
        Record("Game camera frames "+id);
        d.paused=false;
        Call(d,"Hit",31,0);
        yield return new WaitForSecondsRealtime(.32f);
        Verify(d.Mode==M.Keyboard && d.CurrentMotion=="Idle","keyboard interrupts");
        Call(d,"ResetAll");
        d.Perform("Read",5);
        yield return new WaitForSecondsRealtime(.36f);
        Verify(Get<PropMotion>(d,"book").root.gameObject.activeSelf,"book visible");
        d.autonomous=false;
        for(int k=0;k<3;k++){
            Call(d,"ResetAll");
            var look=d.pet.look=new PetLook();
            int limit=k==1?-1:1;
            PetCatalog.Preset(look,true,k*2);
            PetCatalog.Preset(look,false,k==0?3:k==1?0:5);
            look.modules[0].id=new[]{"dog","cat","panda"}[k];
            look.modules[1].id=new[]{"curl","dog","none"}[k];
            look.features[0].size=limit;look.shape[10]=limit;
            d.pet.Apply();
            string expected=JsonUtility.ToJson(look);
            Call(d,"MediaLevel",3);
            Call(d,"Hit",31,0);Call(d,"Hit",37,1);
            Call(d,"MouseAction",1,1f,Vector2.right*10);
            yield return new WaitForSecondsRealtime(.4f);
            Verify(d.Mode==(M.Keyboard|M.Mouse) && d.devices[3].activeSelf,"combo "+k);
            Call(d,"PadInput",4096|512,Vector2.one*.55f,Vector2.up,.8f,.3f);
            yield return new WaitForSecondsRealtime(.42f);
            Verify(d.Mode==M.Gamepad,"pad "+k);
            Call(d,"Disconnect");
            Call(d,"PenInput",new Vector2(.57f,.46f),.7f,true,false);
            yield return new WaitForSecondsRealtime(.4f);
            Verify(d.Mode==M.Tablet && JsonUtility.ToJson(d.pet.look)==expected,"pen and appearance "+k);
            var targets=Get<Vector3[]>(d,"targets");var actual=Get<Vector3[]>(d,"palmCenter");
            for(int side=0;side<2;side++){
                float error=Vector3.Distance(targets[side],actual[side]);
                Verify(error<.28f,"pen residual "+error.ToString("F3"));
            }
        }
        Call(d,"ResetAll");
        d.pet.look=new PetLook();d.pet.Apply();
        Call(d,"Habit");
        Verify(d.CurrentMotion!="Idle" && !d.devices[0].activeSelf,"autonomy without keyboard");
        d.Perform("PetReaction",.3f);
        yield return new WaitForSecondsRealtime(.55f);
        Verify(!d.pet.HasExpression,"temporary reaction expired");
        d.Perform("WatchVideo",5);
        yield return new WaitForSecondsRealtime(.35f);
        Verify(Get<PropMotion>(d,"tv").root.gameObject.activeSelf,"TV visible");
        ScreenCapture.CaptureScreenshot(Dir+"video.png");
        yield return new WaitForSecondsRealtime(.32f);
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/DesktopPet/Scenes/PetCreator.unity",new LoadSceneParameters(LoadSceneMode.Single));
        yield return new WaitForSecondsRealtime(.25f);
        d=Object.FindFirstObjectByType<DesktopInputActivity>();
        var ui=Object.FindFirstObjectByType<PetCreatorUI>();
        d.simulate=true;ui.editing=false;ui.pet.look=new PetLook();ui.pet.Apply();
        yield return new WaitForSecondsRealtime(.3f);
        Set(d,"settings",true);
        yield return new WaitForSecondsRealtime(.25f);
        ScreenCapture.CaptureScreenshot(Dir+"menu.png");
        yield return new WaitForSecondsRealtime(.45f);
        Verify(File.Exists(Dir+"menu.png"),"menu screenshot");
    }
}
