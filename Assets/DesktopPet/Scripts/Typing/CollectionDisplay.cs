using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
Transform gift,lid,treasure;
Transform[] spark=new Transform[12];
PetGames.PlayTable pinShape;
int pinIndex;
string lastPin="";
ChestRules.Item Cosmetic(int slot){
 if(collection==null)return null;
 var focus=dailyPage==6&&section!=3?chestRules.Get(selection):null;
 return focus?.slot==slot?focus:chestRules.Get(collection.wearing[slot]);
}
void ApplyCollection(){
 if(collection==null)return;
 var pin=Cosmetic(1);
 if(pin?.id!=lastPin){
   lastPin=pin?.id;pinShape?.Dispose();pinShape=null;
   if(pin!=null){
    pinShape=new PetGames.PlayTable("花钿");
    pinIndex=pin.rarity+4;
    for(int i=0;i<pinIndex;i++){
      var rot=Quaternion.Euler(0,0,360f*i/pinIndex);
      var p=rot*new Vector3(0,.091f,0);
      var t=pinShape.Round(pinShape.Root,p.x,p.y,0,.092f,.155f,.074f,.04f,pin.rgb);t.localRotation=rot;
    }
    pinShape.Round(pinShape.Root,0,0,.042f,.125f,.122f,.085f,.057f,0xffdf88);
   }
 }
 if(pinShape!=null&&head){
    pinShape.Root.gameObject.SetActive(!suspended);
    pinShape.Root.SetPositionAndRotation(head.position+new Vector3(-.42f*(1+pet.look.Weight(0)*.14f),.77f,.44f),Quaternion.Euler(0,0,8*Mathf.Sin(Time.unscaledTime*2)));
 }
 if(deck!=null)deck.Paint(Cosmetic(0)?.rgb??0);
}
void CollectionHud(){
 if(collection==null||settings||Event.current.type!=EventType.Repaint)return;
 var title=Cosmetic(2);if(title==null&&!collection.hud)return;
 TypeFont();
 if(title!=null){var r=BoxAt(Screen.width*.5f,19,125,29);Card(r,Color.Lerp(C(title.rgb),Color.white,.52f));TextAt(r,title.title,14);}
 if(collection.hud){
 var rect=BoxAt(Screen.width*.5f,Screen.height-20,Mathf.Min(277,Screen.width-8),30);
 Card(rect,Milk);TextAt(rect,$"{collection.points} 点  ·  {collection.boxes} 箱   {TimeToChest()}"+(collection.points>=chestRules.cost&&collection.boxes>0?" 可开":""),13);
 Card(new Rect(rect.x+12,rect.yMax-4,(rect.width-24)*(float)(collection.elapsed/chestRules.seconds),4),Peach);
 }
}
void DisplayBag(){
 if(!gift){
 table.Root.gameObject.SetActive(false);
 gift=new GameObject("礼物").transform;gift.SetParent(table.Root,false);
 gift.localPosition=new Vector3(0,.53f,1.04f);gift.localScale=Vector3.one*.8f;
 table.Round(gift,0,0,0,1,.56f,.71f,.09f,0xf88b75);
 table.Round(gift,0,0,0,.156f,.57f,.725f,.02f,0xffec99);
 lid=new GameObject("盖子").transform;lid.SetParent(gift,false);lid.localPosition=new Vector3(0,.31f,-.36f);
 table.Round(lid,0,0,.36f,1.06f,.17f,.79f,.064f,0xc94c4b);
 table.Round(lid,0,.01f,.36f,.17f,.18f,.8f,.02f,0xffed99);
 foreach(int sign in new[]{-1,1})table.Round(lid,.135f*sign,.17f,.36f,.28f,.147f,.19f,.064f,0xffce65).localRotation=Quaternion.Euler(0,0,sign*26);
 treasure=table.Round(gift,0,0,0,.34f,.34f,.22f,.074f,0xffffff);
 for(int i=0;i<spark.Length;i++)spark[i]=table.Round(gift,0,0,0,.073f,.073f,.04f,.01f,0xffffff);
 foreach(Transform child in table.Root)child.gameObject.SetActive(child==gift);
 }
 bool show=section==0;
 table.Root.gameObject.SetActive(show);
 float age=gameTime-giftAt;
 var prize=chestRules.Get(selection);
 var item=Cosmetic(0);
 if(section==1||section==2||section==4){
 EnsureDeck();
 deck.Root.gameObject.SetActive(item!=null);if(item!=null)deck.Animate(.1f,tune,pushed);
 deck.Root.SetPositionAndRotation(new Vector3(tune.offset,tune.height,1),Quaternion.Euler(tune.tilt,0,0));deck.Root.localScale=Vector3.one*.81f*tune.scale;
 }else if(deck!=null)deck.Root.gameObject.SetActive(false);
  
 if(!show)return;
 float pop=prize==null?0:Mathf.SmoothStep(0,1,(age-.42f)*3);
 gift.localRotation=Quaternion.Euler(0,0,age<.42f?Mathf.Sin(age*36)*9:0);
 lid.localRotation=Quaternion.Euler(-112*pop,0,0);
 treasure.localPosition=Vector3.up*pop*(.78f+.05f*Mathf.Sin(age*5));
 treasure.localRotation=Quaternion.Euler(0,age*150,45);
 treasure.gameObject.SetActive(pop>0);
 if(prize!=null)treasure.GetComponent<Renderer>().sharedMaterial=table.ColorMaterial(prize.rgb);
 for(int i=0;i<spark.Length;i++){
 bool lit=age>.44f&&age<1.7f&&prize!=null;spark[i].gameObject.SetActive(lit);
 if(!lit)continue;
 spark[i].GetComponent<Renderer>().sharedMaterial=table.ColorMaterial(rarityColors[prize.rarity]);
 float u=(age-.44f)/1.26f;
 spark[i].localPosition=new Vector3(Mathf.Cos(i*.525f)*u*1.35f,.47f+u*Mathf.Sin(i*.525f)+u*(1-u)*2,.34f);
 spark[i].localRotation=Quaternion.Euler(0,0,u*450);
 }
 foreach(var j in joints)j.Save();
 joints[2].Add(age<.54f?12:0,0,age<2?Mathf.Sin(age*9)*7:0);
 joints[0].Add(-45,0,32*pop);joints[1].Add(-45,0,-32*pop);
}

}
