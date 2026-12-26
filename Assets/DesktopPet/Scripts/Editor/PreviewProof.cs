using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;

public static class PreviewProof {
    public static void Capture(PetPreview p,Camera camera){
        var target=new RenderTexture(384,384,24);
        var texture=new Texture2D(384,384,TextureFormat.RGB24,false);
        var position=camera.transform.position;
        var rotation=camera.transform.rotation;
        var center=Vector3.up*1.30f;
        var memory=JsonUtility.ToJson(p.look);
        camera.targetTexture=target;
        void Shot(string file,float yaw=0){
            p.Apply();
            camera.transform.position=center+Quaternion.Euler(0,yaw,0)*new Vector3(0,.6f,6);
            camera.transform.LookAt(center);
            camera.Render();RenderTexture.active=target;
            texture.ReadPixels(new Rect(0,0,384,384),0,0);texture.Apply();
            File.WriteAllBytes("Docs/Validation/"+file+".png",texture.EncodeToPNG());
        }
        // Preview captures use the imported asset materials.
        var clips=AssetDatabase.LoadAllAssetsAtPath("Assets/DesktopPet/Art/Models/Vanilla.fbx").OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__")).ToDictionary(c=>c.name);
        p.animator.Rebind();p.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        p.animator.Play("Idle",0,0);p.animator.Update(0);
        for(int i=0;i<14;i++){
            for(int j=0;j<5;j++)p.look.features[j].id=PetCatalog.Features[j][i%PetCatalog.Features[j].Length];
            Shot("B3/Face"+i.ToString("00"));
        }
        p.look=new PetLook();
        for(int i=0;i<PetCatalog.Coats.Length;i++){
            PetCatalog.Coat(p.look,i);p.look.modules[0].id=i==21?"panda":i>=23?"rabbit":i<15?"cat":"dog";
            Shot("B4/Coat-"+PetCatalog.Coats[i],12);Shot("B4/Rear-"+PetCatalog.Coats[i],145);
        }
        p.look=JsonUtility.FromJson<PetLook>(memory);
        if(!p.look.Valid())throw new System.Exception("Invalid configuration round trip");
        File.WriteAllText("Assets/DesktopPet/Configs/Default.json",JsonUtility.ToJson(p.look,true));
        p.animator.Play("Idle",0,0);p.animator.Update(0);
        Shot("B5/Default");
        camera.targetTexture=null;RenderTexture.active=null;target.Release();
        Object.DestroyImmediate(texture);Object.DestroyImmediate(target);
        camera.transform.SetPositionAndRotation(position,rotation);
        Debug.Log("PET STAGE 2: 14 feature combinations, 26 front/rear coats, JSON round trip passed.");
    }
}

