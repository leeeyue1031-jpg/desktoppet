using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class DeviceImport
{
    const string Art = "Assets/DesktopPet/Art/";
    const string MaterialDir = Art + "Materials/Devices/";
    const string PrefabDir = "Assets/DesktopPet/Prefabs/Devices/";
    const string Proof = "Docs/Validation/Devices/";
    static readonly Dictionary<string,string> Colors = new Dictionary<string,string> {
        {"Cream","FFF0D8"},{"Oat","E5CFB4"},{"Peach","EAB2AE"},{"Butter","F2D99B"},
        {"Sage","B8C9AE"},{"Mist","B2C8DC"},{"Taro","C9BBD9"},{"Cocoa","806655"},{"Gray","AAA29B"}
    };
    static readonly Dictionary<string,string> Required = new Dictionary<string,string> {
        {"Keyboard","SlopedDeck Space Key_1_01 Key_4_10"},
        {"Mouse","Click_Left Click_Right ScrollWheel"},
        {"Gamepad","Stick_Left Stick_Right DPad Button_3 Shoulder_Left Shoulder_Right"},
        {"Headphones","Headband SoftLining Hinge_Left Hinge_Right CupPivot_Left CupPivot_Right Cushion_Left Cushion_Right Wear Neck Carry"},
        {"Earbuds","LidHinge Bud_Left Bud_Right CaseBody TrayBed"},
        {"DrawingTablet","Stylus Tip Grip DrawingArea Shortcut_3"}
    };

    [MenuItem("Desktop Pet/Import device collection")]
    public static void Generate()
    {
        Directory.CreateDirectory(MaterialDir);
        Directory.CreateDirectory(PrefabDir);
        AssetDatabase.Refresh();
        var palette = new Dictionary<string,Material>();
        foreach(var swatch in Colors)
        {
            string key = "Macaron_" + swatch.Key;
            string path = MaterialDir + key + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat)
            {
                mat = new Material(Shader.Find("DesktopPet/Paper"));
                ColorUtility.TryParseHtmlString("#" + swatch.Value, out var tint);
                mat.color = tint;
                AssetDatabase.CreateAsset(mat,path);
            }
            palette.Add(key,mat);
        }
        var records = new List<string>{"Device | mesh parts | imported vertices | triangles | x y z bounds | tested transforms"};
        var scene = Application.isBatchMode ? UnityEngine.SceneManagement.SceneManager.GetActiveScene() : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        try
        {
            var camera = new GameObject("Device proof").AddComponent<Camera>();
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(camera.gameObject,scene);
            camera.orthographic = true;
            camera.backgroundColor = new Color32(248,243,234,255);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.nearClipPlane = .01f;
            camera.cullingMask = 1<<30;
            foreach(var device in Required)
            {
                string path = Art+"Models/Devices/"+device.Key+".fbx";
                var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                importer.importAnimation = false;
                importer.importCameras = false;
                importer.importLights = false;
                importer.importNormals = ModelImporterNormals.Import;
                importer.preserveHierarchy = true;
                importer.SaveAndReimport();
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach(var renderer in model.GetComponentsInChildren<MeshRenderer>())
                {
                    var material = renderer.sharedMaterial;
                    if(!palette.TryGetValue(material.name,out var replacement))
                        throw new InvalidDataException("Material "+material.name+" on "+device.Key);
                    importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),material.name),replacement);
                }
                importer.SaveAndReimport();
                model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(model,scene);
                obj.name = device.Key;
                var parts = obj.GetComponentsInChildren<MeshFilter>();
                var transforms = obj.GetComponentsInChildren<Transform>();
                var bounds = parts[0].GetComponent<Renderer>().bounds;
                int vertices=0, triangles=0;
                foreach(var part in parts)
                {
                    var mesh=part.sharedMesh;
                    if(!mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0))
                        throw new InvalidDataException("Missing UV "+part.name);
                    var renderer=part.GetComponent<Renderer>();
                    if(!palette.ContainsValue(renderer.sharedMaterial))throw new InvalidDataException(part.name+" missing material remap");
                    bounds.Encapsulate(renderer.bounds);
                    vertices+=mesh.vertexCount;
                    triangles+=(int)mesh.GetIndexCount(0)/3;
                }
                if(bounds.size.x<.35f || bounds.size.x>2.3f)throw new InvalidDataException("Unexpected size "+bounds);
                foreach(var key in device.Value.Split(' '))
                    if(!transforms.Any(t=>t.name==key))throw new InvalidDataException("Missing "+key);
                PrefabUtility.SaveAsPrefabAsset(obj,PrefabDir+device.Key+".prefab");
                foreach(var t in transforms)t.gameObject.layer=30;
                camera.transform.position=bounds.center+new Vector3(-3.8f,4,5);
                camera.transform.LookAt(bounds.center);
                camera.orthographicSize=bounds.size.magnitude*.54f;
                Capture(camera,device.Key+"/Unity");
                // Exercise child pivots, with axes expressed in the imported model's world frame.
                Transform Part(string key)=>transforms.First(t=>t.name==key);
                switch(device.Key)
                {
                    case "Keyboard": Part("Space").position-=Vector3.up*.03f; break;
                    case "Gamepad": Part("Stick_Right").Rotate(Vector3.forward,23,Space.World);break;
                    case "Mouse": Part("Click_Left").Rotate(Vector3.right,-5,Space.World);break;
                    case "Headphones": Part("CupPivot_Left").Rotate(Vector3.up,25,Space.World);break;
                    case "Earbuds": Part("LidHinge").localRotation = Part("CaseBody").localRotation;break;
                    case "DrawingTablet": Part("Stylus").position+=Vector3.up*.25f;break;
                }
                Capture(camera,device.Key+"/UnityPose");
                records.Add($"{device.Key} | {parts.Length} | {vertices} | {triangles} | {bounds.size:F3} | {device.Value}");
                UnityEngine.Object.DestroyImmediate(obj);
            }
            File.WriteAllLines(Proof+"Unity.txt",records);
            AssetDatabase.SaveAssets();
            Debug.Log("DEVICE IMPORT PASS 6/6");
        }
        finally {if(!Application.isBatchMode) EditorSceneManager.CloseScene(scene,true);}
    }
    static void Capture(Camera camera,string name)
    {
        var old=RenderTexture.active;
        var target=RenderTexture.GetTemporary(640,640,24);
        var image=new Texture2D(640,640,TextureFormat.RGB24,false);
        try
        {
            camera.targetTexture=target;
            camera.Render();
            RenderTexture.active=target;
            image.ReadPixels(new Rect(0,0,640,640),0,0);
            image.Apply();
            File.WriteAllBytes(Proof+name+".png",image.EncodeToPNG());
        }
        finally
        {
            camera.targetTexture=null;
            RenderTexture.active=old;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.DestroyImmediate(image);
        }
    }
}

