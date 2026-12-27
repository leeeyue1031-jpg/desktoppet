using UnityEditor;
using NUnit.Framework;
using System;
using System.Linq;
using System.IO;
public class ChestTests {
 ChestRules c;
 [SetUp] public void Load(){c=AssetDatabase.LoadAssetAtPath<ChestRules>("Assets/DesktopPet/Configs/Typing/ChestRules.asset");}
 [Test]public void Catalog(){
 Assert.AreEqual(30,c.items.Select(i=>i.id).Distinct().Count());
 Assert.AreEqual(1000,c.weights.Sum());
 Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<TypingProfile>("Assets/DesktopPet/Configs/Typing/Typing.asset").settings);
 }
 [Test]public void TimeAndCap(){
 var s=new CollectionSave();
 s.Tick(3600,c);Assert.AreEqual(0,s.boxes);
 for(int i=0;i<15000;i++)s.Tick(1,c);
 Assert.AreEqual(5,s.boxes);Assert.AreEqual(0,s.elapsed);
 Assert.AreEqual(0,s.Open(c,new Random(),1).Count);Assert.AreEqual(5,s.boxes);
 }
 [Test]public void PityAndReload(){
 var s=new CollectionSave{points=51000,boxes=51};var r=new Random(11);
 s.Open(c,r,50,0);string won=s.Open(c,r,1)[0];
 Assert.GreaterOrEqual(c.Get(won).rarity,3);
 string p=Path.Combine(UnityEngine.Application.temporaryCachePath,Guid.NewGuid().ToString());
 try{s.Write(p);s.Write(p);var saved=CollectionSave.Load(p);Assert.AreEqual(0,saved.points);Assert.AreEqual(51,saved.bag.Sum(k=>k.count));Assert.AreEqual(won,saved.Find(won).id);}
 finally{File.Delete(p);File.Delete(p+".bak");}
 }
 [Test]public void Protect(){
 var b=new CollectionSave();string id=c.items[0].id;
 for(int i=0;i<11;i++)b.Grant(id);
 var s=b.Find(id);s.locked=true;Assert.AreEqual(0,b.Plan(c,0).Count);
 s.locked=false;s.star=true;Assert.AreEqual(0,b.Plan(c,0).Count);
 s.star=false;b.Equip(c.items[0]);Assert.AreEqual(0,b.Plan(c,0).Count);
 b.Equip(c.items[0]);Assert.AreEqual(1,c.Get(b.Fuse(c,new Random(),0)).rarity);Assert.AreEqual(1,s.count);
 Assert.IsNull(b.Fuse(c,new Random(),4));
 }
}
