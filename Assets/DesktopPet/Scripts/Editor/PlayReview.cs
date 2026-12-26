using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Batch entry point intentionally omits -quit so the game can run between samples.
[InitializeOnLoad]
public static class PlayReview {
    const string Flag="DesktopPet.PlayReview";
    static int sample,ready,phase,firstFrame;
    static PetPreview pet;
    static Camera camera;
    static RenderTexture target;
    static Texture2D pixels;
    static double started;
    static byte[] pose0;
    static string[] clips={"Idle","Wave","Walk"};
    static PlayReview(){if(SessionState.GetBool(Flag,false))EditorApplication.update+=Tick;}
    public static void Run(){
        EditorSceneManager.OpenScene("Assets/DesktopPet/Scenes/Preview.unity");
        SessionState.SetBool(Flag,true);
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        EditorApplication.EnterPlaymode();
    }
    static void Finish(int code){
        SessionState.EraseBool(Flag);EditorApplication.update-=Tick;EditorApplication.Exit(code);
    }
    static void Tick(){
        try{
            if(!EditorApplication.isPlaying || EditorApplication.isCompiling)return;
            if(!pet){
                pet=UnityEngine.Object.FindFirstObjectByType<PetPreview>();
                if(!pet)return;
                camera=Camera.main;target=new RenderTexture(384,384,24);
                pixels=new Texture2D(384,384,TextureFormat.RGB24,false);
                started=EditorApplication.timeSinceStartup;
                pet.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                foreach(var m in pet.meshes)m.updateWhenOffscreen=true;
                pet.animator.speed=0;
            }
            if(EditorApplication.timeSinceStartup-started>160)throw new Exception("Play mode review timed out");
            int face=sample/15,action=(sample%15)/5,frame=sample%5;
            if(phase==0){
                if(sample==120){
                    var snapshot=JsonUtility.ToJson(pet.look);
                    string path=Path.Combine(Application.temporaryCachePath,"PetReview-"+Guid.NewGuid()+".json");
                    try {
                        pet.SaveTo(path);pet.look=new PetLook();pet.LoadFrom(path);
                        if(JsonUtility.ToJson(pet.look)!=snapshot)throw new Exception("Appearance persistence mismatch");
                        pet.Undo();if(pet.look.face!="Round")throw new Exception("Undo failed");
                        pet.Redo();if(JsonUtility.ToJson(pet.look)!=snapshot)throw new Exception("Redo failed");
                    }finally{if(File.Exists(path))File.Delete(path);}
                    pet.Expression("smile","grin",.02f);firstFrame=Time.frameCount;phase=2;return;
                }
                pet.look=new PetLook();PetCatalog.Preset(pet.look,true,face%6);PetCatalog.Preset(pet.look,false,5-face%6);
                if(face>=6){
                    for(int k=0;k<pet.look.shape.Length;k++)pet.look.shape[k]=face==6?1:-1;
                    foreach(var part in pet.look.modules){part.size=face==6?.8f:-.8f;part.z=.3f;}
                }
                pet.look.modules[0].id=PetCatalog.Modules[0][face%5];pet.look.modules[1].id=PetCatalog.Modules[1][face%6];pet.look.modules[2].id=PetCatalog.Modules[2][face%6];
                pet.look.accessories[1]=PetCatalog.Accessories[1][face%4];pet.look.accessories[2]=face%2==0?"glasses":"none";
                pet.Apply();
                pet.animator.Play(clips[action],0,frame*.25f);pet.animator.Update(0);
                ready=Time.frameCount+3;phase=1;return;
            }
            if(phase==2){
                if(Time.frameCount<firstFrame+6 || pet.HasExpression)return;
                Debug.Log("PET PLAY PASS: 120 samples; 24 distinct motion sequences; save/load undo/redo and timed expression restoration passed");
                Finish(0);return;
            }
            if(Time.frameCount<ready)return;
            var center=Vector3.up*1.30f;
            camera.transform.position=center+Quaternion.Euler(0,15,0)*new Vector3(0,.6f,6);
            camera.transform.LookAt(center);
            camera.rect=new Rect(0,0,1,1);camera.targetTexture=target;camera.Render();
            RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,384,384),0,0);pixels.Apply();
            foreach(var m in pet.meshes){
                if(!m.enabled)continue;
                for(int i=0;i<m.sharedMesh.blendShapeCount;i++){
                    var key=m.sharedMesh.GetBlendShapeName(i);
                    int index=Array.IndexOf(PetCatalog.Shapes,key);
                    if(index>=0 && Mathf.Abs(m.GetBlendShapeWeight(i)-100*pet.look.Weight(index))>.01f)
                        throw new Exception("Animator changed "+m.name+" / "+key);
                }
            }
            var png=pixels.EncodeToPNG();camera.targetTexture=null;RenderTexture.active=null;
            File.WriteAllBytes("Docs/Validation/B5/"+(face>=6?(face==6?"Expanded":"Compact"):PetCatalog.Faces[face])+"-"+clips[action]+frame+".png",png);
            if(frame==0)pose0=png;
            if(frame==1 && Convert.ToBase64String(pose0)==Convert.ToBase64String(png))throw new Exception("Identical quarter-cycle render "+face+" "+clips[action]);
            sample++;phase=0;
        }catch(Exception e){Debug.LogException(e);Finish(1);}
    }
}



