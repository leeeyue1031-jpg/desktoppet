using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
[Serializable]public class CollectionSave {
 [Serializable]public class Stack {
  public string id;public int count;public bool star,locked,fresh;
 }
 public int version=1,boxes,misses;
 public long points;
 public double elapsed;
 public string[] wearing=new string[3];
 public List<Stack> bag=new();
 public bool hud;
 public Stack Find(string id)=>bag.Find(x=>x.id==id);
 public void Tick(double seconds,ChestRules cfg){
  if(seconds<=0||seconds>2||boxes>=cfg.capacity||cfg.seconds<1)return;
  elapsed+=seconds;
  while(elapsed>=cfg.seconds&&boxes<cfg.capacity){elapsed-=cfg.seconds;boxes++;}
  if(boxes>=cfg.capacity)elapsed=0;
 }
 public void Grant(string id){
  var s=Find(id);if(s==null)bag.Add(s=new Stack{id=id});
  s.count++;s.fresh=true;
 }
 public List<string> Open(ChestRules cfg,System.Random rng,int count,int forced=-1){
  List<string> awards=new();
  while(count-->0&&points>=cfg.cost&&boxes>0){
   int rank=forced<0?cfg.Roll(rng,misses>=cfg.pity):forced;
   string id=cfg.Pick(rng,rank).id;
   Grant(id);points-=cfg.cost;boxes--;misses=rank>=3?0:misses+1;awards.Add(id);
  }
  return awards;
 }
 public List<string> Plan(ChestRules cfg,int rank){
  var consume=new List<string>();if(rank>=4||rank<0)return consume;
  foreach(var s in bag){
   if(s.star||s.locked||Array.IndexOf(wearing,s.id)>=0||cfg.Get(s.id)?.rarity!=rank)continue;
   for(int n=1;n<s.count&&consume.Count<cfg.combine;n++)consume.Add(s.id);
  }
  return consume;
 }
 public string Fuse(ChestRules cfg,System.Random rng,int rank){
  var consume=Plan(cfg,rank);if(consume.Count!=cfg.combine||consume.Count==0)return null;
  var item=cfg.Pick(rng,rank+1);
  foreach(string id in consume)Find(id).count--;
  Grant(item.id);return item.id;
 }
 public void Equip(ChestRules.Item item){
  var stack=Find(item.id);if(stack==null||stack.count<1)return;
  wearing[item.slot]=wearing[item.slot]==item.id?"":item.id;stack.fresh=false;
 }
 public static CollectionSave Load(string path){
  foreach(string p in new[]{path,path+".tmp",path+".bak"}){
   if(!File.Exists(p))continue;
   try{
    var data=JsonUtility.FromJson<CollectionSave>(File.ReadAllText(p));
    if(data!=null&&data.version>0&&data.bag!=null&&data.wearing?.Length==3)return data;
   }catch(Exception){}
  }
  if(File.Exists(path))return new CollectionSave{version=-1};
  return new CollectionSave();
 }
 public void Write(string path){
  if(version!=1)throw new IOException();
  File.WriteAllText(path+".tmp",JsonUtility.ToJson(this));
  if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");else File.Move(path+".tmp",path);
 }
}
