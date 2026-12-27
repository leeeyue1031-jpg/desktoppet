using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
int period,graph;string fromDate,toDate;
DateTime historyDate;
static string SpanDaily(double t)=>t<60?(int)t+"秒":t<3600?(int)(t/60)+"分":(t/3600).ToString("0.0")+"时";
void StatsView(){
 var today=local.Date;var start=today;var end=today;
 string[] labels="今日 昨日 本周 本月 本年 全部 自选".Split();
 for(int i=0;i<7;i++)if(DB(307+i*89,102,81,labels[i],period==i))period=i;
 DateTime week=today.AddDays(-((int)today.DayOfWeek+6)%7),month=new(today.Year,today.Month,1);
 switch(period){
 case 1:start=end=today.AddDays(-1);break;
 case 2:start=week;break;
 case 3:start=month;break;
 case 4:start=new DateTime(today.Year,1,1);break;
 case 5:start=DailyLedger.Date(diary.rows.Min(r=>r.date));break;
 case 6:
 fromDate=Field(377,150,154,fromDate,8);toDate=Field(594,150,154,toDate,8);DL(533,150,60,"至");
 if(!DateTime.TryParseExact(fromDate,"yyyyMMdd",null,0,out start)||!DateTime.TryParseExact(toDate,"yyyyMMdd",null,0,out end)||start>end||start.Year<1900||end.Year>2100){DL(318,222,580,"请输入有效日期，例如 20261228");return;}break;
 }
 if(period!=6)DL(315,150,600,$"{start:yyyy.MM.dd}    —    {end:yyyy.MM.dd}      ·      按键次数，不代表字数");
 var rows=diary.rows.Where(r=>r.date>=DailyLedger.Id(start)&&r.date<=DailyLedger.Id(end)).OrderBy(r=>r.date).ToArray();
 long count=rows.Sum(r=>(long)r.keys);double time=rows.Sum(r=>r.input);
 var hrs=new long[24];foreach(var r in rows)for(int i=0;i<24;i++)hrs[i]+=r.hours[i];
 string[] data={count.ToString("N0")+" 次",SpanDaily(time),SpanDaily(rows.Sum(r=>r.time)),SpanDaily(rows.Sum(r=>r.music))};
 for(int i=0;i<4;i++){Card(new Rect(307+i*156,191,146,73),new[]{Lemon,Lime,BlueMini,Peach}[i]);DL(307+i*156,193,146,new[]{"敲击","有效输入","陪伴","音乐"}[i]);DL(307+i*156,223,146,data[i],19);}
 for(int i=0;i<5;i++)if(DB(307+125*i,278,116,new[]{"分时","近7天","近30天","年热力","设备详情"}[i],graph==i))graph=i;
 string hint="悬停查看次数  ·  点击日期进入手账";
 if(graph==0){
 for(int i=0;i<24;i++){float h=5+116f*hrs[i]/Math.Max(1,hrs.Max());var r=new Rect(319+25*i,459-h,17,h);Card(r,hrs[i]>0?Peach:C(0xe8dfcd),6);if(i%3==0)DL(r.x-10,460,38,i+"时",13);if(r.Contains(uiMouse))hint=i+"点  "+hrs[i]+"次";}
 }else if(graph<4){
 int n=graph==1?7:30;bool heat=graph==3;var first=heat?new DateTime(end.Year,1,1):end.AddDays(1-n);
 if(heat)n=end.DayOfYear;
 Vector2 prev=default;int peak=Math.Max(1,diary.rows.Max(r=>r.keys));
 var lookup=diary.rows.ToDictionary(r=>r.date);
 for(int i=0;i<n;i++){
 var date=first.AddDays(i);lookup.TryGetValue(DailyLedger.Id(date),out var row);int k=row?.keys??0;int j=i+((int)first.DayOfWeek+6)%7;
 float x=heat?326+j/7*11:328+i*568f/(n-1),y=heat?345+j%7*18:455-112f*k/peak;
 if(!heat&&i>0)Stroke(prev,new Vector2(x,y),3,Lime);prev=new Vector2(x,y);
 var rect=BoxAt(x,y,heat?9:13,heat?15:13);Card(rect,k==0?C(0xeadfc8):Color.Lerp(Lime,C(0x20856d),Mathf.Sqrt((float)k/peak)),4);
 if(rect.Contains(uiMouse))hint=date.ToString("yyyy-MM-dd")+"    "+k+"次";
 if(row!=null&&Tap(rect)){DailyOpen(1);historyDate=date;}
 }
 }else{
 DL(310,330,612,$"左 / 右 / 中键    {rows.Sum(r=>r.left)} / {rows.Sum(r=>r.right)} / {rows.Sum(r=>r.middle)}     滚轮 {rows.Sum(r=>r.wheel):0} 输入单位");
 DL(310,364,612,$"鼠标 {SpanDaily(rows.Sum(r=>r.mouse))}   约 {rows.Sum(r=>r.travel):N0} 像素    手柄 {SpanDaily(rows.Sum(r=>r.pad))}    真笔 {SpanDaily(rows.Sum(r=>r.pen))}");
 DL(310,400,612,$"累计按键 {diary.previousKeys+diary.rows.Sum(r=>(long)r.keys):N0}     陪伴 {SpanDaily(diary.previousTime+diary.rows.Sum(r=>r.time))}   有记录 {diary.rows.Count(r=>r.time>0)} 天");
 int streak=0;while(diary.Find(DailyLedger.Id(today.AddDays(-streak)))?.keys>0)streak++;
 DL(310,438,612,$"首日 {diary.rows.Min(r=>r.date)}   连续活跃 {streak} 天    最高 {diary.rows.Max(r=>r.keys)} 次/日    当前连续 {SpanDaily(diary.run)}");
 long Sum(DateTime a,DateTime b)=>diary.rows.Where(r=>r.date>=DailyLedger.Id(a)&&r.date<DailyLedger.Id(b)).Sum(r=>(long)r.keys);
 hint=$"昨日 {Sum(today.AddDays(-1),today)}   上周 {Sum(week.AddDays(-7),week)}   上月 {Sum(month.AddMonths(-1),month)} 次";
 }
 DL(308,489,616,hint,15);
 var msg=$"{labels[period]}一起敲了 {count:N0} 次键盘，"+(count==0?"小爪子在休息。":$"最忙的是 {Array.IndexOf(hrs,hrs.Max())} 点！");
 DL(310,527,610,msg,19);
 DL(310,565,610,$"峰值 {rows.Select(r=>r.peak).DefaultIfEmpty().Max()}/秒   {rows.Select(r=>r.minute).DefaultIfEmpty().Max()}/分    平均 {(time>0?60*count/time:0):0}/分    最长 {SpanDaily(rows.Select(r=>r.longest).DefaultIfEmpty().Max())}");
 if(DB(310,622,140,"导出 CSV")){
 var csv="日期,按键,输入秒,陪伴秒,音乐秒,手柄秒,真笔秒,左键,右键,中键\n"+string.Join("\n",rows.Select(r=>$"{r.date},{r.keys},{(int)r.input},{(int)r.time},{(int)r.music},{(int)r.pad},{(int)r.pen},{r.left},{r.right},{r.middle}"));
 System.IO.File.WriteAllText(ExportPath("report.csv"),csv,System.Text.Encoding.UTF8);Tell("已导出至文档 / DesktopPet");}
 if(DB(464,622,140,"报告图片"))PrintDaily($"{start:yyyy.MM.dd} — {end:yyyy.MM.dd}  "+msg+"  输入 "+data[1]+" · 陪伴 "+data[2]+" · 音乐 "+data[3]);
 if(DB(618,622,142,diary.off?"开启统计":"暂停统计",!diary.off)){diary.off=!diary.off;diary.Break();SaveDaily();}
 if(DB(775,622,144,"数据管理"))DailyOpen(5);
}

}
