using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;
public class DesktopInputActivity : MonoBehaviour
{
    PetPreview pet; PetCreatorUI ui; GameObject keyboard, phones; Mesh baked; float keyboardUntil, leftUntil, rightUntil;
    static int leftEvents, rightEvents;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install() { var u=FindFirstObjectByType<PetCreatorUI>(); if(u && !u.GetComponent<DesktopInputActivity>()) u.gameObject.AddComponent<DesktopInputActivity>(); }
    #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    delegate IntPtr HookProc(int code, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int id, HookProc cb, IntPtr mod, uint thread);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr w, IntPtr l);
    [DllImport("kernel32.dll", CharSet=CharSet.Auto)] static extern IntPtr GetModuleHandle(string name);
    IntPtr hook; HookProc callback;
    IntPtr OnKey(int code, IntPtr w, IntPtr l) { if(code>=0 && (w.ToInt64()==0x100 || w.ToInt64()==0x104)) { int k=Marshal.ReadInt32(l); if(k>=8 && k<=254) { if("QWERTASDFGZXCVB12345".IndexOf((char)k)>=0 || k==160 || k==162) Interlocked.Increment(ref leftEvents); else Interlocked.Increment(ref rightEvents); } } return CallNextHookEx(hook,code,w,l); }
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
    bool[] heldKeys = new bool[255];
    void PollKeys() { for (int k=8; k<255; k++) { bool down=(GetAsyncKeyState(k)&0x8000)!=0; if (down && !heldKeys[k]) { if ("QWERTASDFGZXCVB12345".IndexOf((char)k)>=0 || k==160 || k==162) leftEvents++; else rightEvents++; } heldKeys[k]=down; } }
    #else
    void PollKeys() { }
        #endif
    void Awake() { pet=GetComponent<PetPreview>(); ui=GetComponent<PetCreatorUI>(); var roots=gameObject.scene.GetRootGameObjects(); keyboard=Array.Find(roots,x=>x.name=="Keyboard"); phones=Array.Find(roots,x=>x.name=="Headphones"); if(phones) phones.SetActive(false); baked=new Mesh(); Application.runInBackground=true; }
    void OnEnable() {
        #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        // callback=OnKey; hook=SetWindowsHookEx(13,callback,GetModuleHandle(null),0);
        #endif
    }
    void OnDisable() {
        #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if(hook!=IntPtr.Zero) { UnhookWindowsHookEx(hook); hook=IntPtr.Zero; } callback=null;
        #endif
        if(baked) Destroy(baked);
    }
void Update() { if(!ui) return; PollKeys(); int l=Interlocked.Exchange(ref leftEvents,0), r=Interlocked.Exchange(ref rightEvents,0); float t=Time.unscaledTime; if(!ui.editing && (l>0 || r>0)) { keyboardUntil=t+3; if(l>0) leftUntil=t+.12f; if(r>0) rightUntil=t+.12f; } if(keyboard) keyboard.SetActive(!ui.editing && t<keyboardUntil);  }
Transform Bone(string n) { return pet.meshes[0].bones.FirstOrDefault(x=>x && x.name==n); }
void LateUpdate() {
    if(!pet || pet.meshes==null || pet.meshes.Length==0 || !pet.meshes[0] || !baked) return;
    var head=Bone("Head");
    if(phones && phones.activeSelf && head) {
        phones.transform.position=head.position+Vector3.up*.10f+Vector3.forward*.12f;
        phones.transform.localScale=new Vector3((pet.look.modules[0].id=="dog"?1.19f:1f)*(1+.14f*pet.look.Weight(0)),1+.13f*pet.look.Weight(1),1);

    }
    if(!keyboard || !keyboard.activeSelf) return;
    keyboard.transform.position=new Vector3(0,.39f,.67f);
    foreach(var side in new[]{"L","R"}) FitHand(side);

}
Transform[] contacts;
void FitHand(string side) {
    var arm=Bone("Arm."+side); var hand=pet.meshes.FirstOrDefault(x=>x && x.name=="Mitten."+side); if(!arm || !hand) return;
    if(contacts==null) contacts=keyboard.GetComponentsInChildren<Transform>(true).Where(x=>x.name.StartsWith("PawContact_")).ToArray();
    Transform target=null; float distance=float.MaxValue; foreach(var x in contacts) { float d=(x.position-arm.position).sqrMagnitude; if(d<distance) { distance=d; target=x; } }
    if(!target) return; hand.BakeMesh(baked,true); var palm=hand.transform.position+hand.transform.rotation*baked.bounds.center;
float until=side=="L" ? leftUntil : rightUntil; Vector3 to=target.position+Vector3.down*(Mathf.Sin(Mathf.Clamp01((until-Time.unscaledTime)/.12f)*Mathf.PI)*.05f);
    arm.rotation=Quaternion.FromToRotation(palm-arm.position,to-arm.position)*arm.rotation;

}
}