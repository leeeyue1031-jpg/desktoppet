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
public static class ChestReview
{
    const string Flag="DesktopPet.ChestReview", Lab="Assets/DesktopPet/Scenes/ChestPreview.unity";
    const string Dir="Docs/Validation/Chest/";
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static ChestReview(){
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
    [MenuItem("Desktop Pet/Run Chest Review")]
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




        Verify(d&&d.chestPreview&&d.PlayingGames&&d.chestRules,"chest preview loaded");
        var cfg=d.chestRules;Verify(cfg.items.Length==30,"catalog");
        var b=d.collection;
        b.points=5000;b.boxes=5;b.misses=50;
        Call(d,"RollBag",5,-1);
        Verify(d.collection.points==0&&d.collection.boxes==0,"batch");
        Verify(cfg.Get(Get<System.Collections.Generic.List<string>>(d,"awards")[0]).rarity>=3,"pity");
        for(int i=0;i<30;i++){
            ScreenCapture.CaptureScreenshot("Logs/Gift"+i+".png");
            yield return new WaitForSecondsRealtime(.052f);
        }
        foreach(var item in cfg.items)for(int i=0;i<11;i++)d.collection.Grant(item.id);
        foreach(int index in new[]{7,13,26})Call(d,"WearItem",cfg.items[index].id);
        for(int i=0;i<5;i++){
            Call(d,"BagPage",i);if(i==3)Set(d,"confirmCraft",true);
            yield return new WaitForSecondsRealtime(.38f);
            ScreenCapture.CaptureScreenshot(Dir+i+".png");
            yield return new WaitForSecondsRealtime(.28f);
        }
        Verify(d.collection.Fuse(cfg,new System.Random(56),0)!=null,"craft");
        d.CloseGames();
        Verify(!d.PlayingGames,"exit");
    }
}
