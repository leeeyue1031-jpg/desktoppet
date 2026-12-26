using System;
using System.IO;
using UnityEngine;
public class PetCreatorUI : MonoBehaviour
{
    public PetPreview pet;
    public Camera previewCamera;
    int category, slot;
    public bool editing=true;
    float yaw, zoom=1f;
    Vector2 gridScroll;
    string petName="Vanilla", message="";
    GUIStyle field, hint;
    readonly string[] categories={"脸型","体型","耳朵","尾巴","呆毛","眼睛","嘴巴","睫毛","胡须","腮红","毛色","装饰"};

    readonly string[] palette={"FDEBCD","FFF3E1","F3C6B5","D9AC83","9D7659","573C30","EFA7A8","D5D0EE","B7D5C7","C9DDEE","F5D77F","FFFFFF","E26058","FF944E","DBAD3E","9DAF69","579C8B","5291BC","8269AB","392E39"};
    void Awake() { if(!pet) pet=GetComponent<PetPreview>(); if(!previewCamera) previewCamera=Camera.main; if(pet) pet.creatorMode=true; }
    void Start() { if(!pet) { enabled=false; return; } petName=PlayerPrefs.GetString("DesktopPet.Name","Vanilla"); try { if(File.Exists(Path.Combine(Application.persistentDataPath,"Vanilla-v2.json"))) { pet.LoadLook(); editing=PlayerPrefs.GetInt("DesktopPet.Created",0)==0; }} catch(Exception e) { message=e.Message; } pet.Apply(); }
    void OnDisable() { if(pet) pet.creatorMode=false; }

    Texture2D icons, options, mouths;
    GUIStyle caption;
    void Label(Rect r,string value,int size=16,bool light=false)
    {
        caption.fontSize=size;
        caption.normal.textColor=light?Color.white:Ink;
        GUI.Label(r,value,caption);
    }
    int channel;
    static readonly int[] Rows = {91,105,112,120,128};
    static readonly string[] Channels = {"主色","次色","花纹色"};
    static readonly string[] Slots = {"胸饰","颈饰","眼镜","帽子","发夹","背饰"};
    static readonly Color Cream = new Color32(255,241,201,255);
    static readonly Color Gold = new Color32(255,182,25,255);
    static readonly Color Orange = new Color32(255,131,13,255);
    static readonly Color Ink = new Color32(72,47,36,255);
    static readonly Color Paper = new Color32(255,252,239,255);
    const int Coat=10, Decor=11;
    PetLook Look => pet.look;
    float Scale => Mathf.Min(Screen.width/1280f,Screen.height/720f);
    Vector2 Margin => new Vector2((Screen.width-1280*Scale)/2,(Screen.height-720*Scale)/2);

    void Update()
    {
        if(!previewCamera || !pet) return;
        var cam=previewCamera;
        cam.rect=editing ? new Rect((Margin.x+80*Scale)/Screen.width,(Margin.y+84*Scale)/Screen.height,
            484*Scale/Screen.width,540*Scale/Screen.height) : new Rect(0,0,1,1);
        cam.backgroundColor=Cream;
        cam.clearFlags=CameraClearFlags.SolidColor;
        var center=pet.transform.position+Vector3.up*1.26f;
        cam.transform.position=center+Quaternion.Euler(0,yaw,0)*new Vector3(0,.63f,6);
        cam.transform.LookAt(center);
        cam.orthographic=true;
        cam.orthographicSize=1.58f/zoom;
    }

    static void Box(Rect r,Color color,float radius=16)
    {
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
    }

    static void Tile(Rect r,Texture2D sheet,int index,int cols,int rows,Color tint)
    {
        var saved=GUI.color;
        GUI.color=tint;
        GUI.DrawTextureWithTexCoords(r,sheet,new Rect(index%cols/(float)cols,1-(index/cols+1f)/rows,1f/cols,1f/rows));
        GUI.color=saved;
    }

    static Rect Center(Rect r,float size) => new Rect(r.center.x-size/2,r.center.y-size/2,size,size);
    void Icon(Rect r,int id,Color tint) => Tile(r,icons,id,8,8,tint);
    string tooltip;
    bool Button(Rect r,string title,bool active=false,bool plain=false)
    {
        bool hover=r.Contains(Event.current.mousePosition);
        if(hover) tooltip=title;
        if(active || hover || !plain) Box(r,active?Orange:hover?new Color32(255,218,133,255):Paper);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }

    bool Tool(Rect r,int id,string title,bool active=false)
    {
        bool click=Button(r,title,active);
        Icon(Center(r,Mathf.Min(r.height,r.width)*.58f),id,active?Color.white:Ink);
        return click;
    }

