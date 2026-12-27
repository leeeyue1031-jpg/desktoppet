using System;
using UnityEngine;
public partial class DesktopInputActivity {
 public bool dailyPreview;
 [NonSerialized] public DailyLedger diary;
 DateTime local;
 double climateAt;
 double saveDailyAt,lockAt;
 bool locked;
 int dailyPage=-1;
 bool LiveDaily=>!lab&&!simulate&&creator&&!Smoke&&!CheckCreator&&!GameCheck&&diary!=null&&diary.version==1;
 string DailyPath=>System.IO.Path.Combine(Application.persistentDataPath,"daily-v1.json");
 void SaveDaily(bool purge=false){
  if(!LiveDaily)return;
  try{diary.Save(DailyPath,purge);}catch(Exception){Debug.LogWarning("Daily save unavailable");}
 }
 void StartDaily(){
  if(!dailyPreview && (lab||simulate||!creator||Smoke||CheckCreator||GameCheck))return;
  local=DateTime.Now;
  diary=dailyPreview?new DailyLedger():DailyLedger.Load(DailyPath);
  if(diary.rows.Count==0 && totals!=null){diary.previousKeys=totals.keys;diary.previousTime=totals.total;}
  diary.Day(local);
  foreach(var r in diary.rows)if(r!=Today && string.IsNullOrEmpty(r.story))r.story=Story(r);
  if(!diary.seeded&&diary.dishes.Count==0)SeedMeals(diary);
  RoundFinished+=(kind,winner)=>{
   if(!Counting)return;
   var r=diary.now;r.games++;if(winner==1){r.wins++;diary.record=Math.Max(diary.record,++diary.streak);}
   else{diary.streak=0;if(winner==2)r.losses++;}
   SaveDaily();
  };
 }
 #if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr OpenInputDesktop(uint flags,bool inherit,uint access);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool CloseDesktop(IntPtr handle);
 #endif
 double Clock=>Time.realtimeSinceStartupAsDouble;
 void DailyFrame(){
  if(!LiveDaily)return;
  #if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
  if(Clock>=lockAt){lockAt=Clock+1;var h=OpenInputDesktop(0,false,1);locked=h==IntPtr.Zero;if(!locked)CloseDesktop(h);}
  #endif
  local=DateTime.Now;if(Today.date!=DailyLedger.Id(local)){Today.story=Story(Today);diary.Day(local);SaveDaily();}
  if(!locked&&!diary.off)diary.Tick(Time.unscaledDeltaTime,Clock,listening&&musicEnabled,tabletEnabled&&tipDown&&!simulatedDrawing,padEnabled&&connected&&(buttons!=0||stickL!=Vector2.zero||stickR!=Vector2.zero||triggerL>0||triggerR>0));
  else diary.Break();
  if(Counting&&Clock>=growthAt){growthAt=Clock+3;RefreshGrowth();}
  if(Clock>=climateAt){climateAt=Clock+2;Climate();}
  if(Clock>=saveDailyAt){saveDailyAt=Clock+20;SaveDaily();}
 }
}
