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
public static class DeviceReview
{
    const string Flag="DesktopPet.DeviceReview", Lab="Assets/DesktopPet/Scenes/InputInteractionLab.unity";
    const string Dir="Docs/Validation/Devices/";
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static DeviceReview(){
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
    [MenuItem("Desktop Pet/Run Device Review")]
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
        yield return new WaitForSecondsRealtime(.55f);
        var d=Object.FindFirstObjectByType<DesktopInputActivity>();
        Verify(d && d.lab && d.simulate && d.enabled,"simulation lab active");
        foreach(var dev in d.devices)Verify(dev && !dev.activeSelf,dev.name+" hidden at rest");
        void Invoke(string name,params object[] args)=>Call(d,name,args);
        void Shot(string name){
            Record("Game view "+name+" "+Screen.width+"x"+Screen.height+" "+d.Mode);
            var targets=Get<Vector3[]>(d,"targets");var actual=Get<Vector3[]>(d,"palmCenter");
            Record("target "+targets[0]+" "+targets[1]+" actual "+actual[0]+" "+actual[1]);
            Record("palm distances "+Vector3.Distance(targets[0],actual[0]).ToString("F3")+" "+Vector3.Distance(targets[1],actual[1]).ToString("F3"));
            for(int i=0;i<2;i++)if(d.lab)Verify(Vector3.Distance(targets[i],actual[i])<.17f,"palm target "+i);
            ScreenCapture.CaptureScreenshot(Path.GetFullPath(Dir+name+".png"));
        }
        Invoke("MediaLevel",1);
        Invoke("MouseAction",0,0f,new Vector2(30,40));
        Verify(d.Mode==M.Idle,"passive motion does not open props");
        Invoke("MediaLevel",3);
        Invoke("Hit",31,0);Invoke("Hit",37,1);
        yield return new WaitForSecondsRealtime(.26f);
        Verify(d.devices[0].activeSelf && d.devices[3].activeSelf,"music and keyboard");
        Invoke("Hit",31,0);Invoke("Hit",37,1);
        yield return null;
        Shot("keyboard");yield return new WaitForSecondsRealtime(.4f);
        Invoke("MouseAction",3,1f,Vector2.right*15);
        yield return new WaitForSecondsRealtime(.3f);
        Verify(d.Mode==(M.Mouse|M.Keyboard),"keyboard plus mouse");
        Shot("combo");yield return new WaitForSecondsRealtime(.45f);
        Invoke("PadInput",0,Vector2.one*.03f,Vector2.zero,0f,0f);
        Verify(d.Mode!=M.Gamepad,"stick drift ignored");
        Invoke("PadInput",4096|512,Vector2.one*.6f,Vector2.left,.75f,.5f);
        Invoke("Hit",31,0);
        yield return new WaitForSecondsRealtime(.38f);
        Verify(d.Mode==M.Gamepad && d.devices[3].activeSelf,"controller priority and music");
        Shot("pad");yield return new WaitForSecondsRealtime(.45f);
        Invoke("Disconnect");
        Verify(d.Mode!=M.Gamepad,"disconnected controller released");
        Invoke("MediaLevel",2);Set(d,"buds",true);
        Invoke("PenInput",new Vector2(.64f,.5f),.8f,true,false);
        Invoke("Hit",31,0);
        yield return new WaitForSecondsRealtime(.42f);
        Verify(d.Mode==M.Tablet && d.devices[4].activeSelf && !Get<bool>(d,"listening"),"tablet + paused earbuds; shortcut ignored");
        Shot("pen");yield return new WaitForSecondsRealtime(.4f);
        Invoke("PenInput",Vector2.one*.5f,0f,false,false);
        yield return new WaitForSecondsRealtime(.26f);
        Verify(Get<float>(d,"inkHeight")>.1f,"tip lifted");
        Invoke("ResetAll");
        d.keyboardIdle=.32f;Invoke("Hit",32,0);
        yield return new WaitForSecondsRealtime(.65f);
        Verify(!d.devices[0].activeSelf,"keyboard retracts");
        // Check real device availability with no recording or screenshots in this interval.
        d.keyboardEnabled=d.mouseEnabled=d.tabletEnabled=false;
        d.simulate=false;
        yield return new WaitForSecondsRealtime(2.4f);
        Record("Live availability: "+Get<string>(d,"padInfo")+" / "+Get<string>(d,"audioInfo"));
        d.simulate=true;
        yield return null;
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/DesktopPet/Scenes/PetCreator.unity",new LoadSceneParameters(LoadSceneMode.Single));
        d=Object.FindFirstObjectByType<DesktopInputActivity>();
        var ui=Object.FindFirstObjectByType<PetCreatorUI>();
        Verify(d && ui && d.enabled,"PetCreator references");
        d.simulate=true;ui.editing=true;
        yield return null;
        ui.editing=true;
        var pet=ui.pet;pet.look=new PetLook();pet.Apply();
        Set(ui,"category",11);Set(ui,"slot",3);
        pet.look.accessories[3]="witch";pet.look.TintDecoration(3,"8269AB");pet.look.SetTrim(3,"F5D77F");pet.Apply();
        yield return new WaitForSecondsRealtime(.5f);
        Shot("hat");yield return new WaitForSecondsRealtime(.35f);
        pet.look.accessories[3]="wreath";pet.look.TintDecoration(3,"EFA7A8");pet.look.SetTrim(3,"C9DDEE");pet.Apply();
        Verify(JsonUtility.FromJson<PetLook>(JsonUtility.ToJson(pet.look)).Trim(3)=="C9DDEE","accessory trim persistence");
        Set(ui,"picking",true);
        yield return new WaitForSecondsRealtime(.22f);
        Shot("picker");yield return new WaitForSecondsRealtime(.35f);
        Set(ui,"picking",false);Set(ui,"slot",0);
        pet.look.TintDecoration(0,"579C8B");pet.Apply();
        yield return new WaitForSecondsRealtime(.28f);
        Shot("decor");yield return new WaitForSecondsRealtime(.4f);
        ui.editing=false;
        yield return new WaitForSecondsRealtime(.36f);
        Verify(!d.devices[3].activeSelf && !d.devices[2].activeSelf,"no auto equipment in simulated idle");
        foreach(string name in new[]{"keyboard","combo","pad","pen","hat","picker","decor"})
            Verify(File.Exists(Dir+name+".png"),name+" captured");
    }
}
