using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
[Serializable]public class DailyPrize {
 public int kind,target;public string title,id;
 public DailyPrize(int k,int n,string text){kind=k;target=n;title=text;id=k+"-"+n;}
}
public DailyPrize[] prizes=PrizeList();
static DailyPrize[] PrizeList(){
 var l=new List<DailyPrize>();
 void Add(int k,string names,params int[] ns){var t=names.Split();for(int i=0;i<ns.Length;i++)l.Add(new(k,ns[i],t[i]));}
 Add(0,"第一次敲键盘 打字新手 熟练小爪 糖果键盘 专注脸 程序员眼镜 节奏打字 机械键盘 键盘大师 星光打字 传说纪念",100,1000,5000,10000,50000,100000,200000,500000,1000000,5000000,10000000);
 Add(1,"小小点击家 鼠标达人",100,10000);
 Add(2,"跟拍点头 轻轻摇摆 音乐配饰 DJ舞步",3600,36000,180000,360000);
 Add(3,"简单涂鸦 画家帽 画板皮肤 原创小画",3600,36000,180000,360000);
 Add(4,"专注表情 游戏配饰 手柄皮肤 庆祝动作",3600,36000,180000,360000);
 Add(5,"首胜",1);Add(7,"三连胜 五连胜",3,5);Add(8,"百场",100);Add(9,"抓现行 侦探",1,10);
 Add(6,"一小时陪伴 相伴百小时",3600,360000);
 return l.ToArray();
}
int skill;double growthAt;float previewUntil;string prizePreview;
long[] levelsDaily=new long[10];
void RefreshGrowth(){
 Array.Clear(levelsDaily,0,10);
 foreach(var r in diary.rows){
 levelsDaily[0]+=r.keys;levelsDaily[1]+=r.left+r.right+r.middle;
 levelsDaily[5]+=r.wins;levelsDaily[8]+=r.games;levelsDaily[9]+=r.catches;
 }
 levelsDaily[0]+=diary.previousKeys;levelsDaily[7]=diary.record;
 levelsDaily[2]=(long)diary.rows.Sum(r=>r.music);levelsDaily[3]=(long)diary.rows.Sum(r=>r.pen);levelsDaily[4]=(long)diary.rows.Sum(r=>r.pad);levelsDaily[6]=(long)(diary.previousTime+diary.rows.Sum(r=>r.time));
 for(int i=0;i<10;i++)levelsDaily[i]=Math.Max(0,levelsDaily[i]-diary.baseline[i]);
 bool changed=false;
 foreach(var p in prizes)if(p.kind>=0&&p.kind<10&&levelsDaily[p.kind]>=p.target&&!diary.earned.Contains(p.id)){
 diary.earned.Add(p.id);Today.rewards+=p.title+" ";changed=true;}
 if(changed)SaveDaily();
}
bool EnabledPrize(string id)=>diary!=null&&diary.earned.Contains(id)&&!diary.disabled.Contains(id);
void GrowthView(){
 for(int i=0;i<7;i++)if(DB(303+i*90,103,83,new[]{"键盘","鼠标","音乐","绘画","手柄","游戏","陪伴"}[i],skill==i))skill=i;
 int j=0;
 foreach(var p in prizes){
 if((p.kind>=7?5:p.kind)!=skill)continue;
 int y=155+j++*45;bool got=diary.earned.Contains(p.id);
 bool made=p.id=="2-3600"||p.id=="2-36000"||p.id=="0-200000";
 Dot(330,y+16,24,got?Lemon:C(0xded6cd));DL(348,y,155,p.title);
 var n=levelsDaily[p.kind];
 Card(new Rect(512,y+27,192,6),C(0xece2da));if(n>0)Card(new Rect(512,y+27,192*Mathf.Clamp01((float)n/p.target),6),Lime);
 DL(501,y-6,212,n+" / "+p.target+(p.kind is 2 or 3 or 4 or 6?" 秒":""),14);
 if(!made)DL(716,y,180,(p.kind is 2 or 3 or 4||p.kind==0&&p.target>=10000&&p.target!=1000000)?"待补资源":got?"已获徽章":"未解锁",14);
 else if(got){
 if(DB(725,y,77,"预览")){previewUntil=gameTime+3;prizePreview=p.id;}
 if(DB(815,y,95,"启用",EnabledPrize(p.id))){if(!diary.disabled.Remove(p.id))diary.disabled.Add(p.id);SaveDaily();}
 }else DL(722,y,176,"动作未解锁",14);
 }
 DL(311,647,607,"真实活动累计  ·  灰色未达成  ·  金色已达成",14);
}
}
