using System.Collections.Generic;
using UnityEngine;
using PetGames;

// The actor looks along +Z. Screen left is positive world X.
public sealed class KeyDeck {
 public static Quaternion FacingPet(float tilt)=>Quaternion.Euler(tilt,0,0)*Quaternion.AngleAxis(180,Vector3.up);
 public class Cap {
  public int vk;
  public Transform key;
  public TextMesh legend;
  public MeshRenderer mesh;
  public Material rest,original;
  public float travel,pulse;
  public string label;
  public Vector3 Contact=>key.TransformPoint(0,.031f,0);
 }
 public readonly Dictionary<int,Cap> keys=new();
 readonly List<Cap> all=new();
 readonly PlayTable shape=new PlayTable("Marshmallow");
 public Transform Root=>shape.Root;
 readonly Font font;readonly Material ink;
 readonly Material lit;
 public readonly bool mini;
 public KeyDeck(bool compact, Material custom,Shader shader){
  mini=compact;
  font=Font.CreateDynamicFontFromOSFont(new[]{"Arial","Microsoft YaHei"},48);
  ink=new Material(font.material);if(shader)ink.shader=shader;
  lit=shape.ColorMaterial(0xff947d);
  float w=mini?1.67f:2.05f;
  shape.Round(Root,0,-.039f,0,w,.116f,.832f,.102f,0xcc806a);
  shape.Round(Root,0,0,0,w,.093f,.825f,.10f,0xffce9a);
  shape.Round(Root,0,.045f,0,w-.065f,.021f,.76f,.08f,0xb87d68);
  void Row(int row,string labels,params int[] ids){
   var items=labels.Split(' ');float total=0;
   float Units(string s)=>s=="Space"?3.3f:s.Length>1?1.37f:1;
   foreach(var label in items)total+=Units(label);
   float pitch=(w-.119f)/total,x=(w-.119f)*.5f;
   for(int i=0;i<items.Length;i++){
    var name=items[i];float width=pitch*Units(name);
    int id=ids.Length==0?name[0]:ids[i];
    var t=shape.Round(Root,x-width/2,.089f,(row-2)*.144f,width-.012f,.062f,.131f,.024f,id==32?0xffaba5:name.Length>1?0xffe6b9:0xfff8ec);
    x-=width;t.name="VK_"+id;
    var label=new GameObject("Legend").AddComponent<TextMesh>();
    label.transform.SetParent(t,false);label.transform.localPosition=Vector3.up*.032f;
    label.transform.localRotation=Quaternion.Euler(90,180,0);
    label.font=font;label.fontSize=48;label.text=name;label.anchor=TextAnchor.MiddleCenter;
    label.color=new Color32(52,28,34,255);label.fontStyle=FontStyle.Bold;
    label.characterSize=name.Length==1?.0225f:name.Length<=3?.014f:.011f;
    label.GetComponent<MeshRenderer>().sharedMaterial=ink;
    var mesh=t.GetComponent<MeshRenderer>();if(custom)mesh.sharedMaterial=custom;
    var c=new Cap{vk=id,key=t,mesh=mesh,legend=label,label=name,original=mesh.sharedMaterial,rest=mesh.sharedMaterial};
    keys.Add(id,c);all.Add(c);
   }
  }
  if(compact){
   Row(0,"1 2 3 4 5 6 7 8 9 0");Row(1,"Q W E R T Y U I O P");Row(2,"A S D F G H J K L");
   Row(3,"Z X C V B N M");Row(4,"Ctrl Alt Space Enter",162,164,32,13);
  }else{
   Row(0,"Esc 1 2 3 4 5 6 7 8 9 0 - + Back",27,49,50,51,52,53,54,55,56,57,48,189,187,8);
   Row(1,"Tab Q W E R T Y U I O P [ ] \\",9,81,87,69,82,84,89,85,73,79,80,219,221,220);
   Row(2,"Caps A S D F G H J K L ; ' Enter",20,65,83,68,70,71,72,74,75,76,186,222,13);
   Row(3,"Shift Z X C V B N M , . / Shift Up",160,90,88,67,86,66,78,77,188,190,191,161,38);
   Row(4,"Ctrl Win Alt Space Alt Ctrl < v >",162,91,164,32,165,163,37,40,39);
  }
  for(int i=0;i<10;i++)keys[96+i]=keys[48+i];
  for(int i=0;i<12;i++)keys[112+i]=keys[48+(i+1)%10];
  Root.gameObject.SetActive(false);
 }
 public Cap Find(int vk,int side)=>keys.TryGetValue(vk,out var c)?c:keys[side==0?162:13];
 public void Animate(float dt,TypingProfile.Values t,bool[] down){
  ink.mainTexture=font.material.mainTexture;
  foreach(var c in all){
   bool held=down[c.vk];c.pulse=Mathf.Max(0,c.pulse-dt);
   bool press=!t.privacy&&(held||c.pulse>0);
   c.travel=t.privacy?0:Mathf.MoveTowards(c.travel,press?1:0,dt*22);
   var p=c.key.localPosition;p.y=.089f-c.travel*t.depth;c.key.localPosition=p;
   c.mesh.sharedMaterial=press&&t.glow?lit:c.rest;
   c.legend.gameObject.SetActive(t.letters);
  }
 }
 int paintId;
 public void Paint(int rgb){
  if(rgb==paintId)return;paintId=rgb;
  foreach(var cap in all){
   cap.mesh.sharedMaterial=cap.rest=rgb==0?cap.original:shape.ColorMaterial(cap.label.Length>1?rgb:((rgb&0xfefefe)>>1)+0x7f7f7f);
  }
 }
 public void Dispose(){shape.Dispose();Object.Destroy(font);Object.Destroy(ink);}
}
