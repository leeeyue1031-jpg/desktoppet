using System;
using UnityEngine;
[CreateAssetMenu(menuName="DesktopPet/Chest rules")]
public class ChestRules:ScriptableObject {
 [Serializable]public class Item {
  public string id,title;[Range(0,4)] public int rarity;[Range(0,2)]public int slot;
  public int rgb;[Min(1)]public int weight;
 }
 public string chestName;
 [Min(1)]public int seconds,cost,capacity,combine;
 [Min(0)]public int pity,keyPoints,clickPoints;
 public int[] weights;
 public Item[] items;
 public Item Get(string id){if(string.IsNullOrEmpty(id))return null;foreach(var item in items)if(item.id==id)return item;return null;}
 public Item Pick(System.Random random,int rank){
  int sum=0;foreach(var item in items)if(item.rarity==rank)sum+=Math.Max(0,item.weight);
  if(sum<=0)throw new InvalidOperationException("Empty rarity");
  int roll=random.Next(sum);
  foreach(var item in items)if(item.rarity==rank&&(roll-=Math.Max(0,item.weight))<0)return item;
  throw new InvalidOperationException();
 }
 public int Roll(System.Random rng,bool guarantee){
  int start=guarantee?3:0,total=0;
  for(int i=start;i<5;i++)total+=Math.Max(0,weights[i]);
  int roll=rng.Next(total);
  for(int i=start;i<5;i++)if((roll-=Math.Max(0,weights[i]))<0)return i;
  throw new InvalidOperationException("Invalid weights");
 }
}