    bool Save()
    {
        try
        {
            pet.Save();
            PlayerPrefs.SetString("DesktopPet.Name",petName);
            PlayerPrefs.Save();
            message="已保存";
            return true;
        }
        catch(Exception ex){message=ex.Message;return false;}
    }

    int Feature => category==6?2:category==7?1:category-5;
    string[] Items => category switch
    {
        0=>PetCatalog.Faces, 1=>PetCatalog.Bodies, Coat=>PetCatalog.Coats, Decor=>PetCatalog.Accessories[slot],
        _=>category<5?PetCatalog.Modules[category-2]:PetCatalog.Features[Feature]
    };
    string Current => category switch
    {
        0=>Look.face, 1=>Look.body, Coat=>Look.coat, Decor=>Look.accessories[slot],
        _=>category<5?Look.modules[category-2].id:Look.features[Feature].id
    };

    void Choose(int index)
    {
        string id=Items[index];
        pet.Edit(()=>
        {
            if(category<2) PetCatalog.Preset(Look,category==0,index);
            else if(category<5) Look.modules[category-2].id=id;
            else if(category<10) Look.features[Feature].id=id;
            else if(category==Coat) PetCatalog.Coat(Look,index);
            else Look.accessories[slot]=id;
        });
        message="";
    }

    void Grid()
    {
        var items=Items;
        string current=Current;
        int cols=category==Coat?5:4;
        float step=category==Coat?84:114;
        int rows=Mathf.CeilToInt(items.Length/(float)cols);
        float height=Mathf.Min(rows*step,category==Coat?504:470);
        float y=category==Decor?182:356-height*.5f;
        gridScroll=GUI.BeginScrollView(new Rect(category==Coat?590:570,y,category==Coat?440:482,height),gridScroll,new Rect(0,0,cols*step,rows*step));
        for(int i=0;i<items.Length;i++)
        {
            var r=new Rect(i%cols*step,i/cols*step,step-10,step-10);
            bool selected=items[i]==current;
            if(Button(r,"",selected,true)) Choose(i);
            if(category==6) Tile(Center(r,74),mouths,i,16,1,Color.white);
            else if(items[i]=="none") Icon(Center(r,step*.43f),0,selected?Color.white:Ink);
            else if(category==Decor && slot==0)
                Icon(Center(r,step*.56f),i,selected?Color.white:PetCatalog.ColorOf(Look.DecorationColor(0) ?? PetCatalog.BadgeColors[i]));
            else
            {
                int tile=category switch
                {
                    Coat=>50+i, Decor=>76+(slot-1)*3+i-1,
                    _=>category<5?category*10+i:Rows[Feature]+i
                };
                Tile(Center(r,step*(category>=5 && category<=9?.65f:.80f)),options,tile,10,15,Color.white);
            }
        }
        GUI.EndScrollView();
    }

    void Pair(int row,string title,int minus,int plus,float value,Action<float> set,float step=.1f)
    {
        float y=(category<2?108:110)+row*51;
        Label(new Rect(1040,y,93,42),title,16);
        if(Tool(new Rect(1135,y,57,41),minus,title+" −"))pet.Edit(()=>set(Mathf.Max(-1,value-step)));
        if(Tool(new Rect(1198,y,57,41),plus,title+" +"))pet.Edit(()=>set(Mathf.Min(1,value+step)));
        Box(new Rect(1138,y+42,114,3),new Color32(241,214,165,255),2);
        Box(new Rect(1138+108*(value+1)/2,y+40,6,6),Orange,3);
    }

    void PartColors()
    {
        bool decor=category==Decor;
        var part=decor?null:category<5?Look.modules[category-2]:Look.features[Feature];
        string current=decor?Look.DecorationColor(slot):part.tint;
        Label(new Rect(1052,324,121,36),(decor?Slots[slot]:categories[category])+"颜色");
        if(Tool(new Rect(1176,324,76,36),37,"恢复原色"))
            pet.Edit(()=>{
                if(decor) Look.TintDecoration(slot,null);
                else part.tint=category<5?"FFFFFF":new PetLook().features[Feature].tint;
            });
        for(int i=0;i<palette.Length;i++)
        {
            var r=new Rect(1056+i%4*51,368+i/4*50,46,46);
            var hex=palette[i];
            if(Button(r,"选色",current==hex,true))
                pet.Edit(()=>{if(decor) Look.TintDecoration(slot,hex); else part.tint=hex;});
            var color=PetCatalog.ColorOf(hex);
            Box(Center(r,37),color,18);
            if(current==hex) Icon(Center(r,21),39,color.grayscale>.5f?Ink:Color.white);
        }
    }

