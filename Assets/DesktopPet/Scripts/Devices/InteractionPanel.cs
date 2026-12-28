using UnityEngine;
using M=PetActivityMode;

public partial class DesktopInputActivity
{
    bool settings, bones, anchors=true;
    float angle,zoom=1, elevation=-10;
    Vector2 leftScroll,rightScroll;
    Camera view;
    GUIStyle text,button;
    int facePreset,bodyPreset=1;
    const string Pref="DesktopPet.Devices.";
    void LoadPreferences(){
        if(lab)return;
        keyboardEnabled=Flag("keyboard");mouseEnabled=Flag("mouse");padEnabled=Flag("pad");
        tabletEnabled=Flag("tablet");musicEnabled=Flag("music");buds=PlayerPrefs.GetInt(Pref+"buds")==1;
        allowMouseDrawing=Flag("fallback");
    }
    bool Flag(string key)=>PlayerPrefs.GetInt(Pref+key,1)==1;
    void Switch(ref bool value,string title,string key){
        if(!GUILayout.Button((value?"●  ":"○  ")+title,button))return;
        value=!value;
        if(!lab)PlayerPrefs.SetInt(Pref+key,value?1:0);
    }
    void Options(){
        Switch(ref keyboardEnabled,"键盘","keyboard");Switch(ref mouseEnabled,"鼠标","mouse");
        Switch(ref musicEnabled,"音乐播放器","music");Switch(ref buds,buds?"入耳式":"头戴式","buds");
        Switch(ref padEnabled,"游戏手柄","pad");Switch(ref tabletEnabled,"数位板","tablet");
        Switch(ref allowMouseDrawing,"绘画软件鼠标降级","fallback");
    }
    void LabCamera(){
        if(!view)view=GetComponent<Camera>();
        if(!view)return;
        if(motionLab)view.backgroundColor=new Color32(185,220,211,255);
        view.rect=new Rect(.225f,0,.525f,1);
        Vector3 center=new(0,1.24f,.18f);
        view.transform.position=center+Quaternion.Euler(elevation,angle,0)*Vector3.forward*6;
        view.transform.LookAt(center);view.orthographic=true;
        view.orthographicSize=(motionLab?1.88f:1.6f)/zoom/Mathf.Min(1,Mathf.Max(.3f,view.aspect));
    }
    void Marker(Vector3 point,Color color,float radius){
        var at=view.WorldToScreenPoint(point);
        if(at.z<0)return;
        GUI.DrawTexture(new Rect(at.x-radius,Screen.height-at.y-radius,radius*2,radius*2),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
    }
    void Markers(){
        if(!view || Event.current.type!=EventType.Repaint)return;
        if(bones)foreach(var j in joints)if(j.t)Marker(j.t.position,Color.cyan,4);
        if(!anchors)return;
        for(int i=0;i<2;i++)if(amount[i]>0){Marker(targets[i],Color.magenta,6);Marker(palmCenter[i],Color.green,3);}
        for(int i=0;i<6;i++)if(motion[i].Weight>0)
            foreach(var pair in parts[i])if(pair.Key.Contains("Contact")||pair.Key.StartsWith("Grip")||pair.Key=="Tip"||pair.Key.StartsWith("Fit_"))Marker(pair.Value.position,Color.yellow,4);
    }
    void StartRow()=>GUILayout.BeginHorizontal();
    void EndRow()=>GUILayout.EndHorizontal();
    bool B(string title)=>GUILayout.Button(title,button);
    void L(string title)=>GUILayout.Label(title,text);
    void SimulateControls(){
        L("模拟 · 点击单次触发");
        StartRow();
        if(B("左爪"))Hit(31,0);
        if(B("右爪"))Hit(37,1);
        if(B("双爪")){Hit(31,0);Hit(37,1);}
        EndRow();
        StartRow();
        if(B("左键"))MouseAction(1,0,Vector2.left*85);
        if(B("中键"))MouseAction(4,0,Vector2.zero);
        if(B("右键"))MouseAction(2,0,Vector2.right*85);
        EndRow();
        StartRow();
        if(B("上滚"))MouseAction(0,1,Vector2.zero);
        if(B("下滚"))MouseAction(0,-1,Vector2.zero);
        EndRow();
        StartRow();
        if(B("打开"))MediaLevel(1);
        if(B("播放"))MediaLevel(3);
        if(B("暂停"))MediaLevel(2);
        if(B("退出"))MediaLevel(0);
        EndRow();
        L("手柄 · 可同时按多键");
        StartRow();
        for(int i=0;i<4;i++)if(B("ABXY"[i].ToString()))PadInput(buttons|(4096<<i),stickL,stickR,triggerL,triggerR);
        EndRow();
        StartRow();
        if(B("方向左"))PadInput(4,Vector2.zero,Vector2.zero,0,0);
        if(B("肩键"))PadInput(768,Vector2.zero,Vector2.zero,0,0);
        EndRow();
        StartRow();
        if(B("摇杆"))PadInput(0,new Vector2(.8f,.4f),new Vector2(-.5f,.5f),0,0);
        if(B("扳机"))PadInput(0,Vector2.zero,Vector2.zero,1,.6f);
        if(B("松开"))PadInput(0,Vector2.zero,Vector2.zero,0,0);
        EndRow();
        StartRow();
        if(B("仅连接")){connected=true;padInfo="模拟";}
        if(B("断开"))Disconnect();
        EndRow();
        L("笔尖 X / Y / 压力");
        float x=GUILayout.HorizontalSlider(nib.x,0,1);
        float y=GUILayout.HorizontalSlider(nib.y,0,1);
        float f=GUILayout.HorizontalSlider(pressure,0,1);
        if(x!=nib.x || y!=nib.y || f!=pressure)PenInput(new Vector2(x,y),f,true,false);
        StartRow();
        if(B("落笔"))PenInput(Vector2.one*.5f,.6f,true,false);
        if(B("抬笔"))PenInput(nib,0,false,false);
        if(B("清空"))ResetAll();
        EndRow();
    }
    string Activity=>Active(M.Tablet)?"绘画 · 数位板与笔":Active(M.Gamepad)?"游戏 · 手柄":
        Active(M.Mouse)&&Active(M.Keyboard)?"键盘 + 鼠标":Active(M.Mouse)?"鼠标":Active(M.Keyboard)?"键盘":"待机";
    partial void Panel(){
        if(!lab){Menu();return;}
        if(text==null){
            text=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};
            button=new GUIStyle(GUI.skin.button){fontSize=16,fixedHeight=32};
        }
        if(lab)Markers();
        var matrix=GUI.matrix;float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        float w=Screen.width/scale,h=Screen.height/scale;
        if(lab){
            var old=GUI.color;
            GUI.color=new Color32(62,67,81,255);
            GUI.DrawTexture(new Rect(0,0,w*.225f,h),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(w*.75f,0,w*.25f,h),Texture2D.whiteTexture);
            GUI.color=old;
        }
        GUILayout.BeginArea(new Rect(0,lab?0:68,w*.225f,lab?h:h-68),GUI.skin.box);
        leftScroll=GUILayout.BeginScrollView(leftScroll);
        if(lab){
            if(motionLab)LibraryUI();else L("设备交互验收室");
            if(B(simulate?"手动模拟   →   切换真实":"真实输入   →   切换模拟")){simulate=!simulate;ResetAll();}
            if(simulate)SimulateControls();
            else{
                L("键鼠 · Unity / Windows 当前状态");
                L("手柄 · "+padInfo);
                L(padBackground?"已收到失焦手柄输入":"失焦手柄输入未验证");
                L(Application.isFocused?"当前有焦点":"当前失焦");
                L(penAvailable?"Unity Pen 已连接":"未发现可读压感笔");
                L(inDrawingApp?"前台为绘画软件":"前台非白名单绘画软件");
            }
        }
        L("设备开关");Options();
        if(!lab && B("收起"))settings=false;
        GUILayout.EndScrollView();GUILayout.EndArea();
        if(lab){
            GUILayout.BeginArea(new Rect(w*.75f,0,w*.25f,h),GUI.skin.box);
            rightScroll=GUILayout.BeginScrollView(rightScroll);
            L(simulate?"模拟输入 · 非真机":"真实设备 · 本机");
            L(Activity+(wear?(buds?" + 耳塞":" + 耳机"):""));
            L("音乐 · "+(simulate?new[]{"关闭","打开","暂停","播放"}[Mathf.Clamp(playback,0,3)]:audioInfo+bassInfo));
            L("手柄 · "+(connected?"已连接":"未连接")+"   "+(buttons==0?"":"按下"));
            L(Active(M.Tablet)?(simulatedDrawing?"模拟绘画 · 无压感":(simulate?"模拟笔":"Unity Pen")+"  "+pressure.ToString("P0"))+(tipDown?" 落笔":" 抬笔"):"笔 · 待机");
            L((paused?"已暂停":speed<1?"慢放":"播放中")+"  ·  "+(listening?"律动":"呼吸"));
            StartRow();if(B(paused?"继续":"暂停"))paused=!paused;
            if(B("慢放")){paused=false;speed=speed==1?.25f:1;}
            if(B("逐帧")){paused=true;step=true;}EndRow();
            L("旋转 / 俯仰 / 缩放");
            angle=GUILayout.HorizontalSlider(angle,-180,180);
            elevation=GUILayout.HorizontalSlider(elevation,-70,40);
            zoom=GUILayout.HorizontalSlider(zoom,.6f,1.6f);
            StartRow();
            if(B("脸型")){PetCatalog.Preset(pet.look,true,facePreset=(facePreset+1)%6);pet.Apply();}
            if(B("体型")){PetCatalog.Preset(pet.look,false,bodyPreset=(bodyPreset+1)%6);pet.Apply();}
            EndRow();
            Switch(ref bones,"骨骼关节 · 青","");Switch(ref anchors,"挂点黄 / 目标紫 / 手心绿","");
            L("键盘收起 "+keyboardIdle.ToString("F1")+" 秒");
            keyboardIdle=GUILayout.HorizontalSlider(keyboardIdle,.5f,12);
            GUILayout.EndScrollView();GUILayout.EndArea();
        }
        GUI.matrix=matrix;
    }
}
