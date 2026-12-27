using UnityEngine;

public partial class DesktopInputActivity {
    int menuPage;
    GUIStyle menuLabel;
    Texture2D menuIcons;
    Font uiFont;
    bool released,reads=true,videos=true;
    Vector2 menuPoint;
    float saveAt;
    static Color coffee=new Color32(91,59,47,255),cream=new Color32(255,249,230,255),
        honey=new Color32(255,212,113,255),pink=new Color32(255,205,190,255);
    void LoadCompanion(){
        if(lab)return;
        totals=JsonUtility.FromJson<Totals>(PlayerPrefs.GetString(Pref+"counts","{}"))??new Totals();
        pet.tracking=Flag("eyes");autonomous=Flag("life");procedural=Flag("motion");
        reads=Flag("reads");videos=Flag("videos");
    }
    void SaveCompanion(){
        if(TypeTest || lab || simulate || !creator)return;
        if(totals!=null)PlayerPrefs.SetString(Pref+"counts",JsonUtility.ToJson(totals));
        desktop.Save();PlayerPrefs.Save();
    }
    static void Card(Rect r,Color c,float radius=14)=>GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
    void Title(Rect r,string title,int size=16){
        menuLabel.fontSize=size;
        GUI.Label(r,title,menuLabel);
    }
    bool Tile(Rect r,int icon,string title,Color color){
        bool hot=r.Contains(menuPoint);
        Card(r,hot?honey:color);
        if(menuIcons && icon>=0){
            var c=GUI.color;GUI.color=coffee;
            GUI.DrawTextureWithTexCoords(new Rect(r.x+11,r.center.y-11,22,22),menuIcons,new Rect(icon%8/8f,1-(icon/8+1)/8f,.125f,.125f));
            GUI.color=c;
            r.xMin+=28;
        }
        Title(r,title);
        return desktop.Active?hot && released && Event.current.type==EventType.Repaint:GUI.Button(new Rect(r.x-(icon>=0?28:0),r.y,r.width+(icon>=0?28:0),r.height),GUIContent.none,GUIStyle.none);
    }
    static Rect Cell(int index)=>new(14+index%2*166,60+index/2*54,158,46);
    bool Item(int n,int icon,string caption,bool on=false)=>Tile(Cell(n),icon,caption,on?pink:Color.white);
    void Toggle(int i,int icon,string title,ref bool value,string key){
        if(!Item(i,icon,title,value))return;
        value=!value;PlayerPrefs.SetInt(Pref+key,value?1:0);SaveCompanion();
    }
    void Request(string id,float seconds=0){
        sessions.Stop((PetActivityMode)15);manual=id!="Idle";Perform(id,seconds);settings=false;menuPage=0;
    }
    void Menu(){
        if(!settings){released=false;menuPage=0;return;}
        if(menuLabel==null){
            menuIcons=Resources.Load<Texture2D>("Creator/Icons");
            menuLabel=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,normal={textColor=coffee}};
            if(Application.platform==RuntimePlatform.WindowsPlayer || Application.platform==RuntimePlatform.WindowsEditor){
                uiFont=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},20);
                menuLabel.font=uiFont;
            }
        }
        var old=GUI.matrix;float scale=Mathf.Min(1.2f,Mathf.Min(Screen.width,Screen.height)/360f);
        Vector2 margin=new((Screen.width-352*scale)/2,(Screen.height-342*scale)/2);
        menuPoint=(new Vector2(desktop.pointer.x,Screen.height-desktop.pointer.y)-margin)/scale;
        GUI.matrix=Matrix4x4.TRS(margin,Quaternion.identity,new Vector3(scale,scale,1));
        Card(new Rect(0,4,352,342),new Color32(209,145,92,255),26);
        Card(new Rect(0,0,352,342),cream,26);
        Title(new Rect(10,10,268,40),menuPage switch{1=>"联动  ·  桃色已开启",2=>"陪伴记录",3=>"偏好  ·  桃色已开启",_=>"今天一起做什么？"},19);
        if(Tile(new Rect(288,10,48,38),-1,menuPage==0?"关闭":"返回",honey)){
            if(menuPage==0)settings=false;
            menuPage=0;
        }else if(menuPage==0){
            if(Item(0,54,"重新捏宠") || Item(1,1,"更换装饰")){
                creator.Reopen(menuPoint.x>176);settings=false;
            }
            if(Item(2,36,"小游戏",true))OpenGames();
            if(Item(3,5,"休息一下"))Request("Sleep");
            if(Item(4,41,"缩小"))desktop.size=Mathf.Max(260,desktop.size-36);
            if(Item(5,40,"放大"))desktop.size=Mathf.Min(680,desktop.size+36);
            if(Item(6,48,"窗口置顶",desktop.top))desktop.top=!desktop.top;
            if(Item(7,6,"活动联动"))menuPage=1;
            if(Item(8,3,"日常手账"))menuPage=2;
            if(Item(9,4,"偏好设置"))menuPage=3;
        }else if(menuPage==1){
            Toggle(0,6,"键盘",ref keyboardEnabled,"keyboard");Toggle(1,3,"鼠标",ref mouseEnabled,"mouse");
            Toggle(2,2,"音乐",ref musicEnabled,"music");Toggle(3,36,"手柄",ref padEnabled,"pad");
            Toggle(4,53,"数位板",ref tabletEnabled,"tablet");Toggle(5,54,"阅读",ref reads,"reads");
            Toggle(6,55,"视频",ref videos,"videos");Toggle(7,22,"眼睛追踪",ref pet.tracking,"eyes");
            Toggle(8,4,"自主行为",ref autonomous,"life");Toggle(9,1,"动态表现",ref procedural,"motion");
        }else if(menuPage==3){
            Toggle(0,54,buds?"入耳式":"头戴式",ref buds,"buds");
            Toggle(1,53,"鼠标模拟笔",ref allowMouseDrawing,"fallback");
            if(Item(2,52,"一起读书"))Request("Read",120);
            if(Item(3,55,"一起看片"))Request("WatchVideo",120);
            if(Item(4,0,"结束陪伴"))Request("Idle");
            if(Item(5,3,"打招呼"))Request("Wave");
            if(Item(6,5,"睡一会儿"))Request("Sleep");
            if(Item(7,2,"互动玩耍"))Request("Celebrate");
            if(Tile(new Rect(14,276,324,46),38,"退出桌宠",pink))Application.Quit();
        }else if(menuPage==5){
            for(int i=0;i<6;i++)if(Item(i,36,shelfNames[i]))BagPage(i);
        }else if(menuPage==4)DataPage();else {
            for(int i=0;i<6;i++)if(Item(i,new[]{3,54,36,6,48,4}[i],tabsDaily[i]))DailyOpen(i);
            if(Item(6,3,"旧版累计"))menuPage=4;
            if(Item(7,6,"打字设置"))BagPage(5);
            if(Item(8,36,"宝箱",true))BagPage(0);
            if(Item(9,54,"背包装扮"))menuPage=5;
            
        }
        GUI.matrix=old;
        if(Event.current.type==EventType.Repaint)released=false;
    }
}
