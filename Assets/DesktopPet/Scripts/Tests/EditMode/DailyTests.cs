using NUnit.Framework;
using System;
using System.IO;
using D=DesktopInputActivity;
public class DailyTests {
 [Test]public void EdgesAndMidnight(){
 var l=new DailyLedger();var t=new DateTime(2026,1,1,23,59,59);
 for(int i=0;i<50;i++)l.Key(t,1);
 for(int i=0;i<10;i++)l.Mouse(7,5,0,1);
 Assert.AreEqual(1,l.now.left);Assert.AreEqual(50,l.now.peak);
 l.Tick(.5,1.5,true,false,true);l.Tick(3600,3600,false,false,false);Assert.AreEqual(.5,l.now.time);
 l.Key(t.AddSeconds(1),3601);Assert.AreEqual(1,l.now.minute);Assert.AreEqual(2,l.rows.Count);
 l.off=true;l.Key(t,0);Assert.AreEqual(1,l.now.keys);
 }
 [Test]public void FoodAndLimits(){
 var l=new DailyLedger();D.SeedMeals(l);Assert.AreEqual(204,l.dishes.Count);
 Assert.IsTrue(D.Fits(l.dishes[0],"早餐 清淡","鱼",0,99));Assert.IsFalse(D.Fits(l.dishes[0],"早餐","粥",0,99));
 Assert.IsFalse(D.Fits(l.dishes[0],"","","".Length,1));
 }
 [Test]public void WeightsAndCalendar(){
 int[] w={3,12,20,25,20,12,7,1},sum=new int[8];
 for(int i=0;i<100;i++)sum[D.RankAt(w,i)]++;
 CollectionAssert.AreEqual(w,sum);
 Assert.AreEqual("春节",D.Festival(new DateTime(2026,2,17)));
 Assert.AreEqual("雷雨",D.SkyName(95,15,0));
 }
 [Test]public void AtomicFallback(){
 var p=Path.Combine(UnityEngine.Application.temporaryCachePath,Guid.NewGuid().ToString());
 try{var l=new DailyLedger();l.Day(DateTime.Now);l.now.fortune="once";l.Save(p);l.Save(p);
 File.WriteAllText(p,"broken");Assert.AreEqual("once",DailyLedger.Load(p).rows[0].fortune);}
 finally{File.Delete(p);File.Delete(p+".bak");}
 }
 [Test]public void JournalUsesEvents(){
 var r=new DailyRow{date=20261228};Assert.IsFalse(D.Story(r).Contains("音乐"));r.music=20;StringAssert.Contains("音乐",D.Story(r));}
}