    void Adjust()
    {
        if(category<2)
        {
            int first=category==0?0:10;
            for(int i=0;i<(category==0?10:7);i++)
            {
                int k=first+i;
                Pair(i,PetCatalog.ShapeLabels[k],50,51,Look.shape[k],v=>
                {
                    Look.shape[k]=v;
                    if(category==0) Look.face="Custom"; else Look.body="Custom";
                });
            }
            return;
        }
        if(category==Coat){Colors();return;}
        if(category==Decor)
        {
            for(int i=0;i<Slots.Length;i++)
                if(Tool(new Rect(571+i*76,105,66,56),28+i,Slots[i],slot==i))
                {
                    slot=i;
                    gridScroll=Vector2.zero;
                    yaw=i==5?180:0;
                }
            if(Current=="none")return;
            Vector2 offset=Look.Offset(slot);
            Pair(0,"左右",46,47,offset.x,x=>Look.Place(slot,new Vector2(x,offset.y)),.2f);
            Pair(1,"上下",49,48,offset.y,y=>Look.Place(slot,new Vector2(offset.x,y)),.2f);
            if(slot==0)
            {
                Pair(2,"大小",45,44,Look.badgeSize,v=>Look.badgeSize=v);
                Pair(3,"旋转",43,42,Look.badgeAngle,v=>Look.badgeAngle=v);
            }
            if(Button(new Rect(798,25,117,48),"还原装饰位置"))
                pet.Edit(()=>{Look.Place(slot,Vector2.zero);if(slot==0)Look.badgeSize=Look.badgeAngle=0;});
            return;
        }
        var part=category<5?Look.modules[category-2]:Look.features[Feature];
        Pair(0,"大小",45,44,part.size,v=>part.size=v);
        Pair(1,"左右",46,47,part.x,v=>part.x=v);
        if(category<5)
        {
            Pair(2,"上下",49,48,part.z,v=>part.z=v);
            Pair(3,"前后",50,51,part.y,v=>part.y=v);
        }
        else
        {
            Pair(2,"上下",49,48,part.y,v=>part.y=v);
            Pair(3,"旋转",43,42,part.angle,v=>part.angle=v);
        }
        if(Button(new Rect(798,25,117,48),"还原部件"))
            pet.Edit(()=>part.x=part.y=part.z=part.size=part.angle=0);
    }

    string ColorAt(int n)=>n==0?Look.baseColor:n==1?Look.secondary:Look.marking;

    void Colors()
    {
        for(int i=0;i<3;i++)
        {
            var r=new Rect(1054+i*69,113,62,64);
            if(Button(r,Channels[i],channel==i)) channel=i;
            var c=PetCatalog.ColorOf(ColorAt(i));
            var dot=Center(r,32);dot.y-=10;Box(dot,c,16);
            Label(new Rect(r.x,r.y+39,r.width,22),Channels[i],15);
        }
        for(int i=0;i<palette.Length;i++)
        {
            var r=new Rect(1056+i%4*51,201+i/4*51,46,46);
            string hex=palette[i];
            bool current=ColorAt(channel)==hex;
            if(Button(r,Channels[channel],current,true)) pet.Edit(()=>Look.SetCoatColor(channel,hex));
            Box(Center(r,38),PetCatalog.ColorOf(hex),19);
            if(current) Icon(Center(r,22),39,PetCatalog.ColorOf(hex).grayscale>.5f?Ink:Color.white);
        }
        for(int i=0;i<3;i++)
        {
            int k=i;
            Color c=PetCatalog.ColorOf(ColorAt(channel));
            float y=477+i*50;
            Box(new Rect(1057,y+14,18,18),i==0?Color.red:i==1?Color.green:Color.blue,9);
            if(Tool(new Rect(1083,y,76,42),50,Channels[channel]+" −")) Change(k,c,-.05f);
            if(Tool(new Rect(1168,y,76,42),51,Channels[channel]+" +")) Change(k,c,.05f);
        }
        void Change(int index,Color c,float delta)
        {
            c[index]=Mathf.Clamp01(c[index]+delta);
            pet.Edit(()=>Look.SetCoatColor(channel,ColorUtility.ToHtmlStringRGB(c)));
        }
    }

