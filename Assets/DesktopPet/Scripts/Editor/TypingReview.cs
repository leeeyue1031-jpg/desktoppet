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



        Verify(d&&d.typingPreview&&d.lab,"typing rig");
        string frames="Logs/TypingFrames/";Directory.CreateDirectory(frames);
        void Snap(string name)=>ScreenCapture.CaptureScreenshot(Dir+name+".png");
        var v=d.typingProfile.settings.Copy();Set(d,"tune",v);
        Snap("controls");yield return new WaitForSecondsRealtime(.25f);
        Set(d,"cleanType",true);Snap("idle");yield return new WaitForSecondsRealtime(.24f);
        v.idle=1;v.privacy=false;v.precise=v.sink=v.glow=v.bubble=true;
        for(int i=0;i<3;i++){
            var src=d.comparisons[i].settings;
            v.pitch=src.pitch;v.yaw=src.yaw;v.face=src.face;
            d.TypeDemo(65);d.TypeDemo(76);yield return new WaitForSecondsRealtime(.4f);
            Snap("ABC"[i].ToString());yield return new WaitForSecondsRealtime(.25f);
        }
        d.TypeDemo(65);yield return new WaitForSecondsRealtime(.07f);Snap("feedback");yield return new WaitForSecondsRealtime(.3f);
        v.privacy=true;d.TypeDemo(76);yield return new WaitForSecondsRealtime(.08f);Snap("privacy");yield return new WaitForSecondsRealtime(.3f);
        v.privacy=false;v.mini=true;yield return new WaitForSecondsRealtime(.26f);Snap("mini");yield return new WaitForSecondsRealtime(.25f);v.mini=false;
        for(int j=0;j<4;j++){
            int rate=new[]{2,5,12,24}[j];
            Set(d,"repeatTyping",(float)rate);yield return new WaitForSecondsRealtime(.45f);
            Verify((d.Mode&PetActivityMode.Keyboard)!=0,"typing "+rate);
        }
        Set(d,"repeatTyping",0f);
        yield return new WaitForSecondsRealtime(1.6f);
        Verify(!Get<PropMotion[]>(d,"motion")[0].root.gameObject.activeSelf,"hidden");
        for(int i=0;i<86;i++){
            if(i==3||i==13||i==23||i==33)d.TypeDemo(i%20==3?65:76);
            if(i==41)Set(d,"repeatTyping",12f);
            if(i==64)Set(d,"repeatTyping",0f);
            ScreenCapture.CaptureScreenshot(frames+i+".png");
            yield return new WaitForSecondsRealtime(.052f);
        }
        yield return new WaitForSecondsRealtime(.4f);
        Verify(d.diary==null,"no daily data");
    }
}
