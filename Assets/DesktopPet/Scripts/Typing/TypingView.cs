using UnityEngine;
public partial class DesktopInputActivity {
 public TypingProfile typingProfile;
 public TypingProfile[] comparisons;
 public bool typingPreview;
 TypingProfile.Values tune;
 const string ProfilePref="DesktopPet.Typing.Settings.v1";
 void LoadTyping(){
  if(!typingProfile)return;
  tune=typingPreview?typingProfile.settings:typingProfile.settings.Copy();
  if(!lab&&!TypeTest&&PlayerPrefs.HasKey(ProfilePref)){
   try{JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(ProfilePref),tune);}
   catch(System.ArgumentException){tune=typingProfile.settings.Copy();}
  }
 }
 MaterialPropertyBlock pawShade;
 float lastShade;
 void ShadeHands(){
  float shade=tune==null||PlayingGames||suspended?0:motion[0].Weight;
  if(shade==0&&lastShade==0)return;
  lastShade=shade;pawShade??=new MaterialPropertyBlock();
  foreach(var hand in paws)if(hand){
   hand.GetPropertyBlock(pawShade);pawShade.SetFloat("_TypingShade",shade);hand.SetPropertyBlock(pawShade);
  }
 }
 void TypeView(){
  if(tune==null)return;
  var cam=GetComponent<Camera>();
  float blend=typingPreview?1:motion[0].Weight;
  if(blend<=0)return;
  var center=pet.transform.position+Vector3.up*tune.center;
  var off=Quaternion.Euler(-tune.pitch,tune.yaw,0)*Vector3.forward;
  cam.orthographic=true;
  cam.orthographicSize=Mathf.Lerp(cam.orthographicSize,tune.size,blend);
  cam.transform.SetPositionAndRotation(Vector3.Lerp(cam.transform.position,center+off*6,blend),Quaternion.Slerp(cam.transform.rotation,Quaternion.LookRotation(-off),blend));
  joints[2].Add(-blend*tune.pitch*tune.compensate,blend*(tune.yaw-tune.face),0);
 }
}
