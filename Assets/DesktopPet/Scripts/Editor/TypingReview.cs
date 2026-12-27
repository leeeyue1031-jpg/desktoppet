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
public static class TypingReview
{
    const string Flag="DesktopPet.TypingReview", Lab="Assets/DesktopPet/Scenes/TypingPreview.unity";
    const string Dir="Docs/Validation/Typing/";
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static TypingReview(){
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
    [MenuItem("Desktop Pet/Run Typing Review")]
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


        Verify(d&&d.lab,"isolated rig");
        var cam=Camera.main;
        var p=new Vector3(0,1.26f,0);
        d.enabled=false;d.enabled=true;
        d.paused=true;
        for(int i=0;i<22;i++){
            if(i==0)Call(d,"Hit",21,0);
            Set(d,"step",true);
            yield return new WaitForSecondsRealtime(.04f);
            cam.transform.position=p+new Vector3(0,.63f,6);cam.transform.LookAt(p);cam.orthographic=true;cam.orthographicSize=1.84f;
            var w=Get<PropMotion[]>(d,"motion")[0].Weight;
            var arms=Get<SkinnedMeshRenderer[]>(d,"paws");
            Record("sample "+i+" visibility "+w+" mittens "+(arms[0]&&arms[1])+" palm "+Get<Vector3[]>(d,"palmCenter")[0]);
            if(i==1||i==8)ScreenCapture.CaptureScreenshot(Dir+"before"+i+".png");
        }
        yield return new WaitForSecondsRealtime(.4f);
    }
}
