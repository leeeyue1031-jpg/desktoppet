using UnityEngine;
using System;
using M=PetActivityMode;

public partial class DesktopInputActivity {
    [Serializable] sealed class Totals {
        public int date;
        public long keys,mouse,touches;
        public double total,today,pad,pen,music,read,video;
        public void Day(DateTime now){
            int stamp=now.Year*10000+now.Month*100+now.Day;
            if(date!=stamp){date=stamp;today=0;}
        }
    }
    Totals totals;
    bool Counting=>LiveDaily && !locked && !diary.off && totals!=null;
    void Count(){
        if(!Counting)return;
        totals.Day(DateTime.Now);
        totals.total+=dt;totals.today+=dt;
        if(Active(M.Gamepad))totals.pad+=dt;
        if(Active(M.Tablet) && tipDown && !simulatedDrawing)totals.pen+=dt;
        if(listening)totals.music+=dt;
        if(action=="Read")totals.read+=dt;
        if(action=="WatchVideo")totals.video+=dt;
        if(sessions.Now>=saveAt){saveAt=sessions.Now+30;SaveCompanion();}
    }
    static string TimeLabel(double n)=>n<60?(int)n+" 秒":(int)(n/3600)+" 时 "+((int)n/60%60)+" 分";
    void DataPage(){
        void Row(int i,string name,string value){
            var r=Cell(i);Card(r,i<2?honey:Color.white);Title(r,name+"  "+value,14);
        }
        Row(0,"累计",TimeLabel(totals.total));Row(1,"今日",TimeLabel(totals.today));
        Row(2,"按键",totals.keys.ToString());Row(3,"鼠标",totals.mouse.ToString());
        Row(4,"游戏",TimeLabel(totals.pad));Row(5,"落笔",TimeLabel(totals.pen));
        Row(6,"音乐",TimeLabel(totals.music));Row(7,"互动",totals.touches.ToString());
        Row(8,"阅读",TimeLabel(totals.read));Row(9,"视频",TimeLabel(totals.video));
    }
}