    void Creator()
    {
        Box(new Rect(0,0,80,720),Gold,0);
        for(int i=0;i<categories.Length;i++)
        {
            var r=new Rect(9,7+i*59,70,56);
            bool active=category==i;
            if(active)Box(new Rect(r.x,r.y,88,56),Cream,22);
            if(r.Contains(Event.current.mousePosition))tooltip=categories[i];
            var icon=Center(r,29);
            icon.y-=9;
            if(i>=1 && i<=4)
            {
                Box(Center(icon,32),Paper,14);
                Tile(Center(icon,33),options,i*10,10,15,Color.white);
            }
            else if(i==6) Tile(Center(icon,30),mouths,0,16,1,Color.white);
            else if(i==8 || i==9) Tile(Center(icon,34),options,i==8?122:130,10,15,Color.white);
            else Icon(icon,16+i,active?Orange:Ink);
            Label(new Rect(r.x,r.y+32,r.width,22),categories[i],15);
            if(GUI.Button(r,GUIContent.none,GUIStyle.none))
            {
                if(category==Decor && slot==5)yaw=0;
                category=i;slot=0;gridScroll=Vector2.zero;message="";
            }
        }
        if(Button(new Rect(110,25,125,48),"朝向正面"))yaw=0;
        Icon(new Rect(122,34,30,30),54,Ink);
        Label(new Rect(154,25,73,48),"正面",16);
        if(Tool(new Rect(244,25,58,48),41,"缩小"))zoom=Mathf.Max(.65f,zoom-.1f);
        if(Tool(new Rect(311,25,58,48),40,"放大"))zoom=Mathf.Min(1.6f,zoom+.1f);
        if(Tool(new Rect(378,25,58,48),34,"撤销"))pet.Undo();
        if(Tool(new Rect(445,25,58,48),35,"重做"))pet.Redo();
        if(Tool(new Rect(929,25,58,48),36,"随机"))pet.MakeRandom();
        if(Tool(new Rect(996,25,58,48),37,"全部还原"))pet.Edit(()=>pet.look=new PetLook());
        if(Tool(new Rect(1063,25,78,48),38,"保存并退出",true) && Save())Application.Quit();
        if(Tool(new Rect(1150,25,98,48),39,"完成",true) && Save())
        {
            PlayerPrefs.SetInt("DesktopPet.Created",1);
            PlayerPrefs.Save();editing=false;yaw=0;
        }
        Label(new Rect(515,25,270,48),category==Decor?"装饰 · "+Slots[slot]:category==Coat?"花纹与颜色":categories[category],23);
        Adjust();
        if(category>=2 && category!=Coat && (category!=Decor || Current!="none"))
            Label(new Rect(798,25,117,48),category==Decor?"重置位置":"重置形状");
        if(category>=2 && category!=Coat && Current!="none") PartColors();
        Grid();
        Box(new Rect(183,645,276,49),Paper,24);
        Icon(new Rect(201,657,24,24),53,Ink);
        petName=GUI.TextField(new Rect(229,645,210,49),petName,24,field);
        var e=Event.current;
        if(new Rect(80,84,484,550).Contains(e.mousePosition))
        {
            if(e.type==EventType.MouseDrag && e.button==0){yaw+=e.delta.x*.5f;e.Use();}
            if(e.type==EventType.ScrollWheel){zoom=Mathf.Clamp(zoom-e.delta.y*.04f,.65f,1.6f);e.Use();}
        }
        GUI.Label(new Rect(562,655,688,38),string.IsNullOrEmpty(tooltip)?message:tooltip,hint);
    }

    void OnGUI()
    {
        if(!Application.isPlaying || !pet)return;
        if(!icons)icons=Resources.Load<Texture2D>("Creator/Icons");
        if(!mouths)mouths=Resources.Load<Texture2D>("Creator/Mouths");
        if(!options)options=Resources.Load<Texture2D>("Creator/Options");
        if(field==null)
        {
            field=new GUIStyle(GUI.skin.label){fontSize=22,alignment=TextAnchor.MiddleCenter,normal={textColor=Ink}};
            if(Application.platform==RuntimePlatform.WindowsPlayer || Application.platform==RuntimePlatform.WindowsEditor)
                field.font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},22);
            hint=new GUIStyle(field){fontSize=16};
            caption=new GUIStyle(hint);
        }
        var matrix=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(Margin,Quaternion.identity,new Vector3(Scale,Scale,1));
        tooltip="";
        if(editing)
        {
            float dx=Margin.x/Scale,dy=Margin.y/Scale;
            Box(new Rect(-dx,-dy,1280+2*dx,96+dy),Cream,0);
            Box(new Rect(-dx,636,1280+2*dx,84+dy),Cream,0);
            Box(new Rect(564,96,716+dx,540),Cream,0);
            Box(new Rect(-dx,96,80+dx,540),Cream,0);
            Creator();
        }
        else
        {
            if(Tool(new Rect(1100,25,68,52),53,"重新捏宠"))editing=true;
            if(Tool(new Rect(1178,25,68,52),52,"保存"))Save();
        }
        GUI.matrix=matrix;
    }
}

