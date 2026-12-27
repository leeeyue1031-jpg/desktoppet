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
public static class DailyReview
{
    const string Flag="DesktopPet.DailyReview", Lab="Assets/DesktopPet/Scenes/DailyFeaturesPreview.unity";
    const string Dir="Docs/Validation/Daily/";
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static DailyReview(){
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
    [MenuItem("Desktop Pet/Run Daily Review")]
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

        Verify(d&&d.PlayingGames&&d.dailyPreview&&d.lab,"isolated preview");
        d.SampleDays(365);
        Verify(d.diary.rows.Count==365,"year");
        d.DrawFortune(2);
        for(int i=0;i<7;i++){
            d.DailyOpen(i%6);
            if(i==2)Set(d,"drawAt",-10f);
            if(i==6)Set(d,"graph",3);
            if(i==3)Set(d,"result",d.diary.dishes[0]);
            if(i==5)Call(d,"Climate");
            yield return new WaitForSecondsRealtime(.4f);
            if(i==2){Set(d,"inspectionDaily",true);Call(d,"PrintDaily",d.diary.now.fortune);Verify(File.Exists("Logs/DailyCard.png"),"render texture card");}
            ScreenCapture.CaptureScreenshot(Dir+i+".png");
            yield return new WaitForSecondsRealtime(.24f);
            Verify(!d.diary.off,"view "+i);
        }
        d.DailyOpen(2);
        d.DrawFortune(0);
        for(int i=0;i<27;i++){
            ScreenCapture.CaptureScreenshot("Logs/DailyFrame"+i+".png");
            yield return new WaitForSecondsRealtime(.075f);
        }
        for(int i=0;i<3;i++){
            PetCatalog.Preset(d.pet.look,true,i*2);PetCatalog.Preset(d.pet.look,false,i*2);
            d.pet.look.modules[0].id=PetCatalog.Modules[0][i];d.pet.Apply();
            yield return new WaitForSecondsRealtime(.22f);
            Verify(d.pet.look.Valid(),"look "+i);
        }
        d.diary.online=true;d.diary.lat=31.22;d.diary.lon=121.46;
        for(int i=0;i<2;i++){
            d.simulateOffline=i==1;
            if(i==1)d.diary.cache="cached";
            d.StartCoroutine((IEnumerator)typeof(DesktopInputActivity).GetMethod("Fetch",Flags).Invoke(d,new object[]{false}));
            while(Get<bool>(d,"fetching"))yield return null;
            Record("Weather "+i+" "+Get<string>(d,"statusSky"));
            if(i==1)Verify(d.diary.cache=="cached","offline cache");
        }
        d.diary.online=false;
        d.CloseGames();
        Verify(!d.PlayingGames,"exit");
    }
}
