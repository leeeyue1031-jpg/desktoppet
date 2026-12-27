using UnityEngine;
using System.Collections;
using System.IO;
public partial class DesktopInputActivity {
 public static readonly bool TypeTest=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--typing-check")>=0;
 int testHits;
 #if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
 [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="GetForegroundWindow")]static extern System.IntPtr ActiveWindowForTest();
 [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="GetWindowThreadProcessId")]static extern uint ActiveOwnerForTest(System.IntPtr w,out uint pid);
 #endif
 bool OtherWindowActive(){
 #if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
 var w=ActiveWindowForTest();ActiveOwnerForTest(w,out uint pid);
 return pid!=0&&pid!=testProcess;
 #else
 return !Application.isFocused;
 #endif
 }
 int testProcess;

 IEnumerator RunTypeCheck(){
  using(var p=System.Diagnostics.Process.GetCurrentProcess())testProcess=p.Id;
  creator.editing=false;simulate=false;keyboardEnabled=true;musicEnabled=false;mouseEnabled=true;autonomous=false;
  tune.privacy=true;tune.hide=true;collection=new CollectionSave();
  yield return new WaitForSecondsRealtime(1);
  var dir=Path.Combine(Path.GetFullPath(Path.Combine(Application.dataPath,"../../../Logs")),"TypeReview");
  Directory.CreateDirectory(dir);
  Debug.Log("TYPE ready "+desktop.Active);
  int n=0;bool visible=false,back=false;
  float start=Time.unscaledTime;
  while(Time.unscaledTime-start<23){

   if(Active(PetActivityMode.Keyboard)&&testHits>0)visible=true;
   if(visible&&motion[0].Weight==0){back=true;break;}
   if(visible&&n<96)ScreenCapture.CaptureScreenshot(Path.Combine(dir,(n++)+".png"));
   yield return new WaitForSecondsRealtime(.07f);
  }
  Debug.Log($"TYPE focusLostHits={testHits} isolatedPoints={collection.points} online={collection.elapsed:F1} visible={visible} retracted={back} overlay={desktop.Active} frames={n}");
  yield return new WaitForSecondsRealtime(.3f);
  Application.Quit(visible&&back?0:1);
 }
}
