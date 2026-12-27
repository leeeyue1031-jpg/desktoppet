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
    string petName="Vanilla";
    bool picking, naming;
    GUIStyle field;
    readonly string[] categories={"脸型","体型","耳朵","尾巴","呆毛","眼睛","嘴巴","睫毛","胡须","腮红","毛色","装饰"};

    readonly string[] palette={"FDEBCD","FFF3E1","F3C6B5","D9AC83","9D7659","573C30","EFA7A8","D5D0EE","B7D5C7","C9DDEE","F5D77F","FFFFFF","E26058","FF944E","DBAD3E","9DAF69","579C8B","5291BC","8269AB","392E39"};
    void Awake() { if(!pet) pet=GetComponent<PetPreview>(); if(!previewCamera) previewCamera=Camera.main; if(pet) pet.creatorMode=true; }
    void Start() { if(DesktopInputActivity.TypeTest || DesktopInputActivity.Smoke || DesktopInputActivity.CheckCreator || DesktopInputActivity.GameCheck){editing=DesktopInputActivity.CheckCreator;pet.Apply();return;} if(!pet) { enabled=false; return; } petName=PlayerPrefs.GetString("DesktopPet.Name","Vanilla"); try { if(File.Exists(Path.Combine(Application.persistentDataPath,"Vanilla-v2.json"))) { pet.LoadLook(); editing=PlayerPrefs.GetInt("DesktopPet.Created",0)==0; }} catch(Exception e) { Debug.LogWarning(e.Message); } pet.Apply(); }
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

    public void Reopen(bool decor){category=decor?Decor:0;slot=0;picking=naming=false;gridScroll=Vector2.zero;editing=true;yaw=0;zoom=1;}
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
        cam.orthographicSize=editing?1.58f/zoom:1.84f;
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

    bool Button(Rect r,string title,bool active=false,bool plain=false)
    {
        bool hover=r.Contains(Event.current.mousePosition);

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

            return true;
        }
        catch(Exception ex){Debug.LogWarning(ex.Message);return false;}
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
        picking=false;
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
                Icon(Center(r,step*.56f),i,PetCatalog.ColorOf(PetCatalog.BadgeColors[i]));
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
        bool shape=category<2, vertical=minus==49;
        float y=shape?108+row*51:239+row*75;
        float x=shape?1135:1067, w=shape?57:87, h=shape?41:60;
        if(shape) Label(new Rect(1040,y,93,42),title,16);
        bool left=Tool(new Rect(x,y,w,h),vertical?plus:minus,title);
        bool right=Tool(new Rect(x+w+10,y,w,h),vertical?minus:plus,title);
        if(left||right) pet.Edit(()=>set(Mathf.Clamp(value+(left==vertical?step:-step),-1,1)));
        float width=w*2+4;
        Box(new Rect(x+3,y+h+1,width,3),new Color32(241,214,165,255),2);
        Box(new Rect(x+3+(width-6)*(vertical?1-value:1+value)/2,y+h-1,6,6),Orange,3);
    }

    int PaintCount => category==Coat ? 3 : category==Decor && (Current=="witch"||Current=="wreath"||Current=="bell"||Current=="pack") ? 2 : 1;
    PartLook Part => category<5 ? Look.modules[category-2] : Look.features[Feature];
    string Swatch(int i)
    {
        if(category==Coat)return ColorAt(i);
        if(category!=Decor)return Part.tint;
        string paint=i==0?Look.DecorationColor(slot):Look.Trim(slot);
        if(paint!=null)return paint;
        if(slot==0)return PetCatalog.BadgeColors[Array.IndexOf(Items,Current)];
        foreach(var m in pet.meshes)
            if(m && m.enabled && m.name.StartsWith("Acc_") && PetLook.PaintRegion(m.name)==i)
                return ColorUtility.ToHtmlStringRGB(m.sharedMaterial.color);
        return "FFFFFF";
    }
    void Paint(string hex)
    {
        pet.Edit(()=>{
            if(category==Coat){
                if(hex==null){
                    var preset=new PetLook();
                    PetCatalog.Coat(preset,Array.IndexOf(PetCatalog.Coats,Look.coat));
                    if(channel==0) Look.baseColor=preset.baseColor;
                    if(channel==1){Look.secondary=preset.secondary;Look.customSecondary=false;}
                    if(channel==2){Look.marking=preset.marking;Look.customMarking=false;}
                }else Look.SetCoatColor(channel,hex);
            }else if(category==Decor){
                if(channel==0) Look.TintDecoration(slot,hex); else Look.SetTrim(slot,hex);
            }else Part.tint=hex??(category<5?"FFFFFF":new PetLook().features[Feature].tint);
        });
    }
    void PaintButtons()
    {
        int count=PaintCount;
        for(int i=0;i<count;i++){
            float y=category==Coat?210+i*86:count==1?138:99+i*66;
            var r=new Rect(1067,y,184,57);
            Box(new Rect(r.x,y+5,r.width,r.height),new Color32(233,203,143,255));
            if(Button(r,"",picking && channel==i)){channel=i;picking=true;}
            Icon(new Rect(r.x+14,y+11,35,35),category==Coat?56+i:26,Ink);
            Box(new Rect(r.x+62,y+9,109,39),new Color32(233,218,189,255),13);
            Box(new Rect(r.x+64,y+11,105,35),PetCatalog.ColorOf(Swatch(i)),12);
        }
    }
    void Picker()
    {
        Box(new Rect(565,118,477,496),Paper,32);
        if(Tool(new Rect(591,137,64,52),46,""))picking=false;
        if(Tool(new Rect(953,137,64,52),39,"",true))picking=false;
        var hex=Swatch(channel);
        Box(new Rect(683,143,240,42),PetCatalog.ColorOf(hex),21);
        for(int i=0;i<palette.Length;i++){
            var r=new Rect(599+i%5*83,208+i/5*77,71,71);
            bool active=hex==palette[i];
            if(Button(r,"",active,true))Paint(palette[i]);
            var c=PetCatalog.ColorOf(palette[i]);
            Box(Center(r,60),new Color32(235,216,185,255),30);
            Box(Center(r,56),c,28);
            if(active)Icon(Center(r,29),39,c.grayscale>.55f?Ink:Color.white);
        }
        for(int i=0;i<3;i++){
            var c=PetCatalog.ColorOf(hex);
            int x=591+i*145;
            Box(new Rect(x,552,22,22),i==0?Color.red:i==1?Color.green:Color.blue,11);
            bool down=Tool(new Rect(x+23,540,52,46),50,"");
            bool up=Tool(new Rect(x+76,540,52,46),51,"");
            if(down||up){c[i]=Mathf.Clamp01(c[i]+(up?.05f:-.05f));Paint(ColorUtility.ToHtmlStringRGB(c));}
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
        if(category==Coat)return;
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
            if(Tool(new Rect(1116,553,86,48),37,"还原装饰位置"))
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
        if(Tool(new Rect(1116,553,86,48),37,"还原部件"))
            pet.Edit(()=>part.x=part.y=part.z=part.size=part.angle=0);
    }

    string ColorAt(int n)=>n==0?Look.baseColor:n==1?Look.secondary:Look.marking;

    // Rounded silhouettes keep the pet parts legible at small sizes.
    void PetIcon(Rect r,int i,bool active)
    {
        var fur=active?Orange:Color.white;
        var blush=new Color32(255,143,121,255);
        void Dot(float x,float y,float w,float h,Color c)
        {
            Box(new Rect(r.center.x+x-w/2,r.center.y+y-h/2,w,h),c,Mathf.Min(w,h)/2);
        }
        if(i==0){Icon(Center(r,44),54,active?Orange:Color.white);return;}
        if(i==1){
            Dot(0,0,31,37,fur);Dot(0,3,19,22,new Color32(255,218,159,255));
            for(int sign=-1;sign<=1;sign+=2){Dot(sign*15,-5,11,19,fur);Dot(sign*10,16,14,10,fur);}
            Dot(0,3,5,4,blush);
        }else if(i==2){
            for(int sign=-1;sign<=1;sign+=2){Dot(sign*12,-6,16,29,fur);Dot(sign*12,-7,8,18,blush);}
            Dot(0,7,38,22,fur);
            Dot(-7,6,4,5,Ink);Dot(7,6,4,5,Ink);Dot(0,10,5,3,blush);
        }else if(i==3){
            Dot(-5,13,24,10,fur);Dot(7,6,19,22,fur);Dot(10,-6,20,23,fur);
            Dot(5,-11,22,15,fur);Dot(1,-13,10,8,blush);
        }else if(i==4){
            Dot(0,11,36,12,fur);Dot(5,0,9,20,fur);
            Dot(0,-9,19,16,fur);Dot(-7,-6,11,14,fur);
            Dot(-3,-6,7,6,active?Cream:Gold);
            Dot(-9,11,4,4,Ink);Dot(9,11,4,4,Ink);
        }else if(i==6) Tile(Center(r,40),mouths,0,16,1,Color.white);
        else if(i==8 || i==9) Tile(Center(r,40),options,i==8?122:130,10,15,Color.white);
        else Icon(Center(r,39),16+i,active?Orange:Color.white);
    }

    void Creator()
    {
        Box(new Rect(0,0,80,720),Gold,0);
        for(int i=0;i<categories.Length;i++)
        {
            var r=new Rect(9,7+i*59,70,56);
            bool active=category==i;
            if(active)Box(new Rect(r.x,r.y,88,56),Cream,22);
            PetIcon(r,i,active);
            if(GUI.Button(r,GUIContent.none,GUIStyle.none))
            {
                if(category==Decor && slot==5)yaw=0;
                naming=false;
                category=i;slot=0;gridScroll=Vector2.zero;picking=false;
            }
        }
        if(Tool(new Rect(177,25,58,48),54,"朝向正面"))yaw=0;
        if(Tool(new Rect(244,25,58,48),41,"缩小"))zoom=Mathf.Max(.65f,zoom-.1f);
        if(Tool(new Rect(311,25,58,48),40,"放大"))zoom=Mathf.Min(1.6f,zoom+.1f);
        if(!picking && Tool(new Rect(378,25,58,48),34,"撤销"))pet.Undo();
        if(!picking && Tool(new Rect(445,25,58,48),35,"重做"))pet.Redo();
        if(!picking && Tool(new Rect(929,25,58,48),36,"随机"))pet.MakeRandom();
        if(!picking && Tool(new Rect(996,25,58,48),37,"全部还原"))pet.Edit(()=>pet.look=new PetLook());
        if(Tool(new Rect(1063,25,78,48),38,"保存并退出",true) && Save())Application.Quit();
        if(Tool(new Rect(1150,25,98,48),39,"完成",true) && Save())
        {
            PlayerPrefs.SetInt("DesktopPet.Created",1);
            PlayerPrefs.Save();editing=false;picking=false;naming=false;yaw=0;zoom=1;
        }
        if(!picking) Adjust();
        if(category>=2 && Current!="none") PaintButtons();
        if(picking) Picker(); else Grid();
        if(Tool(new Rect(294,650,56,48),53,"改名",naming))naming=!naming;
        if(naming){
            Box(new Rect(356,650,207,48),Paper,22);
            petName=GUI.TextField(new Rect(360,650,199,48),petName,24,field);
        }
        var e=Event.current;
        if(new Rect(80,84,484,550).Contains(e.mousePosition))
        {
            if(e.type==EventType.MouseDrag && e.button==0){yaw+=e.delta.x*.5f;e.Use();}
            if(e.type==EventType.ScrollWheel){zoom=Mathf.Clamp(zoom-e.delta.y*.04f,.65f,1.6f);e.Use();}
        }

    }

    void OnGUI()
    {
        if(!Application.isPlaying || !pet || !editing)return;
        if(!icons)icons=Resources.Load<Texture2D>("Creator/Icons");
        if(!mouths)mouths=Resources.Load<Texture2D>("Creator/Mouths");
        if(!options)options=Resources.Load<Texture2D>("Creator/Options");
        if(field==null)
        {
            field=new GUIStyle(GUI.skin.label){fontSize=22,alignment=TextAnchor.MiddleCenter,normal={textColor=Ink}};
            if(Application.platform==RuntimePlatform.WindowsPlayer || Application.platform==RuntimePlatform.WindowsEditor)
                field.font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},22);

            caption=new GUIStyle(field);
        }
        var matrix=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(Margin,Quaternion.identity,new Vector3(Scale,Scale,1));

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
