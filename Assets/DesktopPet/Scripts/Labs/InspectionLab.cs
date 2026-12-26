using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;

public class InspectionLab : MonoBehaviour
{
    public int room;
    public PetPreview pet;
    public GameObject[] devices;
    public Material[] colors;
    public AnimationClip[] clips;
    public int selection, clipIndex;
    public bool playing=true, repeat=true, wire, bones, contacts=true, solve=true, headset=true;
    public float time, speed=1, yaw, elevation=-16, zoom=1;
    readonly string[] names={"键盘","鼠标","手柄","头戴耳机","耳塞与盒","数位板","压感笔"};
    readonly string[] themes={"奶油白","燕麦","蜜桃","奶油黄","鼠尾草","雾蓝","香芋","可可","暖灰"};
    readonly Dictionary<Transform,(Vector3 pos,Quaternion rot)> rest=new();
    readonly List<Transform> markers=new();
    Camera cam;
    int selectedPart, last=-1;
    Renderer[] parts;
    Transform pen;
    Material paint,line;
    Mesh baked;
    Vector2 scroll;
    float keyUntil;
    bool keyboardVisible;
    Vector3 center;
    float radius;
    int animationSpeed=2;
    string[] clipNames;
    void Awake()
    {
        cam=GetComponent<Camera>();
        baked=new Mesh();
        line=new Material(Shader.Find("Hidden/Internal-Colored"));
        line.SetInt("_ZTest",(int)UnityEngine.Rendering.CompareFunction.Always);
        line.SetInt("_ZWrite",0);
        if(pet){pet.labMode=room; pet.Apply();}
        if(room==1 || room==3)elevation=-5;
        if(room==3 || room==4){
            pet.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            pet.animator.speed=0;
            foreach(var sk in pet.meshes)sk.updateWhenOffscreen=true;
        }
        clipNames=clips.Select(c=>c.name).ToArray();
        if(devices.Length>0){
            pen=FindPart(5,"Stylus");
            foreach(var device in devices)
                foreach(var t in device.GetComponentsInChildren<Transform>(true))
                    rest[t]=(t.localPosition,t.localRotation);
        }
        if(room==4)selection=2;
        Refresh();
    }
    void OnDestroy(){Destroy(baked);Destroy(line);foreach(var mat in instances.Values)if(mat)Destroy(mat);}
    Transform FindPart(int i,string id)=>devices[i].GetComponentsInChildren<Transform>(true).First(t=>t.name==id);
    void Restore(Transform t){var old=rest[t];t.SetLocalPositionAndRotation(old.pos,old.rot);}
    public void Refresh()
    {
        last=selection;
        center=Vector3.up*1.28f;radius=1.58f;
        if(room==1 || room==3)return;
        foreach(var pair in rest){Restore(pair.Key);pair.Key.gameObject.SetActive(true);}
        for(int i=0;i<devices.Length;i++)devices[i].SetActive(i==Math.Min(selection,5));
        if(room==2){
            var prop=devices[Math.Min(selection,5)];
            if(selection==6)foreach(var r in prop.GetComponentsInChildren<Renderer>())r.enabled=r.transform.IsChildOf(pen);
            else foreach(var r in prop.GetComponentsInChildren<Renderer>())r.enabled=true;
            parts=prop.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();
            var bounds=parts[0].bounds;
            foreach(var r in parts)bounds.Encapsulate(r.bounds);
            center=bounds.center;radius=bounds.extents.magnitude*1.12f;selectedPart=0;
            ChoosePart(0);
            return;
        }
        devices[0].SetActive(selection==0 && Time.unscaledTime<keyUntil);
        devices[3].SetActive(headset);
        markers.Clear();
        if(selection==0){markers.Add(FindPart(0,"PawContact_1"));markers.Add(FindPart(0,"PawContact_-1"));}
        if(selection==1)markers.Add(FindPart(1,"PawContact"));
        if(selection==2){markers.Add(FindPart(2,"Grip_Left"));markers.Add(FindPart(2,"Grip_Right"));}
        if(selection==5){markers.Add(FindPart(5,"Grip"));markers.Add(FindPart(5,"Tip"));}
        if(headset){markers.Add(FindPart(3,"EarContact_Left"));markers.Add(FindPart(3,"EarContact_Right"));}
    }
    readonly Dictionary<Renderer,Material> instances=new();
    void ChoosePart(int i)
    {
        selectedPart=i;
        var part=parts[i];
        if(!instances.TryGetValue(part,out paint)){
            paint=new Material(part.sharedMaterial);
            instances.Add(part,paint);
            part.sharedMaterial=paint;
        }
    }
    public void Seek(float t)
    {
        time=Mathf.Clamp(t,0,clips[clipIndex].length);
        var clip=clips[clipIndex];
        if(pet.animator.HasState(0,Animator.StringToHash(clip.name))){
            pet.animator.Play(clip.name,0,Mathf.Min(.99999f,time/clip.length));
            pet.animator.Update(0);
        }else clip.SampleAnimation(pet.gameObject,time);
    }
    void Update()
    {
        if(room==3 && playing){
            float next=time+Time.deltaTime*speed;
            if(next>=clips[clipIndex].length){
                if(repeat)next%=clips[clipIndex].length;
                else playing=false;
            }
            Seek(next);
        }
        if(room==4){
            bool show=selection==0 && Time.unscaledTime<keyUntil;
            if(show!=keyboardVisible){keyboardVisible=show;devices[0].SetActive(show);}
        }
    }
    public void Pose(float amount)
    {
        foreach(var pair in rest){
            var t=pair.Key;
            if(!t.gameObject.activeInHierarchy || t==pen && room==4)continue;
            string n=t.name;
            if(n=="Space" || n.StartsWith("Key_") || n.StartsWith("Button_") || n.StartsWith("Menu_") || n.StartsWith("Shoulder_") || n.StartsWith("Shortcut_") || n=="DPad"){
                Restore(t);t.position-=Vector3.up*(n=="Space"?.03f:.015f)*amount;
            }else if(n.StartsWith("Click_") || n=="ScrollWheel" || n.StartsWith("Stick_") || n.StartsWith("CupPivot_") || n=="LidHinge" || n=="Stylus" || n.StartsWith("Bud_")){
                Restore(t);
                if(n=="LidHinge")t.localRotation=Quaternion.Slerp(pair.Value.rot,rest[FindPart(4,"CaseBody")].rot,amount);
                else if(n=="Stylus") {t.position+=Vector3.up*.21f*amount;t.Rotate(Vector3.forward,35*amount,Space.World);}
                else if(n.StartsWith("Bud_"))t.position+=Vector3.up*.19f*amount;
                else t.Rotate(n.StartsWith("Cup")?Vector3.up:Vector3.right,amount*(n=="ScrollWheel"?120:n.StartsWith("Click")?5:20),Space.World);
            }
        }
    }
    float motion;
    bool demo;
    void LateUpdate()
    {
        if(last!=selection)Refresh();
        if(room==2)Pose(demo?.5f-.5f*Mathf.Cos(Time.time*4):motion);
        if(room==4)Fit();
        float left=pet?Mathf.Min(.42f,310f/Screen.width):0;
        float right=Mathf.Min(.32f,268f/Screen.width);
        cam.rect=new Rect(left,0,1-left-right,1);
        cam.transform.position=center+Quaternion.Euler(elevation,yaw,0)*Vector3.forward*6;
        cam.transform.LookAt(center,Mathf.Abs(elevation)>89?Vector3.back:Vector3.up);
        cam.orthographicSize=radius/zoom/Mathf.Min(1,Mathf.Max(.2f,cam.aspect));
    }
    Transform Bone(string id)=>pet.meshes[0].bones.First(t=>t.name==id);
    void Fit()
    {
        Seek(0);
        var head=Bone("Head");
        var phones=devices[3].transform;
        phones.position=head.position+Vector3.up*.10f+Vector3.forward*.12f;
        phones.localScale=new Vector3((pet.look.modules[0].id=="dog"?1.19f:1f)*(1+.14f*pet.look.Weight(0)),1+.13f*pet.look.Weight(1),1);
        devices[0].transform.position=new Vector3(0,.39f,.67f);
        devices[1].transform.position=new Vector3(.51f,.34f,.53f);
        devices[2].transform.position=new Vector3(0,.69f,.50f);
        devices[2].transform.rotation=Quaternion.AngleAxis(42,Vector3.right)*rest[devices[2].transform].rot;
        devices[5].transform.position=new Vector3(0,.23f,.76f);
        if(selection==5){
            pen.rotation=Quaternion.AngleAxis(-54,Vector3.forward)*rest[pen].rot;
            pen.position+=new Vector3(.18f+.11f*Mathf.Sin(Time.time*2),.37f,.73f)-FindPart(5,"Tip").position;
        }
        if(selection==0 && keyboardVisible)Pose(.5f+.5f*Mathf.Sin(Time.time*25));
        if(!solve || selection==0 && !keyboardVisible || selection==3)return;
        foreach(string side in new[]{"L","R"}){
            var arm=Bone("Arm."+side);
            if((selection==1 || selection==5) && arm.position.x<0)continue;
            var target=markers.Take(selection==2 || selection==0?2:1).OrderBy(t=>(arm.position-t.position).sqrMagnitude).First();
            var hand=pet.meshes.First(m=>m.name=="Mitten."+side);
            hand.BakeMesh(baked,true);
            var palm=hand.transform.position+hand.transform.rotation*baked.bounds.center;
            arm.rotation=Quaternion.FromToRotation(palm-arm.position,target.position-arm.position)*arm.rotation;
        }
    }
    void OnGUI()
    {
        if(room==4 && Event.current.type==EventType.KeyDown && Event.current.keyCode!=KeyCode.None)keyUntil=Time.unscaledTime+.7f;
        float w=Mathf.Min(268,Screen.width*.32f);
        GUILayout.BeginArea(new Rect(Screen.width-w,0,w,Screen.height),GUI.skin.box);
        scroll=GUILayout.BeginScrollView(scroll);
        GUILayout.Label(new[]{"","角色验收室","道具验收室","动画实验室","交互试配"}[room]);
        GUILayout.BeginHorizontal();
        foreach(var label in new[]{"正","侧","背","顶"})
            if(GUILayout.Button(label)){yaw=label=="侧"?90:label=="背"?180:0;elevation=label=="顶"?-90:0;}
        GUILayout.EndHorizontal();
        GUILayout.Label("旋转 / 俯仰 / 缩放");
        yaw=GUILayout.HorizontalSlider(yaw,-180,180);
        elevation=GUILayout.HorizontalSlider(elevation,-90,70);
        zoom=GUILayout.HorizontalSlider(zoom,.5f,3);
        wire=GUILayout.Toggle(wire,"网格线框");
        if(pet)bones=GUILayout.Toggle(bones,"骨骼与关节");
        if(room==2){
            int n=GUILayout.SelectionGrid(selection,names,2);
            if(n!=selection){selection=n;Refresh();}
            GUILayout.Label("可动部件行程");
            demo=GUILayout.Toggle(demo,"自动往返");
            motion=GUILayout.HorizontalSlider(motion,0,1);
            GUILayout.Label("选择调色部件");
            GUILayout.BeginHorizontal();
            if(GUILayout.Button("上一个"))ChoosePart((selectedPart+parts.Length-1)%parts.Length);
            if(GUILayout.Button("下一个"))ChoosePart((selectedPart+1)%parts.Length);
            GUILayout.EndHorizontal();
            GUILayout.Label(parts[selectedPart].name);
            int choice=GUILayout.SelectionGrid(-1,themes,3);
            if(choice>=0){paint.CopyPropertiesFromMaterial(colors[choice]);}
            Color tint=paint.color;
            for(int i=0;i<3;i++){GUILayout.Label("RGB"[i].ToString());tint[i]=GUILayout.HorizontalSlider(tint[i],0,1);}
            paint.color=tint;
        }
        if(room==3){
            int n=GUILayout.SelectionGrid(clipIndex,clipNames,2);
            if(n!=clipIndex){clipIndex=n;Seek(0);}
            var clip=clips[clipIndex];
            GUILayout.BeginHorizontal();
            if(GUILayout.Button(playing?"暂停":"播放")){if(time>=clip.length)Seek(0);playing=!playing;}
            if(GUILayout.Button("重播")){Seek(0);playing=true;}
            GUILayout.EndHorizontal();
            repeat=GUILayout.Toggle(repeat,"循环");
            animationSpeed=GUILayout.Toolbar(animationSpeed,new[]{"¼","½","1×","2×"});
            speed=new[]{.25f,.5f,1,2}[animationSpeed];
            GUILayout.Label($"{time:0.00} / {clip.length:0.00} s   帧 {Mathf.RoundToInt(time*clip.frameRate)}");
            float t=GUILayout.HorizontalSlider(time,0,clip.length);
            if(Mathf.Abs(time-t)>.0001f){playing=false;Seek(t);}
            GUILayout.BeginHorizontal();
            if(GUILayout.Button("前一帧")){playing=false;Seek(time-1/clip.frameRate);}
            if(GUILayout.Button("后一帧")){playing=false;Seek(time+1/clip.frameRate);}
            GUILayout.EndHorizontal();
        }
        if(room==4){
            int n=GUILayout.SelectionGrid(Array.IndexOf(new[]{0,1,2,5,3},selection),new[]{"打字","鼠标","手柄","绘画","仅耳机"},2);
            selection=new[]{0,1,2,5,3}[n];
            bool wear=GUILayout.Toggle(headset,"同时戴头戴耳机");
            if(wear!=headset){headset=wear;Refresh();}
            contacts=GUILayout.Toggle(contacts,"显示目标点与手掌");
            solve=GUILayout.Toggle(solve,"单骨 IK 对准目标");
            GUILayout.Label("验收姿态 · 无抓握约束。打字需聚焦 Game 后按实体键。");
        }
        GUILayout.EndScrollView();GUILayout.EndArea();
    }
    void Edge(Vector3 a,Vector3 b){GL.Vertex(a);GL.Vertex(b);}
    void OnPreRender(){if(wire)GL.wireframe=true;}
    void OnPostRender()
    {
        if(wire)GL.wireframe=false;
        if(!bones && !(room==4 && contacts))return;
        line.SetPass(0);GL.PushMatrix();GL.LoadProjectionMatrix(cam.projectionMatrix);GL.modelview=cam.worldToCameraMatrix;
        line.SetColor("_Color",Color.white);
        line.SetPass(0);
        GL.Begin(GL.LINES);
        if(bones && pet){
            GL.Color(Color.blue);
            foreach(var t in pet.meshes.SelectMany(m=>m.bones).Distinct())if(t && t.parent)Edge(t.position,t.parent.position);
        }
        if(room==4 && contacts){
            foreach(var t in markers.Where(t=>t.gameObject.activeInHierarchy))Mark(t.position,Color.red);
            foreach(var m in pet.meshes.Where(m=>m.name.StartsWith("Mitten")))Mark(m.bounds.center,Color.blue);
        }
        GL.End();GL.PopMatrix();
    }
    void Mark(Vector3 p,Color c){
        GL.Color(c);Edge(p-cam.transform.right*.06f,p+cam.transform.right*.06f);Edge(p-cam.transform.up*.06f,p+cam.transform.up*.06f);
    }
}


