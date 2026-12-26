using System;
using UnityEngine;

public partial class DesktopInputActivity {
    [Serializable] sealed class SampleTrack {
        public string name;
        public float seconds;
        public float[] keys;
        public float Sample(int k,float phase) {
            float pos=Mathf.Clamp01(phase)*(keys.Length/6-1);
            int frame=(int)pos;
            int a=6*frame+k;
            return Mathf.Lerp(keys[a],keys[Math.Min(keys.Length-6+k,a+6)],pos-frame);
        }
    }
    [Serializable] sealed class Library { public SampleTrack[] clips; }
    Library library;
    SampleTrack FindTrack(string id) {
        library??=JsonUtility.FromJson<Library>(Resources.Load<TextAsset>("CompanionMotion").text);
        foreach(var clip in library.clips)if(clip.name==id)return clip;
        return null;
    }
    void SampleMotion(SampleTrack clip,float phase,float weight) {
        if(clip==null || weight<=0)return;
        float Pitch(int k)=>clip.Sample(k,phase)*Mathf.Rad2Deg*weight;
        for(int i=0;i<2;i++){
            joints[i].Add(Pitch(i),0,0);
            joints[8+i].Add(Pitch(i+2),0,0);
        }
        joints[3].Add(Pitch(5),0,0);
        if(joints[10].t)joints[10].t.position+=Vector3.up*clip.Sample(4,phase)*weight;
    }
}
