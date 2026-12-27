using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
[NonSerialized] public CollectionSave collection;
string BagPath=>System.IO.Path.Combine(Application.persistentDataPath,"paws-v1.json");
double bagAt;
void BeginBag(){
 if(!chestRules||GameCheck||CheckCreator||Smoke||TypeTest)return;
 if(chestPreview)collection=new CollectionSave();
 else if(LiveDaily)collection=CollectionSave.Load(BagPath);
}
void SaveBag(){
 if(collection==null||!LiveDaily||collection.version!=1)return;
 try{collection.Write(BagPath);}catch(Exception){Debug.LogWarning("Collection save failed");}
}
void BagClock(){
 if(collection==null||collection.version!=1||(!LiveDaily&&!TypeTest)||locked)return;
 collection.Tick(Time.unscaledDeltaTime,chestRules);
 if(Clock>=bagAt){bagAt=Clock+12;SaveBag();}
}
void EarnPaw(int points){
 if((Counting||TypeTest&&!simulate)&&collection?.version==1)collection.points+=points;
}
bool Transaction(Action<CollectionSave> act){
 try{
 var copy=JsonUtility.FromJson<CollectionSave>(JsonUtility.ToJson(collection));
 act(copy);if(!chestPreview){if(!LiveDaily)return false;copy.Write(BagPath);}
 collection=copy;return true;
 }catch(Exception){Tell("保存失败 · 未扣除");return false;}
}
static readonly string[] shelfNames={"宝箱","我的背包","我的装扮","物品合成","收藏图鉴","打字设置"};
static readonly string[] tiers={"普通","优秀","稀有","史诗","传说"},types={"键盘","发饰","称号"};
static readonly int[] rarityColors={0xe6daca,0xace6c9,0x9ed7f9,0xd5b0fa,0xffca52};
int section,filterSlot=-1,bagPage,fuseRank,forceTier;
bool confirmCraft,sortBest=true;
float giftAt=-12;
string selection="";
List<string> awards=new();
void BagPage(int i){
 if(collection==null)return;
 if(!PlayingGames)DailyOpen(6);
 dailyPage=6;section=i;bagPage=0;selection="";confirmCraft=false;sliders=false;
}
void RollBag(int number,int rank=-1){
 if(collection.boxes<1||collection.points<chestRules.cost){Tell("请先攒够点数和宝箱");return;}
 List<string> found=null;
 if(!Transaction(b=>found=b.Open(chestRules,dice,number,chestPreview?rank:-1)))return;
 awards=found;selection=awards.Last();giftAt=gameTime;Sound(1);pet.Expression(null,"grin",1.4f,true);
}
void WearItem(string id){
 var item=chestRules.Get(id);if(item!=null&&Transaction(b=>b.Equip(item)))Sound(0);
}
string TimeToChest()=>collection.boxes>=chestRules.capacity?"已满":TimeSpan.FromSeconds(Math.Max(0,chestRules.seconds-collection.elapsed)).ToString(@"mm\:ss");
void DrawBag(){
 Soft(new Rect(340,83,602,615),Milk,28);
 for(int i=0;i<6;i++)if(DB(14+138*i,16,130,shelfNames[i],i==section,46))BagPage(i);
 if(DB(849,16,96,"退出",false,46)){CloseGames();return;}
 var badge=Cosmetic(2);
 if(badge!=null){Card(new Rect(62,123,203,38),Color.Lerp(C(badge.rgb),Color.white,.5f));DL(62,124,203,badge.title);}
 if(collection.version!=1){DL(360,280,558,"存档不可写 · 已保护原文件");return;}
 if(section==5){
 DL(360,104,550,"打字设置   /   隐私模式优先于精确反馈",19);
 TypeSettings(386,159,242);
 if(DB(659,163,242,sliders?"显示选项":"位置与动作"))sliders=!sliders;
 if(DB(659,228,242,"保存到本机",true)){
 PlayerPrefs.SetString(ProfilePref,JsonUtility.ToJson(tune));PlayerPrefs.Save();Tell("设置已保存");}
 if(DB(659,292,242,"使用工程默认值")){
 PlayerPrefs.DeleteKey(ProfilePref);PlayerPrefs.Save();tune=typingProfile.settings.Copy();}
 DL(664,366,234,"展开 "+(int)(1000*tune.appear)+" 毫秒");
 tune.appear=GUI.HorizontalSlider(new Rect(666,408,224,18),tune.appear,.04f,.2f);
 DL(664,435,234,"前后位置 "+tune.front.ToString("0.00"));
 tune.front=GUI.HorizontalSlider(new Rect(666,477,224,18),tune.front,.55f,1);
 DL(661,518,240,"关闭隐私并主动开启精确反馈后，旁观者可能看见具体按键。",16,110);
 }else{
 DL(355,99,576,$"敲击点数   {collection.points:N0}      礼箱   {collection.boxes} / {chestRules.capacity}      下一个   {TimeToChest()}",18);
 Card(new Rect(376,145,518,9),C(0xeadfc7));Card(new Rect(376,145,518*(collection.boxes>=chestRules.capacity?1:(float)collection.elapsed/chestRules.seconds),9),Peach);
 if(section==0)ChestView();else if(section==3)CraftView();else InventoryView();
 if(chestPreview)BagDebug();
 }
 if(Time.unscaledTime<toastUntil){Card(new Rect(18,627,305,42),Lemon);DL(18,631,305,toast);}
}
void ChestView(){
 DL(355,181,561,chestRules.chestName,28);
 DL(358,228,558,$"每箱 {chestRules.cost} 点   ·   连续未出史诗 {collection.misses} / {chestRules.pity}");
 if(DB(378,283,163,"开一箱",true,52))RollBag(1);
 if(DB(554,283,168,"全部开启",false,52))RollBag(collection.boxes);
 if(DB(735,283,164,"跳过动画",false,52))giftAt=-10;
 if(gameTime-giftAt>.82f){
 for(int i=0;i<awards.Count&&i<5;i++){
 var item=chestRules.Get(awards[i]);
 if(DB(385,357+i*48,323,tiers[item.rarity]+"  ·  "+item.title,selection==item.id))selection=item.id;
 if(DB(728,357+i*48,164,collection.wearing[item.slot]==item.id?"卸下":"装备"))WearItem(item.id);
 }}
 if(DB(376,628,245,"桌面进度条",collection.hud))Transaction(b=>b.hud=!b.hud);
 if(DB(640,628,252,"打开背包"))BagPage(1);
}
void CraftView(){
 for(int i=0;i<4;i++)if(DB(365+i*137,187,128,tiers[i],fuseRank==i)){fuseRank=i;confirmCraft=false;}
 var plan=collection.Plan(chestRules,fuseRank);
 DL(364,247,601,$"保留首件、已装备、收藏及锁定物品  ·  {plan.Count}/{chestRules.combine}");
 var list=string.Join("   ",plan.GroupBy(s=>s).Select(g=>chestRules.Get(g.Key).title+" × "+g.Count()));
 Card(new Rect(374,297,528,158),C(0xffedc7));DL(390,302,492,list==""?"暂时没有可用重复物品":list,18,145);
 if(plan.Count==chestRules.combine&&DB(453,487,364,confirmCraft?"确认消耗上述物品":"合成一件"+tiers[fuseRank+1],true,51)){
 if(!confirmCraft)confirmCraft=true;
 else{string id=null;if(Transaction(b=>id=b.Fuse(chestRules,dice,fuseRank))){selection=id;Sound(1);}confirmCraft=false;}
 }
 if(selection!="")DL(357,572,560,"获得了  "+chestRules.Get(selection).title,20);
}
void InventoryView(){
 for(int i=-1;i<3;i++)if(DB(357+(i+1)*108,181,100,i<0?"全部":types[i],filterSlot==i)){filterSlot=i;bagPage=0;}
 if(DB(792,181,128,sortBest?"品质高优先":"品质低优先"))sortBest=!sortBest;
 var list=chestRules.items.Where(i=>(filterSlot<0||i.slot==filterSlot)&&(section==4||(section==2?collection.wearing[i.slot]==i.id:collection.Find(i.id)!=null))).OrderBy(i=>sortBest?-i.rarity:i.rarity).ToArray();
 if(list.Length==0)DL(364,330,555,"还没有物品，去看看宝箱吧。");
 bagPage=Math.Min(bagPage,Math.Max(0,(list.Length-1)/9));
 int j=0;foreach(var i in list.Skip(bagPage*9).Take(9)){
 var s=collection.Find(i.id);int x=362+j%3*187,y=240+j/3*91;j++;
 var rect=new Rect(x,y,177,80);Soft(rect,s==null?C(0xe5e1dd):selection==i.id?Lemon:C(rarityColors[i.rarity]),17);
 Dot(x+23,y+23,21,s==null?Color.gray:C(i.rgb));
 DL(x+34,y+6,139,s==null?"未收集":i.title);
 DL(x,y+39,177,tiers[i.rarity]+" · "+types[i.slot]+(s==null?"":$" ×{s.count}"+(s.fresh?" 新":"")),14);
 if(Tap(rect)&&s!=null){selection=i.id;Transaction(b=>b.Find(i.id).fresh=false);}
 }
 if(DB(371,521,120,"上一页")&&bagPage>0)bagPage--;
 DL(494,520,293,(bagPage+1)+" / "+Math.Max(1,(list.Length+8)/9));
 if(DB(790,521,116,"下一页")&&list.Length>(bagPage+1)*9)bagPage++;
 var chosen=chestRules.Get(selection);if(chosen==null)return;
 var stack=collection.Find(selection);
 if(DB(367,602,174,collection.wearing[chosen.slot]==selection?"卸下":"装备 · "+chosen.title,true))WearItem(selection);
 if(DB(553,602,172,"收藏",stack.star))Transaction(b=>b.Find(selection).star=!stack.star);
 if(DB(740,602,166,"锁定",stack.locked))Transaction(b=>b.Find(selection).locked=!stack.locked);
}
void BagDebug(){
 DL(21,78,286,"模拟背包 · 不写正式档",16);
 if(DB(15,503,145,"+1000 点"))collection.points+=1000;
 if(DB(172,503,150,"+30 分钟"))for(int i=0;i<1800;i++)collection.Tick(1,chestRules);
 if(DB(15,552,145,"补满礼箱")){collection.boxes=chestRules.capacity;collection.points+=chestRules.cost*chestRules.capacity;}
 if(DB(172,552,150,"指定 "+tiers[forceTier])){collection.boxes=1;collection.points+=chestRules.cost;RollBag(1,forceTier);forceTier=(forceTier+1)%5;}
 if(DB(15,601,145,"全部 × 11"))foreach(var item in chestRules.items)for(int n=0;n<11;n++)collection.Grant(item.id);
 if(DB(172,601,150,"触发保底")){collection.misses=chestRules.pity;collection.boxes=1;collection.points+=chestRules.cost;RollBag(1);}
 if(DB(15,652,145,"恢复测试")){var path=System.IO.Path.Combine(Application.temporaryCachePath,"PreviewBag.json");collection.Write(path);collection=CollectionSave.Load(path);Tell("已读回预览档");}
 if(DB(172,652,150,"重置")){collection=new CollectionSave();awards.Clear();BagPage(0);}
}
}
