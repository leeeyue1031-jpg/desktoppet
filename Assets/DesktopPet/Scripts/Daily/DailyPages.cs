using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
static readonly string[] tabsDaily="我的统计 宠物手账 每日抽签 今天吃什么 成长图鉴 环境设置".Split();
DailyRow Today=>diary.now;
string toast="";
float toastUntil;
void Tell(string s){toast=s;toastUntil=Time.unscaledTime+3;}
public void DailyOpen(int n){
 if(diary==null)return;
 if(!PlayingGames)OpenGames();
 if(!PlayingGames)return;
 dailyPage=n;gameTime=0;drawAt=serve=-10;shake=0;GUIFocusReset=true;
 historyDate=local.Date;fromDate=local.Date.AddDays(-6).ToString("yyyyMMdd");toDate=local.ToString("yyyyMMdd");
}
bool GUIFocusReset;
void DL(float x,float y,float w,string s,int size=16,float h=34)=>TextAt(new Rect(x,y,w,h),s,size);
bool DB(float x,float y,float w,string s,bool active=false,float h=36)=>ButtonAt(new Rect(x,y,w,h),s,active?Lemon:Color.white,16);
string Field(float x,float y,float w,string value,int cap=32){
 var r=new Rect(x,y,w,34);Card(r,Color.white,12);
 var style=new GUIStyle(gameLabel){alignment=TextAnchor.MiddleCenter,fontSize=16,wordWrap=false};
 style.normal.textColor=style.focused.textColor=InkMini;
 return GUI.TextField(r,value??"",cap,style);
}
void DailyView(){
 if(dailyPage==6){DrawBag();return;}
 if(GUIFocusReset){GUI.FocusControl(null);GUIFocusReset=false;}
 Soft(new Rect(288,84,652,614),Milk,30);
 for(int i=0;i<6;i++)if(DB(18+i*138,18,130,tabsDaily[i],i==dailyPage,45))DailyOpen(i);
 if(DB(850,18,89,"退出",false,45)){CloseGames();return;}
 DL(14,86,263,dailyPreview?"预览 · 隔离数据":local.ToString("yyyy / MM / dd"),18);
 if(dailyPreview)DailyDebug();
 else DL(12,550,265,"爪印日常  /  "+tabsDaily[dailyPage],20);
 if(dailyPage==0)StatsView();if(dailyPage==1)JournalView();if(dailyPage==2)FortuneView();if(dailyPage==3)MealView();if(dailyPage==4)GrowthView();if(dailyPage==5)WeatherView();
 if(Time.unscaledTime<toastUntil){Card(new Rect(16,655,258,44),Lemon);DL(16,660,258,toast,14);}
}
void DailyPose(){
 FrameGame();var c=playCam;c.backgroundColor=C(0xc3e7dd);
 c.orthographicSize*=1.32f;
 c.transform.position+=c.transform.right*1.42f;
 if(dailyPage==6)DisplayBag();else DailyProps();
}

}
