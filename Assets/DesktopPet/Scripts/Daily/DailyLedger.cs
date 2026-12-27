using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable] public class DailyRow {
 public int date,keys,left,right,middle,peak,minute,touches,games,wins,catches,losses;
 public int[] hours=new int[24];
 public double time,input,longest,mouse,pad,pen,music,travel,wheel;
 public string fortune="",food="",weather="",note="",story="",stamp="",rewards="",festival="";
 public bool favorite,lucky;
 public void Clear(){
  hours=new int[24];keys=left=right=middle=peak=minute=touches=games=wins=catches=losses=0;
  time=input=longest=mouse=pad=pen=music=travel=wheel=0;story="";
 }
}
[Serializable] public class Dish {
 public string name,tags; public int price;public bool star,ban,custom;
}
[Serializable] public class DailyLedger {
 public int version=1,streak,record;
 public long[] baseline=new long[10];
 public bool off,online,seeded;
 public string chosen="";
 public long previousKeys;
 public double previousTime;
 public string city="",cache="",birth="",birthday="",schedule="360 540 690 810 870 1050 1170 1380";
 public double lat,lon;
 public long fetched;
 public List<DailyRow> rows=new();
 public List<Dish> dishes=new();
 public List<string> earned=new(),disabled=new();
 [NonSerialized] public DailyRow now;
 [NonSerialized] public double run;
 long second=-1,minute=-1; int secN,minN,buttons;
 double last=-100,cursor=-100;
 public static int Id(DateTime t)=>t.Year*10000+t.Month*100+t.Day;
 public static DateTime Date(int id)=>new(id/10000,id/100%100,id%100);
 public DailyRow Find(int id){foreach(var r in rows)if(r.date==id)return r;return null;}
 public void Day(DateTime t){
  int id=Id(t);if(now?.date==id)return;
  now=Find(id);if(now==null){now=new DailyRow{date=id};rows.Add(now);}
  Break();
 }
 public void Break(){second=minute=-1;run=0;last=cursor=-100;buttons=0;}
 public void Key(DateTime t,double clock){
  if(off)return;Day(t);
  long s=t.Ticks/TimeSpan.TicksPerSecond;
  if(second!=s){second=s;secN=0;}
  if(minute!=s/60){minute=s/60;minN=0;}
  now.peak=Math.Max(now.peak,++secN);now.minute=Math.Max(now.minute,++minN);
  now.hours[t.Hour]++;now.keys++;last=clock;
 }
 public int Mouse(int mask,double delta,double scroll,double clock){
  if(off)return 0;
  int edge=mask&~buttons;buttons=mask;
  if(edge!=0||delta>0||scroll!=0)cursor=clock;
  now.left+=edge&1;now.right+=(edge>>1)&1;now.middle+=(edge>>2)&1;
  now.travel+=delta;now.wheel+=Math.Abs(scroll);return edge;
 }
 public void Tick(double dt,double clock,bool music,bool pen,bool pad){
  if(off||dt<=0||dt>2){Break();return;}
  now.time+=dt;
  if(clock-last<5){now.input+=dt;run+=dt;now.longest=Math.Max(now.longest,run);}else run=0;
  if(clock-cursor<1)now.mouse+=dt;
  if(music)now.music+=dt;if(pen)now.pen+=dt;if(pad)now.pad+=dt;
 }
 public static DailyLedger Load(string path){
  foreach(string file in new[]{path,path+".tmp",path+".bak"}){
   if(!File.Exists(file))continue;
   try{var l=JsonUtility.FromJson<DailyLedger>(File.ReadAllText(file));
    if(l!=null && l.version>=1 && l.rows!=null)return l;
   }catch(Exception){}
  }
  return new DailyLedger();
 }
 public void Save(string path,bool purge=false){
  if(version!=1)return;
  File.WriteAllText(path+".tmp",JsonUtility.ToJson(this));
  if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");else File.Move(path+".tmp",path);
  if(purge)File.Delete(path+".bak");
 }
}
