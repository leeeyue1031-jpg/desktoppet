using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Two independent Unity launches. Only the newly created copy is written and removed.
[InitializeOnLoad]
public static class TypingPersistenceCheck
{
    const string Flag="DesktopPet.TestTypingSettings";
    const string Record="Logs/TypingRoundTrip.txt";
    const string Prefix="Assets/DesktopPet/Configs/Typing/Check-";

    static TypingPersistenceCheck()
    {
        EditorApplication.playModeStateChanged+=state=>{
            if (!SessionState.GetBool(Flag,false)) return;
            if(state==PlayModeStateChange.EnteredPlayMode) EditorApplication.delayCall+=Exercise;
            if(state==PlayModeStateChange.EnteredEditMode){
                SessionState.EraseBool(Flag);
                var previous=SessionState.GetString(Flag+"scene","");
                EditorSceneManager.playModeStartScene=string.IsNullOrEmpty(previous)?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
                EditorApplication.Exit(SessionState.GetInt(Flag+"rc",1));
            }
        };
    }

    public static void Write()
    {
        string path=Prefix+Guid.NewGuid().ToString("N")+".asset";
        if(!AssetDatabase.CopyAsset(TypingInspector.DefaultPath,path)) throw new IOException("Could not create isolated copy");
        File.WriteAllLines(Record,new[]{path,AssetDatabase.AssetPathToGUID(path)});
        SessionState.SetBool(Flag,true);
        SessionState.SetInt(Flag+"rc",1);
        SessionState.SetString(Flag+"scene",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene)??"");
        EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(TypingInspector.ScenePath);
        EditorApplication.EnterPlaymode();
    }

    static TypingProfile Copy()
    {
        var lines=File.ReadAllLines(Record);
        if(!lines[0].StartsWith(Prefix,StringComparison.Ordinal)||!Guid.TryParseExact(Path.GetFileNameWithoutExtension(lines[0]).Substring(6),"N",out _)||
           lines[1]!=AssetDatabase.AssetPathToGUID(lines[0]))throw new IOException("Unexpected test asset");
        return AssetDatabase.LoadAssetAtPath<TypingProfile>(lines[0]);
    }

    static void Exercise()
    {
        try{
            var copy=Copy();
            var d=UnityEngine.Object.FindFirstObjectByType<DesktopInputActivity>();
            if(!d.typingPreview||!d.lab)throw new Exception("Not an isolated preview");
            d.typingProfile=copy;
            typeof(DesktopInputActivity).GetMethod("LoadTyping",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(d,null);
            var obj=new SerializedObject(copy);
            var settings=obj.FindProperty("settings");
            settings.FindPropertyRelative("yaw").floatValue=4.25f;
            settings.FindPropertyRelative("pitch").floatValue=8.5f;
            settings.FindPropertyRelative("face").floatValue=2.75f;
            settings.FindPropertyRelative("compensate").floatValue=.75f;
            settings.FindPropertyRelative("tilt").floatValue=31.5f;
            obj.ApplyModifiedProperties();
            d.TypeDemo(65);
            double deadline=EditorApplication.timeSinceStartup+0.75;
            void Check(){
                if(EditorApplication.timeSinceStartup<deadline)return;
                EditorApplication.update-=Check;
                try{
                    var deck=(KeyDeck)typeof(DesktopInputActivity).GetField("deck",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(d);
                    var camera=d.GetComponent<Camera>();
                    if(!camera.orthographic || Mathf.Abs(camera.transform.forward.y+Mathf.Sin(8.5f*Mathf.Deg2Rad))>.001f||
                        Mathf.Abs(Vector3.Angle(deck.Root.up,Vector3.up)-31.5f)>.001f)throw new Exception("Live values not applied");
                    if(!TypingInspector.SaveProfile(copy))throw new IOException("Asset dirty after save");
                    Debug.Log("PROFILE PASS live camera and deck, saved during Play");
                    SessionState.SetInt(Flag+"rc",0);
                }finally{EditorApplication.ExitPlaymode();}
            }
            EditorApplication.update+=Check;
        }catch{EditorApplication.ExitPlaymode();throw;}
    }
    public static void Reload()
    {
        var copy=Copy();
        var v=copy.settings;
        if(v.yaw!=4.25f||v.pitch!=8.5f||v.face!=2.75f||v.compensate!=.75f||v.tilt!=31.5f)throw new IOException("Saved profile mismatch");
        if(!AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(copy)))throw new IOException("Test cleanup failed");
        Debug.Log("PROFILE PASS restart yaw=4.25 pitch=8.5 face=2.75 compensation=0.75 tilt=31.5");
    }
}
