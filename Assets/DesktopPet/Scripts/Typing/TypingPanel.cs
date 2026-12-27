using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
float repeatTyping,nextType;
int seqType;
bool debugContacts,cleanType,sliders;
public void TypeDemo(int vk){
 if(!typingPreview||!simulate)return;
 EnsureDeck();Hit(vk,Array.IndexOf(typingProfile.left,vk)>=0?0:1);
}
void SimTyping(){
 if(simulate&&repeatTyping>0&&sessions.Now>=nextType){
  TypeDemo("ALSKFJDG"[seqType++%8]);nextType=sessions.Now+1/repeatTyping;
 }
}
void TypeFeedback(){
 if(tune==null||!Active(PetActivityMode.Keyboard)||motion[0].Weight<=0)return;
 if(tune.privacy&& !tune.effects)return;
 if((bubbleName==null||!tune.bubble)&&(!tune.effects||fxAt<=sessions.Now))return;
 if(Event.current.type!=EventType.Repaint)return;
 var p=GetComponent<Camera>().WorldToScreenPoint(deck.Root.position);
 if(!tune.privacy&&tune.bubble&&bubbleName!=null){
 var r=BoxAt(p.x+(bubbleSide==0?-1:1)*Screen.height*.27f,Screen.height-p.y-Screen.height*.19f,64,28);
 Card(r,Lemon);GUI.Label(r,bubbleName,new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,normal={textColor=InkMini},fontStyle=FontStyle.Bold});
 }
 if(tune.effects&&fxAt>sessions.Now)for(int s=-1;s<=1;s+=2)Dot(p.x+s*Screen.height*.31f,Screen.height-p.y-36+120*(fxAt-sessions.Now),6,Lemon);
}
void TypeFont(){
 if(gameLabel!=null)return;
 gameFont=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},22);
 gameLabel=new GUIStyle(GUI.skin.label){font=gameFont,wordWrap=true,fontStyle=FontStyle.Bold};
}
bool TB(float x,float y,float w,string s,bool on=false){
 Rect r=new(x,y,w,37);Soft(r,on?Lemon:r.Contains(Event.current.mousePosition)?Lime:Milk,12);TextAt(r,s,16);
 return GUI.Button(r,GUIContent.none,GUIStyle.none);
}
void TypingPanel(){
 if(cleanType)return;
 TypeFont();
 if(debugContacts&&deck!=null&&motion[0].Weight>0){
 view=GetComponent<Camera>();foreach(var c in deck.keys.Values)Marker(c.Contact,Color.cyan,2);
 for(int i=0;i<2;i++){Marker(targets[i],Color.magenta,5);Marker(palmCenter[i],Color.green,3);}
 }
 var mat=GUI.matrix;float k=Mathf.Min(Screen.width/1200f,Screen.height/700f);
 GUI.matrix=Matrix4x4.TRS(new Vector2((Screen.width-1200*k)*.5f,(Screen.height-700*k)*.5f),Quaternion.identity,new Vector3(k,k,1));
 DL(14,30,211,"爪爪打字室",23);
 if(TB(20,90,200,simulate?"模拟 · 切换真实":"真实 · 切换模拟",!simulate)){simulate=!simulate;repeatTyping=0;}
 int[] keys={65,76,32,13,160,0};
 for(int i=0;i<6;i++)if(TB(20+i%2*103,145+i/2*49,97,new[]{"左 · A","右 · L","Space","Enter","Shift","双爪"}[i])){
 if(!simulate){ResetAll();previousMode=simulate=true;}repeatTyping=0;if(i==5){TypeDemo(65);TypeDemo(76);}else TypeDemo(keys[i]);}
 for(int i=0;i<4;i++){int n=new[]{2,5,12,24}[i];if(TB(20+i%2*103,312+i/2*49,97,n+" 次/秒",repeatTyping==n)){simulate=true;repeatTyping=n;}}
 if(TB(20,418,200,"停止模拟"))repeatTyping=0;
 if(TB(20,467,200,"接触点 / 手部目标",debugContacts))debugContacts=!debugContacts;
 if(TB(20,516,200,"切换脸型 / 体型 / 耳朵")){int i=(++facePreset)%3;PetCatalog.Preset(pet.look,true,i*2);PetCatalog.Preset(pet.look,false,i*2);pet.look.modules[0].id=PetCatalog.Modules[0][i];pet.Apply();}
 DL(12,583,225,"左 "+PawPhase(0)+"    右 "+PawPhase(1),17);
 DL(15,633,212,"独立预览 · 不计点数",15);
 if(TB(973,31,208,sliders?"反馈选项":"调整构图和节奏",sliders))sliders=!sliders;
 TypeSettings(973,87,208);
 if(TB(973,591,208,"保存到工程",true)){
 #if UNITY_EDITOR
 UnityEditor.Undo.RecordObject(typingProfile,"Save typing style");typingProfile.settings=tune.Copy();tune=typingProfile.settings;
 UnityEditor.EditorUtility.SetDirty(typingProfile);UnityEditor.AssetDatabase.SaveAssetIfDirty(typingProfile);
 #endif
 }
 if(TB(973,640,208,"恢复推荐构图")){typingProfile.settings=comparisons[2].settings.Copy();tune=typingProfile.settings;}
 GUI.matrix=mat;
}
string PawPhase(int i)=>Active(PetActivityMode.Keyboard)?beats[i].phase:motion[0].Weight>0?"收回":"垂放";
void TypeSettings(float x,float y,float w){
 if(sliders){
 float Slide(string title,float v,float lo,float hi){
 DL(x,y,w,title+"   "+v.ToString("0.##"),15,22);var r=new Rect(x,y+24,w,16);y+=44;return GUI.HorizontalSlider(r,v,lo,hi);}
 tune.yaw=Slide("水平偏角",tune.yaw,0,8);tune.pitch=Slide("俯视角",tune.pitch,0,10);
 tune.face=Slide("脸部偏转",tune.face,0,8);tune.tilt=Slide("字母面",tune.tilt,20,40);
 tune.height=Slide("键盘高度",tune.height,.28f,.52f);tune.offset=Slide("左右位置",tune.offset,-.22f,.22f);
 tune.scale=Slide("键盘比例",tune.scale,.78f,1.14f);tune.rise=Slide("抬手高度",tune.rise,.05f,.32f);
 tune.bounce=Slide("回弹幅度",tune.bounce,.02f,.19f);tune.body=Slide("身体响应",tune.body,0,1.5f);
 tune.idle=Slide("自动收起秒数",tune.idle,1,10);
 }else{
 void FlagButton(string title,ref bool flag,bool sensitive=false){
 bool blocked=sensitive&&tune.privacy;
 if(TB(x,y,w,blocked?title+" · 已屏蔽":title,flag&&!blocked)&&!blocked)flag=!flag;y+=45;
 }
 FlagButton("隐私模式",ref tune.privacy);FlagButton("显示字母",ref tune.letters);FlagButton("按键高亮",ref tune.glow,true);
 FlagButton("按键气泡",ref tune.bubble,true);FlagButton("键帽下沉",ref tune.sink,true);FlagButton("精确追踪",ref tune.precise,true);
 FlagButton("迷你键盘",ref tune.mini);FlagButton("打字星光",ref tune.effects);FlagButton("打字音效",ref tune.sound);
 FlagButton("自动收起",ref tune.hide);
 for(int i=0;i<3;i++)if(TB(x+i*w/3,y,w/3-4,"ABC"[i].ToString())){
 var v=comparisons[i].settings;tune.yaw=v.yaw;tune.pitch=v.pitch;tune.face=v.face;tune.compensate=v.compensate;tune.tilt=v.tilt;}
 }
}
}
