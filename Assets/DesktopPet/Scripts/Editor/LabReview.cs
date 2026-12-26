using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class LabReview
{
    const string Flag="Vanilla.Labs.Play";
    const string Folder="Docs/Validation/Labs/";
    static readonly string[] Paths=Enumerable.Range(0,4).Select(AssetBrowser.ScenePath).Concat(new[]{
        "Assets/DesktopPet/Scenes/Preview.unity","Assets/DesktopPet/Scenes/GhostCatPreview.unity",
        "Assets/Scenes/PetTest.unity","Assets/Settings/Scenes/URP2DSceneTemplate.unity","Assets/DesktopPet/Scenes/DesktopPet.unity"}).ToArray();
    static int index,step,wait,errors;
    static double begin;
    static LabReview(){if(SessionState.GetBool(Flag,false))EditorApplication.update+=Tick;}
    public static void Run(){
        Environment.SetEnvironmentVariable("MOMO_TEST_SAVE_PATH",Path.Combine(Path.GetTempPath(),"LabPet-"+Guid.NewGuid()));
        AssetBrowser.Audit();
        EditorSceneManager.OpenScene(Paths[0]);SessionState.SetBool(Flag,true);
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
    }
    static void Stop(int code){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;EditorApplication.Exit(code);}
    static void Capture(Camera cam,string id){
        var prev=cam.rect;
        var rt=RenderTexture.GetTemporary(600,600,24);
        cam.rect=new Rect(0,0,1,1);cam.orthographicSize=cam.GetComponent<InspectionLab>().room==2?cam.orthographicSize:1.65f;
        cam.targetTexture=rt;
        cam.Render();
        RenderTexture.active=rt;
        var image=new Texture2D(600,600,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,600,600),0,0);image.Apply();
        File.WriteAllBytes(Folder+id+".png",image.EncodeToPNG());
        cam.targetTexture=null;cam.rect=prev;RenderTexture.active=null;
        RenderTexture.ReleaseTemporary(rt);UnityEngine.Object.DestroyImmediate(image);
    }
    static void Tick(){
        if(!EditorApplication.isPlaying || EditorApplication.isCompiling)return;
        try{
            if(begin==0){begin=EditorApplication.timeSinceStartup;wait=Time.frameCount+10;Application.logMessageReceived+=(m,s,t)=>{if(t==LogType.Exception||t==LogType.Error)errors++;};}
            if(EditorApplication.timeSinceStartup-begin>155)throw new TimeoutException();
            if(Time.frameCount<wait || SceneManager.GetActiveScene().path!=Paths[index])return;
            var lab=UnityEngine.Object.FindFirstObjectByType<InspectionLab>();
            int count=new[]{3,7,6,4,1,1,1,1,1}[index];
            if(index<4 && !lab)throw new Exception("Missing lab "+index);
            if(step>0 && lab) Capture(lab.GetComponent<Camera>(),index+"-"+step);
            if(step<count){
                if(index==0){lab.wire=step==1;lab.bones=step==2;if(step==2){PetCatalog.Preset(lab.pet.look,true,2);lab.pet.Apply();}}
                if(index==1){lab.selection=step;lab.Refresh();lab.wire=step==6;}
                if(index==2){lab.playing=false;lab.clipIndex=step/2;lab.Seek(lab.clips[lab.clipIndex].length*(step%2)*.5f);}
                if(index==3){lab.selection=new[]{2,5,1,0}[step];lab.Refresh();}
                wait=Time.frameCount+5;step++;return;
            }
            if(step<2*count){step=2*count;}
            var scene=SceneManager.GetActiveScene();
            var roots=scene.GetRootGameObjects();
            int missing=roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
            Debug.Log($"LAB REVIEW {scene.name} roots={roots.Length} missingScripts={missing} errors={errors}");
            if(missing!=0)errors+=missing;
            if(++index>=Paths.Length){Debug.Log("LAB END errors="+errors);Stop(errors==0?0:1);return;}
            step=0;wait=Time.frameCount+10;
            EditorSceneManager.LoadSceneInPlayMode(Paths[index],new LoadSceneParameters(LoadSceneMode.Single));
        }catch(Exception e){Debug.LogException(e);Stop(1);}
    }
}

