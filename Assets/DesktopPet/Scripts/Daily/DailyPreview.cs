using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
Transform bucket,pot,stick,spoon,dialDaily,packet;
readonly Transform[] tickets=new Transform[8];
int forcedRank,skyIndex;
void ClearDailyProps(){bucket=pot=stick=spoon=null;}
void DailyProps(){
 table.Board.gameObject.SetActive(false);table.Bomb.gameObject.SetActive(false);table.Gun.gameObject.SetActive(false);
 table.Root.gameObject.SetActive(dailyPage==2||dailyPage==3);
 if(!bucket){
 bucket=table.Round(table.Root,0,.77f,1.09f,.63f,.6f,.63f,.29f,0xbf6443);
 pot=table.Round(table.Root,0,.64f,1.05f,.9f,.34f,.86f,.38f,0x438484);
 table.Round(pot,0,.17f,0,.83f,.03f,.8f,.36f,0xffb75a);
 dialDaily=table.Round(table.Root,0,1,1.27f,1.02f,.07f,1.02f,.5f,0xffcc78);
 for(int i=0;i<8;i++){
 float angle=i*Mathf.PI/4;
 tickets[i]=table.Round(dialDaily,.335f*Mathf.Cos(angle),.055f,.335f*Mathf.Sin(angle),.175f,.068f,.173f,.07f,new[]{0xef8164,0x469d98,0xfff7cc,0x689bd6}[i%4]);
 }
 table.Round(dialDaily,0,.08f,0,.22f,.09f,.22f,.1f,0xfff4e1);
 packet=table.Round(table.Root,0,.58f,1.22f,.46f,.17f,.25f,.05f,0xffb4b9);
 for(int i=-1;i<=1;i+=2)table.Round(packet,i*.43f,0,0,.31f,.14f,.25f,.04f,0xf4d695);
 spoon=table.Round(pot,.1f,.38f,0,.07f,.62f,.07f,.03f,0x994826);
 for(int i=-1;i<=1;i+=2){table.Round(bucket,0,i*.19f,0,.65f,.07f,.65f,.29f,0xffc649);table.Round(pot,i*.51f,.06f,0,.21f,.09f,.12f,.04f,0x4d4642);}
 for(int i=0;i<9;i++){
 var s=table.Round(bucket,(i%3-1)*.133f,.39f,(i/3-1)*.136f,.079f,.56f+.06f*(i%2),.045f,.018f,0xffd78e);s.localRotation=Quaternion.Euler(0,0,(1-i%3)*12);
 if(i==4)stick=s;
 }
 }
 bucket.gameObject.SetActive(dailyPage==2);pot.gameObject.SetActive(dailyPage==3&&mealMode==0);
 dialDaily.gameObject.SetActive(dailyPage==3&&mealMode==1);
 packet.gameObject.SetActive(dailyPage==3&&mealMode==2);
 float phase=Mathf.Clamp01(gameTime-serve);
 dialDaily.localRotation=Quaternion.Euler(-62,0,0)*Quaternion.Euler(0,1080*(1-phase)*(1-phase),0);
 packet.localPosition=new Vector3(0,.58f+Mathf.Sin(phase*Mathf.PI)*.55f,1.22f);
 packet.localRotation=Quaternion.Euler(0,0,360*phase);
 float u=gameTime-drawAt;
 if(shake>0&&!Input.GetMouseButton(0))shake=0;
 float wave=(shake>0||u<.6f||gameTime-serve<1)?Mathf.Sin(gameTime*21):0;
 bucket.localRotation=Quaternion.Euler(0,0,wave*16);
 stick.localPosition=new Vector3(0,.39f+Mathf.Max(0,Mathf.Sin(Mathf.Clamp01(u/1.2f)*Mathf.PI))*.61f,0);
 spoon.localRotation=Quaternion.Euler(0,0,25+wave*25);
 foreach(var j in joints)j.Save();
 joints[2].Add(3*Mathf.Sin(gameTime*2),0,5*wave);
 joints[5].Add(0,0,9*wave);joints[6].Add(0,0,9*wave);
 if(dailyPage==2||dailyPage==3){joints[0].Add(-48,0,12+wave*12);joints[1].Add(-48,0,-12+wave*12);}
 if(dailyPage==4&&gameTime<previewUntil){
 float w=Mathf.Sin(gameTime*6)*10;
 if(prizePreview=="0-200000")joints[3].Add(w*.45f,0,0);
 else joints[2].Add(prizePreview=="2-3600"?w:0,0,prizePreview=="2-36000"?w:0);
 }
}
public void SampleDays(int n){
 for(int j=n-1;j>=0;j--){
 var date=local.AddDays(-j);diary.Day(date);Today.Clear();
 int k=(int)(1200+930*Math.Sin(j*.8)+j%11*67);
 Today.keys=k;for(int i=0;i<k;i++)Today.hours[8+(i%12+i%7)/2]++;
 Today.time=k*6;Today.music=k*.8;Today.input=k*1.1;Today.minute=70;Today.peak=6;Today.longest=80;
 }RefreshGrowth();
}
void DailyDebug(){
 if(DB(15,459,123,"+100"))SimulateDaily(100);
 if(DB(148,459,120,"+1000"))SimulateDaily(1000);
 for(int i=0;i<3;i++){int n=new[]{7,30,365}[i];if(DB(14+i*87,505,80,n+" 天"))SampleDays(n);}
 if(DB(14,551,120,"下一天")){local=local.AddDays(1);diary.Day(local);historyDate=local.Date;Climate();}
 if(DB(144,551,125,"重置")){diary=new DailyLedger();SeedMeals(diary);local=DateTime.Now;diary.Day(local);RefreshGrowth();DailyOpen(0);result=editingFood=null;archive=0;browsing=false;}
 if(dailyPage==2){if(DB(18,602,244,"指定 · "+ranks[forcedRank])){DrawFortune(forcedRank);forcedRank=(forcedRank+1)%8;}}
 else if(dailyPage==4){if(DB(18,602,244,"测试全部里程碑")){foreach(var p in prizes)if(!diary.earned.Contains(p.id))diary.earned.Add(p.id);}}
 else if(dailyPage==5){if(DB(18,602,244,"模拟时段 / 天气 / 生日")){local=local.AddHours(3);diary.Day(local);diary.birth=local.ToString("MMdd");Today.weather=diary.cache="晴 雨 雪 雾 高温 低温 雷雨 大风 多云".Split()[skyIndex++%9];Climate();Tell(Today.weather);}}
 else if(DB(18,602,244,"生成手账")){SampleDays(7);DailyOpen(1);}
}
void SimulateDaily(int n){for(int i=0;i<n;i++)diary.Key(local.AddSeconds(-i/5),Clock);RefreshGrowth();}

}
