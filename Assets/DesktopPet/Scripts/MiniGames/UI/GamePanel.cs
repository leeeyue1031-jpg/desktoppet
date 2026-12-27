using PetGames;
using UnityEngine;
using GM=PetGames.Mode;

public partial class DesktopInputActivity {
    static readonly Color InkMini=C(0x513b44),Milk=C(0xfff9e9),Peach=C(0xffb7a3),BlueMini=C(0xa6def1),Lime=C(0xb7e5cb),Lemon=C(0xffd66f);
    static readonly string[] GameNames={"鱼爪井字棋","数字炸弹","俄罗斯水枪"};
    static readonly string[] Intro={"你用蓝色小鱼，宠物用粉色猫爪。横、竖或斜着连成三个就赢。每局交换先手。","轮流猜一个范围内的整数。猜完会缩小范围，踩中隐藏数字的一方输掉本局。","六个位置只有一颗水弹。随机先手，轮流按下玩具水枪，喷到水的一方输。"};
    static readonly string[] Short={"抢先连成一条线","小心藏起来的数字","轮流试试谁会湿透"};
    static readonly string[] Policies={"公平","日常","调皮"},Levels={"简单","普通","困难"};
    static readonly string[] RulesText={"全程遵守规则。","宠物偶尔做假动作，结果不变。","留意小动作，及时点「抓现行」。"};
    static readonly string[] MovesCN="坐着 思考 张望 伸手 抓取 庆祝 难过 生气 紧张 心虚 偷看 藏物 捂眼 捂耳 放松 大笑 得意 震惊 哭泣 拍桌 转身 请求 装睡 摸头 甩水 掀棋盘".Split();
    readonly Color[] themes={BlueMini,Peach,Lemon};
    GUIStyle gameLabel;
    Font gameFont;
    Vector2 uiMouse;
    float uiScale=>Mathf.Min(Screen.width/960f,Screen.height/720f);
    Vector2 offset=>new((Screen.width-960*uiScale)*.5f,(Screen.height-720*uiScale)*.5f);
    static Color C(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
    static Color Fade(Color c,float a){c.a=a;return c;}
    static Rect BoxAt(float x,float y,float w,float h)=>new(x-w/2,y-h/2,w,h);
    void FrameGame(){
        var c=playCam;
        c.rect=new Rect(0,0,1,1);c.orthographic=true;c.orthographicSize=Screen.height/(2*uiScale*171);
        c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=C(0xbbe5d8);
        var center=new Vector3(-(480-284)/171f,1.04f,.68f);
        c.transform.position=center+Quaternion.Euler(-28,0,0)*Vector3.forward*7;
        c.transform.LookAt(center);
    }
    Vector2 Project(Vector3 pos){
        Vector3 p=playCam.WorldToScreenPoint(pos);
        return (new Vector2(p.x,Screen.height-p.y)-offset)/uiScale;
    }
    void TextAt(Rect r,string value,int size=20,bool left=false,Color? color=null){
        gameLabel.hover.textColor=gameLabel.active.textColor=gameLabel.normal.textColor=color??InkMini;
        gameLabel.alignment=left?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter;
        gameLabel.fontSize=size;
        GUI.Label(r,value,gameLabel);
    }
    void Soft(Rect r,Color color,float radius=20){
        var shadow=r;shadow.y+=5;
        Card(shadow,Fade(C(0x5c5148),.16f),radius);
        Card(r,color,radius);
    }
    void Dot(float x,float y,float size,Color c)=>Card(BoxAt(x,y,size,size),c,size*.5f);
    void Stroke(Vector2 a,Vector2 b,float width,Color color){
        var old=GUI.matrix;var d=b-a;
        GUI.matrix=old*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg),Vector3.one);
        Card(new Rect(-width/2,-width/2,d.magnitude+width,width),color,width/2);
        GUI.matrix=old;
    }
    bool Tap(Rect r){
        if(!PlayingGames || nextClick>Time.unscaledTime)return false;
        if(!GUI.Button(r,GUIContent.none,GUIStyle.none))return false;
        nextClick=Time.unscaledTime+.055f;
        Sound(0);return true;
    }
    bool ButtonAt(Rect r,string title,Color color,int size=19){
        if(r.Contains(uiMouse)) {r.y-=2;color=Color.Lerp(color,Color.white,.20f);}
        Soft(r,color,Mathf.Min(18,r.height*.38f));TextAt(r,title,size);
        return Tap(r);
    }
    void Symbol(int index,float x,float y){
        Dot(x,y,78,themes[index]);
        if(index==0){
            Card(BoxAt(x-8,y+5,37,22),C(0x358eb3),12);Dot(x-16,y+2,5,InkMini);
            for(int i=-1;i<=1;i+=2)Stroke(new Vector2(x+8,y+5),new Vector2(x+18,y+5+i*8),8,C(0x358eb3));
            Dot(x+12,y-11,13,C(0xe65f62));for(int i=-1;i<=1;i++)Dot(x+12+7*i,y-20+Mathf.Abs(i)*3,6,C(0xe65f62));
        }else if(index==1){
            Stroke(new Vector2(x,y-14),new Vector2(x+13,y-25),5,InkMini);
            Dot(x+14,y-25,12,Lemon);Dot(x,y+5,47,C(0x65577c));Card(BoxAt(x,y+5,34,18),InkMini,6);
            TextAt(BoxAt(x,y+4,40,22),"07",14,false,Lemon);
        }else{
            Stroke(new Vector2(x+9,y),new Vector2(x+16,y+21),13,C(0x258892));
            Card(BoxAt(x-5,y,48,20),C(0x238795),7);Card(BoxAt(x+7,y-4,38,26),C(0x62cacf),12);
            Dot(x+13,y-9,21,C(0x5395d8));Dot(x-5,y-3,5,InkMini);
            Card(BoxAt(x-26,y,9,20),C(0xff8355),4);
        }
    }
    void LibraryShelf(){
        TextAt(new Rect(582,66,330,56),"选一个小游戏",29,true);
        TextAt(new Rect(582,118,330,34),"和你的小伙伴面对面玩一局",17,true,C(0x917265));
        for(int i=0;i<3;i++){
            var r=new Rect(578,178+143*i,330,124);
            bool hover=r.Contains(uiMouse);
            Soft(r,hover?Color.Lerp(themes[i],Color.white,.58f):Color.white,24);
            Symbol(i,627,r.center.y+(hover?Mathf.Sin(gameTime*7)*3:0));
            TextAt(new Rect(680,r.y+20,213,45),GameNames[i],23,true);
            TextAt(new Rect(680,r.y+65,219,33),Short[i],16,true,C(0x866867));
            if(Tap(r))SelectGame((Game)i);
        }
        TextAt(new Rect(578,616,330,35),"随时暂停，随时回来",16);
    }
    int Tabs(float y,string[] titles,int pick){
        for(int i=0;i<3;i++)if(ButtonAt(new Rect(578+112*i,y,103,43),titles[i],i==pick?Lemon:Color.white,17))pick=i;
        return pick;
    }
    static readonly string[] Sizes={"1 – 50","1 – 100","1 – 500"},Series={"单局","三局两胜","五局三胜"};
    void SetupPanel(){
        int g=(int)selected;
        Symbol(g,626,108);
        TextAt(new Rect(681,76,227,64),GameNames[g],26,true);
        TextAt(new Rect(583,165,316,92),Intro[g],18,true);
        TextAt(new Rect(580,258,330,34),selected==Game.Water?"比赛局数":"对手难度",17,true);
        if(selected==Game.Water)best=2*Tabs(298,Series,(best-1)/2)+1;
        else level=Tabs(298,Levels,level);
        if(selected==Game.Bomb){
            int k=Tabs(358,Sizes,lower!=1?-1:upper==50?0:upper==100?1:upper==500?2:-1);
            if(k>=0){lower=1;upper=k==0?50:k==1?100:500;}
        }
        TextAt(new Rect(580,416,330,32),"互动模式",17,true);
        policy=(GM)Tabs(455,Policies,(int)policy);
        TextAt(new Rect(580,512,330,39),RulesText[(int)policy],16,true);
        if(ButtonAt(new Rect(578,578,99,64),"返回",Color.white))Shelf();
        if(ButtonAt(new Rect(688,578,219,64),"开始游戏",themes[g],23))NewMatch();
    }
    void AddDigit(int n){
        if(entry.Length>=3 || (entry.Length==0 && n==0))return;
        entry+=n;
    }
    void ConfirmGuess(){
        if(int.TryParse(entry,out int n) && PlayValue(n))return;
        Say("要在当前范围内选哦",Move.LookAround,.85f);entry="";Sound(3);
    }
    void Keypad(Match r){
        bool human=screen==Step.Human;
        var e=Event.current;
        if(e.type==EventType.KeyDown && human && Application.isFocused){
            var k=e.keyCode;
            if(k>=KeyCode.Alpha0 && k<=KeyCode.Alpha9)AddDigit(k-KeyCode.Alpha0);
            else if(k>=KeyCode.Keypad0 && k<=KeyCode.Keypad9)AddDigit(k-KeyCode.Keypad0);
            else if(k==KeyCode.Backspace && entry.Length>0)entry=entry.Substring(0,entry.Length-1);
            else if(k==KeyCode.Return || k==KeyCode.KeypadEnter)ConfirmGuess();
            e.Use();
        }
        TextAt(new Rect(582,190,320,49),r.Bomb.Low+"  —  "+r.Bomb.High,30);
        Card(new Rect(582,248,320,50),C(0xffebce),15);
        TextAt(new Rect(582,248,320,50),!human?"正在思考…":entry.Length>0?entry:"输入一个数字",22);
        for(int i=0;i<12;i++){
            int digit=(i+1)%11;
            string label=i==9?"退格":i==11?"确定":digit.ToString();
            var rect=new Rect(582+i%3*109,312+i/3*53,101,44);
            if(ButtonAt(rect,label,i==11?Lemon:Color.white,i%3==0 || i==11?19:20) && human){
                if(i==9){if(entry.Length>0)entry=entry.Substring(0,entry.Length-1);}
                else if(i==11)ConfirmGuess();else AddDigit(digit);
            }
        }
    }
    void BoardInput(Match r){
        if(selected==Game.Bomb){
            var pt=Project(table.Dial.position);
            TextAt(BoxAt(pt.x,pt.y,108,52),r.Last<0?"?":r.Last.ToString("000"),27,false,Lemon);
        }
        if(selected==Game.Nine){
            var line=r.Board.Line;
            if(line!=null)Stroke(Project(table.Sockets[line[0]].position),Project(table.Sockets[line[2]].position),8,Fade(InkMini,.74f));
            if(screen!=Step.Human || r.Paused)return;
            for(int i=0;i<9;i++){
                var pt=Project(table.Sockets[i].position+Vector3.up*.034f);
                var rect=BoxAt(pt.x,pt.y,99,55);
                if(r.Board.Cells[i]!=0)continue;
                if(rect.Contains(uiMouse)){
                    Card(BoxAt(pt.x,pt.y,49,22),Fade(C(0x3286bc),.6f),11);
                    for(int s=-1;s<=1;s+=2)Stroke(pt+Vector2.right*20,pt+new Vector2(30,8*s),8,Fade(C(0x3286bc),.58f));
                }
                if(Tap(rect)){PlayValue(i);break;}
            }
        }else if(selected==Game.Water && screen==Step.Human && !r.Paused && Tap(new Rect(120,387,329,176)))PlayValue(0);
    }
    void RoundPanel(Match r){
        int g=(int)selected;
        TextAt(new Rect(580,55,330,55),GameNames[g],26,true);
        TextAt(new Rect(580,105,334,38),"第 "+r.Round+" 局     你  "+r.PlayerScore+"  :  "+r.PetScore+"  宠物",19,true);
        if(r.Paused){
            TextAt(new Rect(576,213,330,96),"休息一下",30);
            if(ButtonAt(new Rect(582,351,320,63),"继续",Lemon))r.Paused=false;
            if(ButtonAt(new Rect(582,434,320,58),"重新开始",Peach))NewMatch();
            if(ButtonAt(new Rect(582,516,320,58),"返回选游戏",Color.white))Shelf();
            return;
        }
        BoardInput(r);
        if(screen==Step.Over){
            Symbol(g,746,227);
            string title=r.Winner==3?"不分胜负":r.Winner==1?"你赢啦！":"宠物赢啦！";
            TextAt(new Rect(575,287,333,64),title,32);
            TextAt(new Rect(575,352,333,44),selected==Game.Bomb?"炸弹数字   "+r.Last:selected==Game.Water?(r.Complete?"比赛结束":"本局结束"):"本局落子   "+r.Turns,19);
            TextAt(new Rect(575,408,334,50),r.Record.Length>0?r.Record:"本局没有小动作",18);
            if(ButtonAt(new Rect(581,493,321,57),r.Complete?"再来一场":"下一局",Lemon)){
                if(r.Complete)NewMatch();else ContinueRound();
            }
            if(ButtonAt(new Rect(581,577,153,53),"重开",Peach))NewMatch();
            if(ButtonAt(new Rect(751,577,151,53),"换游戏",Color.white))Shelf();
            return;
        }
        Card(new Rect(580,148,325,38),r.Side==1?BlueMini:Peach,18);
        TextAt(new Rect(580,148,325,38),r.Side==1?"轮到你了":"宠物的回合",18);
        if(selected==Game.Bomb)Keypad(r);
        else if(selected==Game.Water){
            TextAt(new Rect(580,220,325,62),"还剩 "+r.Drum.Remaining+" 个位置",26);
            for(int i=0;i<6;i++)Dot(620+49*i,322,36,i<r.Drum.Remaining?C(0x59bfda):C(0xecdcbf));
            TextAt(new Rect(580,363,325,38),"先赢 "+r.Required+" 局获胜",18);
            if(ButtonAt(new Rect(582,425,320,75),r.Side==1?"按下水枪":"等一下…",r.Side==1?BlueMini:Color.white,24))PlayValue(0);
        }else{
            Symbol(0,742,265);
            TextAt(new Rect(580,322,325,49),"你是小鱼 · 宠物是猫爪",20);
            TextAt(new Rect(587,375,313,72),r.Side==1?"点击桌上空格放下小鱼":"让我想想放哪里…",18);
            TextAt(new Rect(587,465,313,42),"第 "+(r.Turns+1)+" 手",18);
        }
        if(r.Trying)Card(new Rect(584,534,318*(1-r.Progress),7),C(0xf88361),4);
        if(policy!=GM.Fair && ButtonAt(new Rect(582,550,320,50),r.Cooldown>0?"等一下 "+r.Cooldown.ToString("0.0"):"抓现行",r.Trying?Peach:Color.white) && r.Cooldown<=0)CatchPet();
        if(ButtonAt(new Rect(582,615,154,42),"暂停",Color.white,17))r.Paused=true;
        if(ButtonAt(new Rect(748,615,154,42),"返回",Color.white,17))Shelf();
    }
    void Effects(Match r){
        string line=gameTime<noticeEnd?noticeGame:r.Trying?(screen==Step.Scheme?"左看看，右看看…":r.TrickName+" …"):
            screen==Step.Over?(r.Streak>=5?"还敢再来吗？":r.Streak<=-5?"摸摸我好吗？":r.Winner==3?"再比一次！":r.Winner==2?"嘿嘿，我赢了！":"下次一定赢你！"):
            Tension()>=.79f?"我可以不看吗？":r.Side==2?"唔……":"到你啦！";
        if(r.Trying || r.State==Step.Human || r.State==Step.Think || r.State==Step.Over){
            if(Tap(new Rect(128,96,318,r.Trying?391:276))){
                if(screen==Step.Over){Say("好啦，继续玩吧！",Move.PatReaction,1.45f);}
                else if(r.Trying)CatchPet();
            }
        }
        var bubble=BoxAt(278,644,325,50);
        Soft(bubble,Milk,24);TextAt(bubble,line,19);
        var face=Project(new Vector3(0,1.6f,.68f));
        if(r.Trying || currentMove is Move.Angry or Move.Shocked or Move.Guilty)
            TextAt(new Rect(397,105,65,68),currentMove==Move.Guilty?"?":"!",42,false,C(0xd45f49));
        if(currentMove is Move.Nervous or Move.Cry or Move.ShakeWater){
            for(int s=-1;s<=1;s+=2)Dot(face.x+s*80,face.y+12+Mathf.Repeat(gameTime*38,36),15,BlueMini);
        }
        if(r.State!=Step.Over || r.Age>1.8f || r.Winner==3)return;
        float p=r.Age/1.8f;
        bool water=selected==Game.Water;
        var center=water && r.Winner==2?new Vector2(456,359):face;
        if(selected==Game.Bomb)for(int i=0;i<9;i++){
            Dot(278+Mathf.Sin(3.2f*i)*130*p,440-213*p+Mathf.Sin(i)*52,68+p*74,Fade(C(0x8c7c97),.59f*(1-p)));
        }
        for(int i=0;i<40;i++){
            float x=center.x+Mathf.Sin(i*2.39f)*(water && r.Winner==2?552:227)*p;
            float y=center.y+50+431*p*p-(163+164*Mathf.Cos(i*7.7f))*p;
            var col=Fade(water?i%2==0?C(0x57b8ed):BlueMini:themes[i%3],1-p);
            if(water)Card(BoxAt(x,y,13,22),col,7);
            else if(i%3==0){Stroke(new Vector2(x-8,y),new Vector2(x+8,y),5,col);Stroke(new Vector2(x,y-8),new Vector2(x,y+8),5,col);}
            else Card(BoxAt(x,y,12,16),col,3);
        }
    }
    int earChoice;
    void ToolsPanel(){
        var r=GameRound;
        Soft(new Rect(553,30,380,660),Milk,30);
        TextAt(new Rect(576,49,330,48),"小游戏验收   /   "+screen,20);
        for(int i=0;i<3;i++)if(ButtonAt(new Rect(577+112*i,104,104,45),GameNames[i],themes[i],16)){selected=(Game)i;NewMatch();}
        level=Tabs(161,Levels,level);policy=(GM)Tabs(218,Policies,(int)policy);
        if(ButtonAt(new Rect(577,277,328,40),"按当前设置开局",Lemon,17))NewMatch();
        if(ButtonAt(new Rect(577,328,328,40),"强制作弊演示（新调皮局）",Peach,17)){
            policy=GM.Trick;NewMatch(true);r=GameRound;
            r.Scheme();SyncTurn();
            showDebug=false;
        }
        if(ButtonAt(new Rect(577,380,157,39),"宠物胜",Color.white,17)){if(r==null||r.State==Step.Over)NewMatch();GameRound.Finish(2);showDebug=false;}
        if(ButtonAt(new Rect(746,380,158,39),"宠物负",Color.white,17)){if(r==null||r.State==Step.Over)NewMatch();GameRound.Finish(1);showDebug=false;}
        if(ButtonAt(new Rect(577,431,59,39),"◀",Color.white))debugMotion=(debugMotion+25)%26;
        if(ButtonAt(new Rect(845,431,59,39),"▶",Color.white))debugMotion=(debugMotion+1)%26;
        if(ButtonAt(new Rect(647,431,187,39),"播放 · "+MovesCN[debugMotion],Lime,17))Say(MovesCN[debugMotion],(Move)debugMotion,3);
        if(ButtonAt(new Rect(577,482,103,39),"脸型",Color.white,17)){PetCatalog.Preset(pet.look,true,facePreset=(facePreset+1)%6);pet.Apply();}
        if(ButtonAt(new Rect(689,482,103,39),"体型",Color.white,17)){PetCatalog.Preset(pet.look,false,bodyPreset=(bodyPreset+1)%6);pet.Apply();}
        if(ButtonAt(new Rect(801,482,103,39),"耳朵",Color.white,17)){pet.look.modules[0].id=PetCatalog.Modules[0][earChoice=(earChoice+1)%PetCatalog.Modules[0].Length];pet.Apply();}
        if(ButtonAt(new Rect(577,533,157,39),"速度 "+gameSpeed.ToString("0.##"),BlueMini,17))gameSpeed=gameSpeed>=2?.25f:gameSpeed*2;
        if(ButtonAt(new Rect(746,533,158,39),"接触点",contacts?Peach:Color.white,17))contacts=!contacts;
        if(ButtonAt(new Rect(577,586,327,44),"恢复默认",Color.white,17)){
            pet.look=new PetLook();pet.Apply();level=1;policy=GM.Daily;selected=Game.Nine;best=3;
            gameSpeed=1;lower=1;upper=100;contacts=false;Shelf();
        }
        TextAt(new Rect(578,635,320,44),"回合 "+(GameRound?.Turns??0)+"   /   "+currentMove,16);
    }
    #if UNITY_EDITOR
    public System.Action<Vector2> PreviewPointer;
    #endif
    partial void DrawGames(){
        if(!playCam || table==null)return;
        if(gameLabel==null){
            gameFont=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},22);
            gameLabel=new GUIStyle(GUI.skin.label){font=gameFont,wordWrap=true,fontStyle=FontStyle.Bold};
        }
        var old=GUI.matrix;var off=offset;float k=uiScale;
        GUI.matrix=Matrix4x4.TRS(off,Quaternion.identity,new Vector3(k,k,1));uiMouse=Event.current.mousePosition;
        if(dailyPage>=0){DailyView();GUI.matrix=old;return;}
        #if UNITY_EDITOR
        if(miniPreview && Event.current.type==EventType.MouseDown)PreviewPointer?.Invoke(uiMouse);
        #endif
        if(ButtonAt(new Rect(27,30,118,46),"退出游戏",Milk,17)){CloseGames();GUI.matrix=old;return;}
        if(miniPreview && ButtonAt(new Rect(362,30,162,46),showDebug?"收起验收":"调试与验收",Milk,17))showDebug=!showDebug;
        Soft(new Rect(553,30,380,660),Milk,30);
        if(showDebug)ToolsPanel();
        else if(screen==Step.Shelf)LibraryShelf();
        else if(screen==Step.Rules)SetupPanel();
        else if(GameRound!=null)RoundPanel(GameRound);
        if(GameRound!=null && !showDebug)Effects(GameRound);
        else if(!showDebug){
            Soft(new Rect(141,620,287,54),Milk,25);
            TextAt(new Rect(141,620,287,54),screen==Step.Shelf?"今天玩什么？":"准备好了吗？",20);
        }
        if(contacts){
            Vector2 q=Project(table.Aim.position);Dot(q.x,q.y,14,Color.magenta);
            for(int i=0;i<2;i++)if(amount[i]>0){q=Project(palmCenter[i]);Dot(q.x,q.y,10,Color.green);}
        }
        GUI.matrix=old;
    }
}
