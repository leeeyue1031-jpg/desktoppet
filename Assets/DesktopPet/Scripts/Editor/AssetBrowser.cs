using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class AssetBrowser : EditorWindow
{
    public const string Root="Assets/DesktopPet/";
    public static readonly string[] Rooms={"01_CharacterLab","02_PropLab","03_AnimationLab","04_InteractionLab"};
    public static string ScenePath(int i)=>Root+"Scenes/"+Rooms[i]+".unity";
    static readonly string[] Names={"Keyboard","Mouse","Gamepad","Headphones","Earbuds","DrawingTablet"};
    static readonly string[] Labels={"键盘","鼠标","游戏手柄","头戴耳机","入耳耳机与盒","数位板与压感笔"};
    static readonly string[] Filters={"角色","模型","材质","道具","动画","预制体","全部"};
    public static string Chinese(string path){
        var name=Path.GetFileNameWithoutExtension(path);
        int index=System.Array.IndexOf(Names,name);
        if(index>=0)return Labels[index];
        switch(name){
            case "Vanilla":return "奶油星角色";
            case "PetApp":return "养成主程序";
            case "Idle":return "待机";
            case "Walk":return "行走";
            case "Wave":return "挥手";
            case "Pet":return "角色动画控制器";
            case "Features":return "五官遮罩";
            case "Preview":return "捏脸预览";
            case "GhostCatPreview":return "曲线猫预览";
            case "DesktopPet":return "桌宠主场景";
        }
        string[] swatches="Cream Oat Peach Butter Sage Mist Taro Cocoa Gray Vanilla Apricot Honey Ivory Lagoon Leather Plum Coral Cocoa Peach".Split();
        int n=System.Array.IndexOf(swatches,name.Replace("Macaron_",""));
        if(n>=0)return "奶油白 燕麦 蜜桃 奶油黄 鼠尾草 雾蓝 香芋 可可 暖灰 香草 杏色 蜂蜜 象牙 湖绿 皮革 梅紫 珊瑚 可可 桃色".Split()[n]+"材质";
        return Path.GetExtension(path) switch {".cs"=>"脚本",".png"=>"睡眠图集",".unity"=>"场景",".asset"=>"工程配置",".json"=>"数据",".shader"=>"着色器",".mat"=>"材质",_=>"工程资源"};
    }
    string search="";
    int filter;
    Vector2 scroll;
    string[] files;
    [MenuItem("Desktop Pet/Asset Browser")]
    public static void ShowBrowser()=>GetWindow<AssetBrowser>("资产浏览器").Show();
    void OnEnable()=>Reload();
    void OnProjectChange()=>Reload();
    void Reload()=>files=AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/")&&!AssetDatabase.IsValidFolder(p)).OrderBy(p=>p).ToArray();
    static void Open(int i){
        if(!EditorApplication.isPlaying && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(ScenePath(i));
    }
    void OnInspectorUpdate()=>Repaint();
    void OnGUI(){
        GUILayout.Label("Desktop Pet   /   资产浏览器",EditorStyles.boldLabel);
        EditorGUI.BeginDisabledGroup(EditorApplication.isPlaying);
        for(int i=0;i<4;i+=2){
            GUILayout.BeginHorizontal();
            for(int j=i;j<i+2;j++)if(GUILayout.Button(Rooms[j]))Open(j);
            GUILayout.EndHorizontal();
        }
        EditorGUI.EndDisabledGroup();
        search=EditorGUILayout.TextField("搜索",search);
        filter=GUILayout.SelectionGrid(filter,Filters,4);
        scroll=EditorGUILayout.BeginScrollView(scroll);
        foreach(string path in files){
            string label=Chinese(path), ext=Path.GetExtension(path);
            bool prop=path.Contains("/Devices/");
            bool match=filter switch {0=>path.Contains("Vanilla")||path.Contains("GhostCat")||path.Contains("PetApp"),1=>ext==".fbx",2=>ext==".mat",3=>prop,4=>ext==".anim"||ext==".controller",5=>ext==".prefab",_=>true};
            if(!match || (path+label).IndexOf(search,System.StringComparison.OrdinalIgnoreCase)<0)continue;
            var asset=AssetDatabase.LoadMainAssetAtPath(path);
            if(!asset)continue;
            GUILayout.BeginHorizontal(EditorStyles.helpBox);
            GUILayout.Label(AssetPreview.GetAssetPreview(asset)??AssetPreview.GetMiniThumbnail(asset),GUILayout.Width(58),GUILayout.Height(58));
            GUILayout.BeginVertical();
            GUILayout.Label(label+" · "+asset.name,EditorStyles.boldLabel);
            GUILayout.Label(asset is AnimationClip?"可采样 · 仅匹配 Vanilla 骨架":prop?"已导入 · 佩戴需试配":path.Contains("Vanilla")?"已导入 · 极值需复核":"已登记 · 详见 AssetCatalog",EditorStyles.wordWrappedMiniLabel);
            GUILayout.BeginHorizontal();
            if(GUILayout.Button("定位 / 属性")){Selection.activeObject=asset;EditorGUIUtility.PingObject(asset);}
            if(asset is GameObject go && GUILayout.Button("加入场景")){
                var obj=PrefabUtility.InstantiatePrefab(go);
                Undo.RegisterCreatedObjectUndo(obj,"添加资产");Selection.activeObject=obj;
            }
            if(asset is AnimationClip clip && GUILayout.Button("预览动画")){
                if(!EditorApplication.isPlaying)Open(2);
                var lab=FindFirstObjectByType<InspectionLab>();
                if(lab && lab.room==3){
                    lab.clipIndex=System.Array.IndexOf(lab.clips,clip);
                    if(lab.clipIndex>=0){
                        if(EditorApplication.isPlaying){lab.Seek(0);lab.playing=true;}
                        else EditorApplication.EnterPlaymode();
                    }else lab.clipIndex=0;
                }
            }
            GUILayout.EndHorizontal();GUILayout.EndVertical();GUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();
    }
    public static void BuildLabs(){
        var clips=AssetDatabase.FindAssets("t:AnimationClip",new[]{Root+"Animations"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.EndsWith(".anim")).Select(p=>AssetDatabase.LoadAssetAtPath<AnimationClip>(p)).OrderBy(c=>c.name).ToArray();
        for(int i=0;i<4;i++){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var cam=new GameObject("Lab Camera").AddComponent<Camera>();
            cam.tag="MainCamera";cam.orthographic=true;cam.orthographicSize=1.7f;
            cam.transform.position=new Vector3(0,1.2f,6);cam.transform.rotation=Quaternion.Euler(0,180,0);
            cam.backgroundColor=new Color32(246,240,231,255);cam.clearFlags=CameraClearFlags.SolidColor;
            var lab=cam.gameObject.AddComponent<InspectionLab>();lab.room=i+1;lab.clips=clips;
            GameObject Spawn(string key)=>(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/"+key+".prefab"));
            if(i!=1)lab.pet=Spawn("Vanilla").GetComponent<PetPreview>();
            if(i==1||i==3){
                lab.devices=Names.Select(n=>Spawn("Devices/"+n)).ToArray();
                foreach(var d in lab.devices)d.SetActive(false);
                lab.colors="Cream Oat Peach Butter Sage Mist Taro Cocoa Gray".Split().Select(n=>AssetDatabase.LoadAssetAtPath<Material>(Root+"Art/Materials/Devices/Macaron_"+n+".mat")).ToArray();
            }
            if(!EditorSceneManager.SaveScene(scene,ScenePath(i)))throw new IOException(ScenePath(i));
        }
        Audit();
    }
    public static void Audit(){
        var rows=new List<string>();
        foreach(string path in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/")&&!AssetDatabase.IsValidFolder(p))){
            var obj=AssetDatabase.LoadMainAssetAtPath(path);
            string details="";
            if(obj is GameObject go){
                var meshes=go.GetComponentsInChildren<MeshFilter>(true).Select(m=>m.sharedMesh).Concat(go.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(m=>m.sharedMesh)).Where(m=>m).ToArray();
                var rs=go.GetComponentsInChildren<Renderer>(true);
                var skin=go.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                details=$"全层级 {meshes.Sum(m=>m.vertexCount)} 顶点 / {meshes.Sum(m=>Enumerable.Range(0,m.subMeshCount).Sum(k=>(long)m.GetIndexCount(k)/3))} 三角形 / {rs.SelectMany(r=>r.sharedMaterials).Distinct().Count()} 材质 / {skin.SelectMany(m=>m.bones).Distinct().Count()} 蒙皮骨 / {meshes.Sum(m=>m.blendShapeCount)} 形变通道 / 缺材质 {rs.SelectMany(r=>r.sharedMaterials).Count(m=>!m)}";
                if(skin.Length>0)File.WriteAllLines("Docs/Validation/Labs/"+obj.name+"-"+Path.GetExtension(path).TrimStart('.')+".txt",skin.Select(m=>m.name+" | "+string.Join(",",m.bones.Select(t=>t?t.name:"MISSING"))+" | "+string.Join(",",Enumerable.Range(0,m.sharedMesh.blendShapeCount).Select(m.sharedMesh.GetBlendShapeName))));
            }
            foreach(var c in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__")))details+=$" {c.name} {c.length:F2}s {c.frameRate}fps 循环={c.isLooping} Vanilla 骨架，无必需道具";
            var deps=AssetDatabase.GetDependencies(path,false).Where(p=>p!=path);
            rows.Add(string.Join("\t",path,Chinese(path),obj?obj.GetType().Name:"Missing",details,string.Join("、",deps)));
        }
        File.WriteAllLines("Docs/Validation/Labs/Inventory.tsv",rows);
    }
}
