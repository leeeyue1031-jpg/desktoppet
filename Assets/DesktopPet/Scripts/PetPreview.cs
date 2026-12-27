using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[ExecuteAlways]
public class PetPreview : MonoBehaviour {
    public bool creatorMode; public void Edit(Action edit) { Change(edit); } public void MakeRandom() { Change(Randomize); }
    [System.NonSerialized] public int labMode;
    public Animator animator;
    public SkinnedMeshRenderer[] meshes;
    public Texture2D atlas;
    Texture2D decorationAtlas;
    static readonly Vector2[] AccessoryTravel = {
        new(.29f,.24f), new(.06f,.07f), new(.075f,.085f),
        new(.22f,.085f), new(.22f,.13f), new(.12f,.15f)
    };
    public PetLook look=new PetLook();
    readonly Stack<string> undo=new Stack<string>(), redo=new Stack<string>();
    readonly string[] tabs="脸型 体型 耳朵 尾巴 呆毛 眼睛 睫毛 嘴巴 胡须 腮红 花纹 颜色 装饰 动画".Split();
    int tab;
    Vector2 scroll;
    float yaw,zoom=1,expressionUntil;
    string expressionEye,expressionMouth,notice="";
    string currentAction="Idle";
    bool dragging;
    string SaveFile=>Path.Combine(Application.persistentDataPath,"Vanilla-v2.json");
    Vector2 gaze, gazeVelocity;
    [NonSerialized] public bool tracking=true;
    [NonSerialized] public float expressionClock=-1;
    float ExpressionTime=>expressionClock<0?Time.unscaledTime:expressionClock;
    public Vector2 LookVector=>new(gaze.x/.057f,gaze.y/.041f);
    MaterialPropertyBlock gazeBlock;
    SkinnedMeshRenderer gazeHead;
    #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    struct CursorPoint { public int x, y; }
    struct WindowRect { public int left, top, right, bottom; }
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetCursorPos(out CursorPoint p);
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out WindowRect r);
    IntPtr gazeWindow;
    #endif
    void UpdateGaze(){
        #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if (!Application.isPlaying || meshes == null || look?.features?.Length!=5 || look.features[0]==null) return;
        string eye = expressionEye ?? look.features[0].id;
        if (eye != null && eye.IndexOf("closed", StringComparison.OrdinalIgnoreCase) >= 0) return;
        if (animator && animator.GetCurrentAnimatorStateInfo(0).IsName("Sleep")) return;
        if (gazeWindow == IntPtr.Zero) gazeWindow = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
        if (!GetCursorPos(out var cursor)) return;
        if (gazeWindow == IntPtr.Zero || !GetWindowRect(gazeWindow, out var rect)) { gazeWindow = IntPtr.Zero; return; }
        float x = (cursor.x - (rect.left + rect.right) * .5f) / Mathf.Max(1, rect.right - rect.left);
        float y = ((rect.top + rect.bottom) * .5f - cursor.y) / Mathf.Max(1, rect.bottom - rect.top);
        if (creatorMode && Application.isFocused && Camera.main is Camera camera) {
            var center = camera.WorldToScreenPoint(transform.position+Vector3.up*1.51f);
            x=(Input.mousePosition.x-center.x)/Mathf.Max(1,camera.pixelWidth);
            y=(Input.mousePosition.y-center.y)/Mathf.Max(1,camera.pixelHeight);
        }
        Vector2 target = Vector2.ClampMagnitude(new Vector2(x,y)*1.65f,1);
        target=Vector2.Scale(target,new Vector2(.057f,.041f));
        gaze = Vector2.SmoothDamp(gaze, tracking?target:Vector2.zero, ref gazeVelocity, .12f);
        if (!gazeHead) gazeHead = Array.Find(meshes, m => m && m.name == "Head");
        if (!gazeHead) return;
        if (gazeBlock == null) gazeBlock = new MaterialPropertyBlock();
        gazeHead.GetPropertyBlock(gazeBlock);
        gazeBlock.SetVector("_Gaze", new Vector4(gaze.x, gaze.y, 0, 0));
        gazeHead.SetPropertyBlock(gazeBlock);
        #endif

    }
    void OnEnable(){if(meshes!=null && atlas && look.Valid())Apply();}
    void Update(){
        if (Application.IsPlaying(gameObject)) { Application.runInBackground = true; UpdateGaze(); }

        if(Application.isPlaying && expressionEye!=null && ExpressionTime>=expressionUntil){expressionEye=expressionMouth=null;flushCheeks=false;Apply();}
    }
    bool flushCheeks;
    public void Expression(string eye,string mouth,float seconds,bool blush=false){
        flushCheeks=blush;
        expressionEye=eye;expressionMouth=mouth;expressionUntil=ExpressionTime+seconds;Apply();
    }
    static int Module(string name)=>name.StartsWith("Ear_")?0:name.StartsWith("Tail_")?1:name.StartsWith("Tuft_")?2:-1;
    public void Apply(){
        var tint=new Vector4[5];var layout=new Vector4[5];var feature=new Vector4[5];
        for(int i=0;i<5;i++){
            var f=look.features[i];
            string id=i==0 && expressionEye!=null?expressionEye:i==2 && expressionMouth!=null?expressionMouth:f.id;
            if(i==4 && flushCheeks)id="oval";
            feature[i].x=Array.IndexOf(PetCatalog.Features[i],id);
            var featureColor=PetCatalog.ColorOf(i==4 && flushCheeks?"FF777F":f.tint);
              tint[i]=QualitySettings.activeColorSpace==ColorSpace.Linear ? featureColor.linear : featureColor;
            layout[i]=new Vector4(f.x*.085f,f.y*.075f,1+f.size*.48f,f.angle*.65f);
        }
        if (!decorationAtlas) decorationAtlas = Resources.Load<Texture2D>("Creator/Icons");
        int badge = Array.IndexOf(PetCatalog.Accessories[0],look.accessories[0]);
        var block=new MaterialPropertyBlock();
        foreach(var m in meshes){
            string name=m.name;int module=Module(name);
            bool visible=true;
            int accessory = -1;
            if(module>=0)visible=name.Split('_')[1]==look.modules[module].id;
            else if(name.StartsWith("Acc_")){
                string[] bits=name.Split('_');
                int slot=Array.IndexOf(PetCatalog.Slots,bits[1]);
                accessory = slot;
                visible=slot>=0 && (slot != 0 || !decorationAtlas) && bits[2].Split('.')[0]==look.accessories[slot];
            }
            else if(name.StartsWith("Eye")||name.StartsWith("Blush")||name.StartsWith("Smile")||name.StartsWith("Whisker"))visible=false;
            m.enabled=visible;
            if(!visible)continue;
            for(int k=0;k<m.sharedMesh.blendShapeCount;k++){
                string key=m.sharedMesh.GetBlendShapeName(k).Split('.').Last();
                int index=Array.IndexOf(PetCatalog.Shapes,key);
                float value=index>=0?look.Weight(index):0;
                if(module>=0 && key.StartsWith("Module")){
                    var p=look.modules[module];
                    switch(key){case "ModuleSize":value=p.size;break;case "ModuleX":value=p.x;break;case "ModuleY":value=p.y;break;case "ModuleZ":value=p.z;break;}
                }
                m.SetBlendShapeWeight(k,100*value);
            }
            int part=name=="Head"?1:module==0?2:module==1?3:module==2?4:name.StartsWith("Mitten")?5:name.StartsWith("Foot")?6:name=="Body"?7:0;
            Color multiplier=module>=0?PetCatalog.ColorOf(look.modules[module].tint):Color.white;
            if(name.EndsWith("_inner"))part=0;
            block.Clear();
            block.SetFloat("_Part",part);block.SetFloat("_Coat",Array.IndexOf(PetCatalog.Coats,look.coat));
            block.SetColor("_BaseTint",PetCatalog.ColorOf(look.baseColor)*multiplier);
            block.SetColor("_Second",PetCatalog.ColorOf(look.secondary)*multiplier);
            block.SetColor("_Mark",PetCatalog.ColorOf(look.marking)*multiplier);
            var paint = accessory > 0 ? PetLook.PaintRegion(name) switch {
                0 => look.DecorationColor(accessory), 1 => look.Trim(accessory), _ => null
            } : null;
            block.SetColor("_Color",paint == null ? m.sharedMaterial.color*multiplier : PetCatalog.ColorOf(paint));
            block.SetVector("_CoatEdits",new Vector4(look.customSecondary ? 1 : 0,look.customMarking ? 1 : 0,0,0));
            if (accessory > 0)
            {
                Vector2 travel = Vector2.Scale(look.Offset(accessory),AccessoryTravel[accessory]);
                block.SetVector("_AccessoryOffset",transform.TransformVector(new Vector3(-travel.x,travel.y,0)));
            }
            if (part == 7 && badge > 0 && decorationAtlas)
            {
                Vector2 center = Vector2.Scale(look.Offset(0),AccessoryTravel[0]);
                block.SetTexture("_DecorationAtlas",decorationAtlas);
                block.SetVector("_Badge",new Vector4(center.x,.70f + center.y,.37f + look.badgeSize * .13f,look.badgeAngle * Mathf.PI));
                block.SetColor("_BadgeTint",PetCatalog.ColorOf(look.DecorationColor(0) ?? PetCatalog.BadgeColors[badge]));
                block.SetFloat("_BadgeIndex",badge);
            }
            if(name=="Head"){
                block.SetTexture("_Atlas",atlas);
                block.SetVector("_Gaze",new Vector4(gaze.x,gaze.y,0,0));
                block.SetVectorArray("_Feature",feature);block.SetVectorArray("_Layout",layout);block.SetVectorArray("_FeatureTint",tint);
            }
            m.SetPropertyBlock(block);
        }
    }
    void Change(Action edit,bool slider=false){
        if(!slider || !dragging){undo.Push(JsonUtility.ToJson(look));redo.Clear();}
        dragging=slider;
        edit();Apply();
    }
    void History(Stack<string> from,Stack<string> to){
        if(from.Count==0)return;
        to.Push(JsonUtility.ToJson(look));look=JsonUtility.FromJson<PetLook>(from.Pop());Apply();
    }
    public bool HasExpression=>expressionEye!=null;
    public void Undo()=>History(undo,redo);
    public void Redo()=>History(redo,undo);
    public void Save()=>SaveTo(SaveFile);
    public void SaveTo(string path){
        string temp=path+".tmp";
        File.WriteAllText(temp,JsonUtility.ToJson(look,true));
        if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
    }
    public void LoadLook()=>LoadFrom(SaveFile);
    public void LoadFrom(string path){
        var candidate=JsonUtility.FromJson<PetLook>(File.ReadAllText(path));
        if(candidate==null || !candidate.Valid())throw new InvalidDataException("外观版本或参数无效");
        Change(()=>look=candidate);
    }
    void Randomize(){
        int Pick(int n)=>UnityEngine.Random.Range(0,n);
        PetCatalog.Preset(look,true,Pick(6));PetCatalog.Preset(look,false,Pick(6));
        PetCatalog.Coat(look,Pick(PetCatalog.Coats.Length));
        for(int i=0;i<3;i++)look.modules[i].id=PetCatalog.Modules[i][Pick(PetCatalog.Modules[i].Length)];
        for(int i=0;i<5;i++)look.features[i].id=PetCatalog.Features[i][Pick(PetCatalog.Features[i].Length)];
        for(int i=0;i<6;i++)look.accessories[i]=PetCatalog.Accessories[i][Pick(PetCatalog.Accessories[i].Length)];
    }
    void Choices(string[] ids,string current,Action<int> select,int columns=3){
        int old=Array.IndexOf(ids,current);
        int next=GUILayout.SelectionGrid(old,ids,columns);
        if(next>=0 && next!=old)Change(()=>select(next));
    }
    void Slider(string label,float value,Action<float> assign){
        GUILayout.BeginHorizontal();GUILayout.Label(label,GUILayout.Width(95));
        float next=GUILayout.HorizontalSlider(value,-1,1);GUILayout.Label(value.ToString("0.00"),GUILayout.Width(40));GUILayout.EndHorizontal();
        if(Mathf.Abs(next-value)>.0001f)Change(()=>assign(next),true);
    }
    void ColorField(string label,string value,Action<string> assign){
        GUILayout.Label(label+"   #"+value);
        var color=PetCatalog.ColorOf(value);
        for(int i=0;i<3;i++){
            int channel=i;
            Slider("RGB".Substring(i,1),color[i]*2-1,v=>{color[channel]=(v+1)/2;assign(ColorUtility.ToHtmlStringRGB(color));});
        }
    }
    void PartEditor(bool module,int i){
        var p=module?look.modules[i]:look.features[i];
        var list=module?PetCatalog.Modules[i]:PetCatalog.Features[i];
        Choices(list,p.id,n=>p.id=list[n]);
        Slider("大小",p.size,v=>p.size=v);
        Slider("水平",p.x,v=>p.x=v);
        Slider(module?"纵深":"高度",p.y,v=>p.y=v);
        if(module)Slider("高度",p.z,v=>p.z=v);else Slider("角度",p.angle,v=>p.angle=v);
        ColorField("颜色",p.tint,v=>p.tint=v);
    }
    void CameraView(){
        var cam=Camera.main;
        if(!cam)return;

        cam.rect=new Rect(Mathf.Min(.42f,310f/Screen.width),0,1-Mathf.Min(.42f,310f/Screen.width),1);
        var center=transform.position+Vector3.up*1.30f;
        cam.transform.position=center+Quaternion.Euler(0,yaw,0)*new Vector3(0,.63f,6);
        cam.transform.LookAt(center);cam.orthographicSize=1.55f/zoom;
    }
    void OnGUI(){
        if(creatorMode || !Application.IsPlaying(gameObject) || meshes==null)return;
        if(Event.current.rawType==EventType.MouseUp)dragging=false;
        float width=Mathf.Min(310,Screen.width*.42f);
        GUILayout.BeginArea(new Rect(0,0,width,Screen.height),GUI.skin.box);
        tab=GUILayout.SelectionGrid(tab,tabs,3);
        scroll=GUILayout.BeginScrollView(scroll);
        if(tab<2){
            bool face=tab==0;
            Choices(face?PetCatalog.Faces:PetCatalog.Bodies,face?look.face:look.body,n=>PetCatalog.Preset(look,face,n));
            for(int i=face?0:9;i<(face?10:17);i++){int k=i;Slider(PetCatalog.ShapeLabels[k],look.shape[k],v=>{look.shape[k]=v;if(face)look.face="Custom";else look.body="Custom";});}
        }else if(tab<5)PartEditor(true,tab-2);
        else if(tab<10)PartEditor(false,tab-5);
        else if(tab==10)Choices(PetCatalog.Coats,look.coat,n=>PetCatalog.Coat(look,n),2);
        else if(tab==11){
            ColorField("底色",look.baseColor,v=>look.baseColor=v);ColorField("次色",look.secondary,v=>look.SetCoatColor(1,v));ColorField("花纹",look.marking,v=>look.SetCoatColor(2,v));
        }else if(tab==12){
            for(int i=0;i<6;i++){int k=i;GUILayout.Label(PetCatalog.Slots[i]);Choices(PetCatalog.Accessories[i],look.accessories[i],n=>look.accessories[k]=PetCatalog.Accessories[k][n]);}
        }else{
            if(labMode>=3) GUILayout.Label("请使用右侧验收控制");
            else {
            string[] actions={"Idle","Wave","Walk"};
            int n=GUILayout.Toolbar(Array.IndexOf(actions,currentAction),actions);
            if(currentAction!=actions[n]){currentAction=actions[n];animator.CrossFadeInFixedTime(currentAction,.16f);}
            }
            if(GUILayout.Button("开心表情 · 1.5 秒"))Expression("smile","grin",1.5f);
        }
        GUILayout.EndScrollView();
        GUILayout.BeginHorizontal();
        if(GUILayout.Button("随机"))Change(Randomize);
        if(GUILayout.Button("默认"))Change(()=>look=new PetLook());
        if(GUILayout.Button("撤销"))History(undo,redo);
        if(GUILayout.Button("重做"))History(redo,undo);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        if(GUILayout.Button("保存")){try{Save();notice="已保存";}catch(Exception ex){notice=ex.Message;}}
        if(GUILayout.Button("读取")){try{LoadLook();notice="已读取";}catch(Exception ex){notice=ex.Message;}}
        GUILayout.EndHorizontal();
        if(notice!="")GUILayout.Label(notice);
        GUILayout.BeginHorizontal();
        if(labMode==0){
        if(GUILayout.Button("正面"))yaw=0;if(GUILayout.Button("侧面"))yaw=90;if(GUILayout.Button("背面"))yaw=180;
        GUILayout.EndHorizontal();
        GUILayout.Label("旋转");yaw=GUILayout.HorizontalSlider(yaw,-180,180);
        GUILayout.Label("缩放");zoom=GUILayout.HorizontalSlider(zoom,.65f,1.45f);
        }else GUILayout.EndHorizontal();
        GUILayout.EndArea();if(labMode==0)CameraView();
    }
}
