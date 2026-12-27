using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
[Serializable] class Places {public Place[] results;}
[Serializable] class Place {public string name,country,admin1;public double latitude,longitude;}
[Serializable] class Forecast {public Sky current;}
[Serializable] class Sky {public float temperature_2m,wind_speed_10m;public int weather_code;}
Place[] places;[NonSerialized] public bool simulateOffline;string query="",statusSky="",scheduleEdit;bool fetching;double retry,ambientAt;int segment,erase=-1;
static readonly string[] slots="晨起伸展 上午陪伴 午餐时间 午后小憩 下午茶 晚餐时间 晚间放松 夜深啦".Split();
static readonly string[] clearLabels="统计 手账 签文 饮食 成长 天气".Split();
public static string Festival(DateTime date){
 string result=date.ToString("MMdd") switch{"0101"=>"元旦","0214"=>"情人节","1001"=>"国庆","1031"=>"万圣节","1225"=>"圣诞","1231"=>"跨年",_=>""};
 var cal=new System.Globalization.ChineseLunisolarCalendar();
 if(date<cal.MinSupportedDateTime||date>cal.MaxSupportedDateTime)return result;
 int m=cal.GetMonth(date),leap=cal.GetLeapMonth(cal.GetYear(date));
 if(leap==m)return result;if(leap>0&&m>leap)m--;
 return result+((m*100+cal.GetDayOfMonth(date)) switch{101=>"春节",115=>"元宵",505=>"端午",707=>"七夕",815=>"中秋",_=>""});
}
public static string SkyName(int code,float temp,float wind)=>code>=95?"雷雨":code>=71&&code<=77||code==85||code==86?"雪":code>=51?"雨":code>=45?"雾":wind>=39?"大风":temp>=33?"高温":temp<=3?"低温":code==0?"晴":"多云";
System.Collections.IEnumerator Fetch(bool search){
 if(fetching||!diary.online)return nullRoutine();
 return RequestSky(search);
 System.Collections.IEnumerator nullRoutine(){yield break;}
}
System.Collections.IEnumerator RequestSky(bool search){
 fetching=true;statusSky="连接中";retry=Clock+900;
 string url=search?"https://geocoding-api.open-meteo.com/v1/search?count=3&language=zh&name="+UnityEngine.Networking.UnityWebRequest.EscapeURL(query):FormattableString.Invariant($"https://api.open-meteo.com/v1/forecast?latitude={diary.lat}&longitude={diary.lon}&current=temperature_2m,weather_code,wind_speed_10m");
 #if UNITY_EDITOR
 if(dailyPreview && simulateOffline)url="https://127.0.0.1:1/";
 #endif
 using var req=UnityEngine.Networking.UnityWebRequest.Get(url);req.timeout=9;
 yield return req.SendWebRequest();fetching=false;if(!diary.online)yield break;
 statusSky="暂不可用 · 保留缓存";
 if(req.result==UnityEngine.Networking.UnityWebRequest.Result.Success)try{
 if(search){places=JsonUtility.FromJson<Places>(req.downloadHandler.text)?.results;statusSky=places==null?"未找到城市":"请选择城市";}
 else{var sky=JsonUtility.FromJson<Forecast>(req.downloadHandler.text).current;
 diary.cache=Today.weather=SkyName(sky.weather_code,sky.temperature_2m,sky.wind_speed_10m)+"  "+sky.temperature_2m.ToString("0.#")+" °C";
 diary.fetched=DateTime.UtcNow.Ticks;statusSky="更新成功";SaveDaily();}
 }catch(Exception){statusSky="响应不可用";}

}
void Climate(){
 string mm=local.ToString("MMdd");
 Today.festival=Festival(local)+(mm==diary.birth?" 你的生日":"")+(mm==diary.birthday?" 宠物生日":"");
 if(diary.rows.Count==100)Today.festival+=" 百日";
 if(DailyLedger.Date(diary.rows[0].date).AddYears(1)==local.Date)Today.festival+=" 一周年";
 int minutes=local.Hour*60+local.Minute;segment=7;int i=0;
 foreach(var s in diary.schedule.Split()){if(int.TryParse(s,out int n)&&minutes>=n)segment=i;i++;}
 if(diary.online&&diary.fetched>0&&new DateTime(diary.fetched,DateTimeKind.Utc).ToLocalTime().Date==local.Date)Today.weather=diary.cache;
 if(diary.online&&diary.city!=""&&Clock>retry&&DateTime.UtcNow.Ticks-diary.fetched>TimeSpan.TicksPerHour)StartCoroutine(Fetch(false));
 if(dailyPreview||PlayingGames||locked||heldPet||settings||listening||!autonomous||creator&&creator.editing||Mode!=PetActivityMode.Idle||action!="Idle"||Clock<ambientAt||sessions.Now-lastInput<10)return;
 ambientAt=Clock+120;
 string w=diary.online?Today.weather:"";
 Perform(w.StartsWith("雷")?"Surprised":w.StartsWith("雨")||w.StartsWith("雾")?"Curious":w.StartsWith("雪")?"LookAround":w.StartsWith("晴")?"Stretch":w.StartsWith("高温")?"GroomFace":w.StartsWith("低温")?"Shy":new[]{"Stretch","Curious","SitIdle","Yawn","ScratchHead","Eat","SitIdle","Yawn"}[segment]);
}
void WeatherView(){
 DL(310,102,605,$"{local:HH:mm}   ·   {slots[segment]}   {Today.festival}",22);
 if(DB(313,154,170,diary.online?"关闭天气":"开启天气",diary.online)){diary.online=!diary.online;SaveDaily();}
 query=Field(500,154,230,query);if(DB(750,154,147,"搜索城市")&&query.Trim().Length>=2&&diary.online)StartCoroutine(Fetch(true));
 DL(313,203,602,diary.online?$"{diary.city}  {diary.cache}  {statusSky}":"天气已关闭 · 不使用 GPS");
 if(places!=null&&diary.online)for(int i=0;i<places.Length;i++){var p=places[i];if(DB(315+i*201,241,194,p.name+" "+p.admin1)){diary.lat=p.latitude;diary.lon=p.longitude;diary.city=p.name;diary.cache="";diary.fetched=0;places=null;StartCoroutine(Fetch(false));break;}}
 DL(310,288,604,"天气 Open-Meteo / 城市 GeoNames · 免费接口限非商业使用",15);
 DL(317,337,275,"生日（月日）  玩家 / 宠物");diary.birth=Field(607,337,129,diary.birth,4);diary.birthday=Field(759,337,130,diary.birthday,4);
 DL(310,384,604,"起床  上午  午餐  午睡  茶歇  晚餐  放松  夜间  ·  起始分钟");
 scheduleEdit=Field(323,425,434,scheduleEdit??diary.schedule,44);
 if(DB(774,425,117,"保存")){var v=scheduleEdit.Split().Select(s=>int.TryParse(s,out int n)?n:-1).ToArray();
 if(v.Length==8&&v.Min()>=0&&v.Max()<1440&&v.Distinct().Count()==8&&v.SequenceEqual(v.OrderBy(n=>n))){diary.schedule=scheduleEdit;SaveDaily();Tell("作息已保存");}else Tell("需 8 个递增分钟值");}
 DL(316,487,594,"本地数据管理  ·  点击类别后再次确认清除",18);
 for(int i=0;i<6;i++)if(DB(317+i*99,537,91,clearLabels[i],erase==i))erase=i;
 if(erase>=0){
 if(DB(385,606,215,"取消"))erase=-1;
 else if(DB(621,606,236,"确认清除 "+clearLabels[erase],true)){
 foreach(var r in diary.rows){
 if(erase==0)r.Clear();if(erase==1){r.note=r.story=r.stamp="";r.favorite=false;}
 if(erase==2)r.lucky=false;if(erase==3)r.food="";
 if(erase==4||erase==0)r.rewards="";if(erase==5){r.weather="";r.story="";}
 if(erase==2&&r!=Today)r.fortune="";
 }
 if(erase==0){Array.Clear(diary.baseline,0,10);diary.previousKeys=0;diary.previousTime=0;diary.streak=diary.record=0;diary.Break();totals=new Totals();SaveCompanion();}
 if(erase==2)Tell("今日签保留，避免重复抽取");
 if(erase==3){diary.chosen="";diary.dishes.Clear();SeedMeals(diary);result=editingFood=null;}
 if(erase==4){RefreshGrowth();Today.rewards="";for(int i=0;i<10;i++)diary.baseline[i]+=levelsDaily[i];diary.baseline[7]=0;diary.streak=diary.record=0;diary.earned.Clear();diary.disabled.Clear();}
 if(erase==5){diary.online=false;diary.city=diary.cache="";diary.lat=diary.lon=0;diary.fetched=0;}
 erase=-1;SaveDaily(true);}
 }
}
}
