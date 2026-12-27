using UnityEngine;
public sealed class PropMotion {
    public readonly Transform root;
    public readonly Quaternion rest;
    readonly Vector3 scale;
    public float Weight {get;private set;}
    public PropMotion(Transform t){root=t;rest=t.rotation;scale=t.localScale;Hide();}
    public void Hide(){Weight=0;if(root)root.gameObject.SetActive(false);}
    public void Show(bool show,float dt,float seconds=.125f){
        Weight=Mathf.MoveTowards(Weight,show?1:0,dt/Mathf.Max(.01f,seconds));
        if(root.gameObject.activeSelf!=(Weight>0))root.gameObject.SetActive(Weight>0);
        if(Weight>0)root.localScale=scale*Mathf.SmoothStep(.01f,1,Weight);
    }
}
