using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using System.Linq;

public static class BuildPreview
{
    const string Base = "Assets/DesktopPet/";
    const string Model = Base + "Art/Models/Vanilla.fbx";

    [MenuItem("Desktop Pet/Rebuild Preview")]
    public static void Generate()
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(Model);
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importBlendShapes = true;
        importer.importNormals = ModelImporterNormals.Import;
        var definitions = importer.defaultClipAnimations;
        foreach (var d in definitions)
        {
            d.name = d.name.Split('|').Last();
            d.loopTime = true;
        }
        importer.clipAnimations = definitions;
        importer.SaveAndReimport();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var pet = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Model));
        PrefabUtility.UnpackPrefabInstance(pet, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        var preview = pet.AddComponent<PetPreview>();
        preview.animator = pet.GetComponent<Animator>();
        if (!preview.animator) preview.animator = pet.AddComponent<Animator>();
        preview.meshes = pet.GetComponentsInChildren<SkinnedMeshRenderer>();
        var controllerPath = Base + "Animations/Pet.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (!controller) controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        if (controller.layers.Length == 0) controller.AddLayer("Base Layer");
        var machine = controller.layers[0].stateMachine;
        foreach (var child in machine.states) machine.RemoveState(child.state);
        var clips = AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__")).ToArray();
        foreach (var name in new[]{"Idle","Wave","Walk"})
        {
            var state = machine.AddState(name);
            var imported = clips.Single(c=>c.name==name);
            var motion = Object.Instantiate(imported);
            motion.name = name;
            // Appearance is player-owned. Blender bakes zero-valued morph curves into every take.
            foreach (var binding in AnimationUtility.GetCurveBindings(motion))
                if (binding.type==typeof(SkinnedMeshRenderer) && binding.propertyName.StartsWith("blendShape."))
                    AnimationUtility.SetEditorCurve(motion,binding,null);
            string motionPath=Base+"Animations/"+name+".anim";
            var existing=AssetDatabase.LoadAssetAtPath<AnimationClip>(motionPath);
            if(existing){
                EditorUtility.CopySerialized(motion,existing);
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(motion);
            }else{
                AssetDatabase.CreateAsset(motion,motionPath);
                existing=motion;
            }
            state.writeDefaultValues=false;
            state.motion=existing;
            if(name=="Idle") machine.defaultState=state;
        }
        preview.animator.runtimeAnimatorController = controller;
        foreach (var mesh in preview.meshes)
        {
            var source = mesh.sharedMaterial;
            string path = Base + "Art/Materials/" + source.name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat)
            {
                mat = new Material(Shader.Find("DesktopPet/Paper"));
                AssetDatabase.CreateAsset(mat,path);
            }
            var palette = new System.Collections.Generic.Dictionary<string,Color32> {
                {"Vanilla",new Color32(253,232,205,255)}, {"Apricot",new Color32(251,182,165,255)},
                {"Cocoa",new Color32(88,62,46,255)}, {"Honey",new Color32(255,202,82,255)},
                {"Peach",new Color32(255,208,191,255)}
            };
            mat.color = palette.TryGetValue(source.name,out var tint) ? (Color)tint : source.color;
            EditorUtility.SetDirty(mat);
            mesh.sharedMaterial = mat;
        }
        var atlasPath=Base+"Art/Textures/Features.png";
        var ti=(TextureImporter)AssetImporter.GetAtPath(atlasPath);
        ti.sRGBTexture=false;
        ti.mipmapEnabled=false;
        ti.npotScale=TextureImporterNPOTScale.None;
        ti.textureCompression=TextureImporterCompression.Uncompressed;
        ti.SaveAndReimport();
        preview.atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(atlasPath);
        preview.Apply();
        PrefabUtility.SaveAsPrefabAssetAndConnect(pet,Base+"Prefabs/Vanilla.prefab",InteractionMode.AutomatedAction);
        var camera = new GameObject("Preview Camera").AddComponent<Camera>();
        camera.tag="MainCamera";
        var bounds = new Bounds();
        bool first=true;
        foreach(var m in preview.meshes.Where(m=>m.enabled))
        {
            if(first) bounds=m.bounds;
            else bounds.Encapsulate(m.bounds);
            first=false;
        }
        camera.transform.position=bounds.center+new Vector3(0,.38f,5)*bounds.size.y;
        camera.transform.LookAt(bounds.center);
        camera.orthographic=true;
        camera.orthographicSize=bounds.size.y*.64f;
        camera.nearClipPlane=.01f;
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=new Color(.96f,.93f,.90f);
        EditorSceneManager.SaveScene(scene,Base+"Scenes/Preview.unity");
        AssetDatabase.SaveAssets();
        PreviewProof.Capture(preview,camera);
        EditorSceneManager.OpenScene(Base+"Scenes/Preview.unity");
    }
}




