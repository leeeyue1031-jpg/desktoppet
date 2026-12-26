using System;
using UnityEngine;
using M=PetActivityMode;

public partial class DesktopInputActivity {
    public string[] readers={"AcroRd32","Acrobat","SumatraPDF","Kindle","calibre","ebook-viewer","FoxitPDFReader"};
    public string[] videoApps={"vlc","PotPlayerMini64","mpv","MPC-HC","Microsoft.ZuneVideo","Bilibili"};
    float readerAt;
    bool reading,playingVideo;
    PropMotion book,tv;
    Transform page;
    Mesh pages;
    Material coverMat,paperMat;
    [Serializable]sealed class BookMesh {
        public Vector3[] points=Array.Empty<Vector3>();
        public int[] cover=Array.Empty<int>(),paper=Array.Empty<int>();
    }
    void DetectPastime(){
        if(simulate || lab || heldPet)return;
        if(!reads)reading=false;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        else if(sessions.Now>=readerAt){
            readerAt=sessions.Now+1;reading=false;
            GetWindowThreadProcessId(GetForegroundWindow(),out uint id);
            try{
                using var p=System.Diagnostics.Process.GetProcessById((int)id);
                string n=p.ProcessName;
                foreach(string app in readers)if(string.Equals(n,app,StringComparison.OrdinalIgnoreCase)){reading=true;break;}
            }catch(ArgumentException){}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}
        }
#endif
        if(manual || Mode!=M.Idle || settings)return;
        var next=playingVideo && videos?"WatchVideo":reading && reads?"Read":null;
        if(next!=null && (action=="Idle" || action=="Read" || action=="WatchVideo")){
            if(action!=next || Elapsed>=duration-.1f)Perform(next,60);
        }else if(next==null && (action=="Read"||action=="WatchVideo"))Perform("Idle");
    }
    void MakeProps(){
        var mesh=JsonUtility.FromJson<BookMesh>(Resources.Load<TextAsset>("OpenBook").text);
        pages=new Mesh{name="KayKit book",vertices=mesh.points,subMeshCount=2};
        pages.SetTriangles(mesh.cover,0);pages.SetTriangles(mesh.paper,1);pages.RecalculateNormals();
        var shader=Shader.Find("DesktopPet/Paper");
        coverMat=new Material(shader){color=new Color32(85,120,144,255)};
        paperMat=new Material(shader){color=new Color32(255,227,170,255)};
        var obj=new GameObject("故事书",typeof(MeshFilter),typeof(MeshRenderer));
        obj.GetComponent<MeshFilter>().sharedMesh=pages;
        obj.GetComponent<MeshRenderer>().sharedMaterials=new[]{coverMat,paperMat};
        Transform Block(Transform parent,Vector3 pos,Vector3 scale,Material mat){
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(go.GetComponent<Collider>());go.GetComponent<Renderer>().sharedMaterial=mat;
            var t=go.transform;t.SetParent(parent,false);t.localPosition=pos;t.localScale=scale;return t;
        }
        page=new GameObject("翻页").transform;page.SetParent(obj.transform,false);page.localPosition=Vector3.up*.079f;
        Block(page,new Vector3(.18f,0,0),new Vector3(.36f,.009f,.49f),paperMat);
        book=new PropMotion(obj.transform);
        var monitor=new GameObject("迷你电视").transform;
        Block(monitor,Vector3.zero,new Vector3(.94f,.55f,.11f),coverMat);
        Block(monitor,Vector3.back*.055f,new Vector3(.83f,.46f,.02f),paperMat);
        for(int i=-1;i<=1;i+=2){
            Block(monitor,new Vector3(i*.31f,-.31f,0),new Vector3(.12f,.085f,.18f),paperMat);
            Block(monitor,new Vector3(i*.075f,.32f,0),new Vector3(.023f,.18f,.023f),coverMat).localRotation=Quaternion.Euler(0,0,-i*40);
        }
        for(int i=0;i<3;i++)Block(monitor,new Vector3(.22f,.09f-i*.058f,.058f),new Vector3(.28f,.022f,.01f),paperMat);
        tv=new PropMotion(monitor);
    }
    bool Reading=>action=="Read" || action=="TurnPage";
    void PastimePose(){
        bool video=action=="WatchVideo";
        if(book==null){
            if(!video && !Reading)return;
            MakeProps();
        }
        book.Show(Reading,dt);tv.Show(video,dt);
        float front=.74f+.09f*pet.look.Weight(11);
        if(Reading){
            book.root.SetPositionAndRotation(new Vector3(0,.68f+.04f*pet.look.Weight(12),front),Quaternion.Euler(42,0,0));
            float q=action=="TurnPage"?Phase:Mathf.InverseLerp(3.4f,4.4f,Elapsed%4.4f);
            page.localRotation=Quaternion.Euler(0,0,Mathf.SmoothStep(0,174,q));
            joints[2].Add(9*Blend,Mathf.Sin(Elapsed*3)*4,0);
        }
        if(video){
            tv.root.position=new Vector3(0,.42f,front+.2f);
            float w=Mathf.Sin(Elapsed*5)*18;
            joints[8].Add(w,0,0);joints[9].Add(-w,0,0);
            joints[2].Add(5,0,Mathf.Sin(Elapsed*2)*4);
            joints[1].Add(-Mathf.Pow(Mathf.Max(0,Mathf.Sin(Elapsed*1.5f)),4)*108,0,0);
        }
    }
    void DisposeProps(){
        if(book==null)return;
        if(book.root)Destroy(book.root.gameObject);
        if(tv.root)Destroy(tv.root.gameObject);
        Destroy(coverMat);Destroy(paperMat);Destroy(pages);book=tv=null;
    }
}
