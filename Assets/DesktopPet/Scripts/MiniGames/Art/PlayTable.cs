using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

namespace PetGames {
    // All coordinates are local to the same small table. Front of the pet faces +Z.
    public sealed class PlayTable {
        public readonly Transform Root, Board, Gun, Bomb, Dial, Aim;
        public readonly Transform[] Sockets=new Transform[9];
        readonly Transform[,] pieces=new Transform[9,2];
        readonly Transform[] drops=new Transform[6];
        readonly List<Mesh> custom=new();
        readonly Dictionary<int,Material> colors=new();
        readonly MiniSettings config;
        readonly Transform lamp,stream,button;
        const int Ivory=0xfff3d9,Coral=0xff8069,Teal=0x288e94,Sky=0x72ddd7,Sun=0xffbf4b,
            Ink=0x483444,Wood=0xd79062,Edge=0xa36551,Plum=0x605478;
        public PlayTable(string propName){Root=Group(null,propName,Vector3.zero);}
        public Material ColorMaterial(int rgb)=>Paint(rgb);
        public PlayTable(MiniSettings config){
            this.config=config;
            Root=Group(null,"小小游乐桌",Vector3.zero);
            Round(Root,0,-.045f,.8f,3.35f,.04f,2.52f,.95f,0x93c6b8);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                Round(Root,1.08f*i,.18f,1.18f+.65f*j,.22f,.43f,.22f,.09f,Edge);
                Round(Root,1.08f*i,.055f,1.18f+.65f*j,.23f,.10f,.23f,.09f,Sun);
            }
            Round(Root,0,.32f,1.18f,2.68f,.18f,1.82f,.34f,Wood);
            Round(Root,0,.41f,1.18f,2.74f,.11f,1.88f,.34f,0xffd69a);
            Round(Root,0,.467f,1.18f,2.61f,.014f,1.76f,.30f,0xffe6b6);
            Board=Group(Root,"鱼干与猫爪",new Vector3(0,.61f,1.22f));
            Board.localRotation=Quaternion.Euler(9,0,0);
            Round(Board,0,0,0,1.84f,.13f,1.68f,.18f,0xc58263);
            for(int i=0;i<9;i++){
                var socket=Sockets[i]=Group(Board,"格 "+i,new Vector3((1-i%3)*.59f,.08f,(i/3-1)*.54f));
                Round(socket,0,0,0,.562f,.07f,.512f,.08f,i%2==0?Ivory:0xffe9bd);
                for(int s=0;s<2;s++){
                    var prefab=s==0?config.fish:config.paw;
                    var piece=pieces[i,s]=Group(socket,s==0?"小鱼干":"猫爪",new Vector3(0,.06f,0));
                    if(prefab)Object.Instantiate(prefab,piece,false);
                    else Token(piece,s);
                }
            }
            for(int side=-1;side<=1;side+=2)
                for(int k=0;k<3;k++)Orb(Root,new Vector3(side*1.1f,.49f,1.06f+k*.15f),new Vector3(.075f,.038f,.075f),k==1?Coral:Wood);
            Gun=Group(Root,"鲸鱼泡泡枪",new Vector3(0,.81f,1.18f));
            var handle=Round(Gun,.32f,-.08f,.23f,.34f,.34f,.64f,.11f,Teal);
            handle.localRotation=Quaternion.Euler(0,14,0);
            for(int k=0;k<3;k++)Round(Gun,.36f+k*.02f,.10f,.33f+k*.085f,.24f,.025f,.032f,.012f,Sky);
            Round(Gun,0,.02f,0,1.07f,.53f,.53f,.22f,Sky);
            Round(Gun,-.57f,.02f,0,.39f,.35f,.35f,.1f,Teal);
            Round(Gun,-.76f,.02f,0,.2f,.455f,.43f,.09f,Sun);
            Round(Gun,-.875f,.02f,0,.08f,.26f,.26f,.04f,Coral);
            Orb(Gun,new Vector3(.4f,.12f,-.03f),new Vector3(.62f,.60f,.62f),0x51b9dc);
            Round(Gun,.42f,.395f,0,.28f,.13f,.26f,.1f,Sun);
            Orb(Gun,new Vector3(-.2f,.092f,.26f),new Vector3(.098f,.125f,.052f),Ink);
            Orb(Gun,new Vector3(-.06f,.025f,.272f),new Vector3(.14f,.07f,.045f),Coral);
            button=Round(Gun,-.12f,.325f,0,.29f,.14f,.28f,.10f,Coral);
            stream=Group(Gun,"水仓",new Vector3(0,-.26f,.63f));
            for(int i=0;i<6;i++)drops[i]=Orb(stream,new Vector3((i-2.5f)*.19f,0,0),new Vector3(.14f,.14f,.14f),0x459ad3);
            Bomb=Group(Root,"嘀嗒泡芙",new Vector3(0,.87f,.95f));
            Orb(Bomb,Vector3.zero,new Vector3(1.02f,.92f,.86f),Plum);
            for(int side=-1;side<=1;side+=2){
                Orb(Bomb,new Vector3(side*.31f,-.33f,0),new Vector3(.32f,.14f,.34f),Coral);
                Orb(Bomb,new Vector3(side*.44f,.035f,.19f),new Vector3(.15f,.23f,.23f),Sun);
            }
            Round(Bomb,0,.42f,0,.27f,.15f,.23f,.055f,Sun);
            for(int j=0;j<6;j++)Orb(Bomb,new Vector3(.016f*j*j,.49f+j*.059f-.006f*j*j,0),Vector3.one*.094f,Ink);
            lamp=Orb(Bomb,new Vector3(.46f,.65f,0),Vector3.one*.19f,Coral);
            Dial=Group(Bomb,"计数屏",new Vector3(0,.07f,.425f));
            Dial.localRotation=Quaternion.Euler(-28,0,0);
            Round(Dial,0,0,0,.75f,.36f,.076f,.035f,Sun);
            Round(Dial,0,0,.045f,.66f,.29f,.04f,.016f,Ink);
            var pad=Group(Bomb,"数字键盘",new Vector3(0,-.365f,.76f));
            Round(pad,0,0,0,1.13f,.09f,.58f,.1f,Plum);
            for(int i=0;i<10;i++)Round(pad,(i%5-2)*.209f,.062f,(i/5-.5f)*.25f,.18f,.077f,.20f,.044f,i==9?Coral:Ivory);
            Aim=Group(Root,"爪子目标",Vector3.zero);
        }
        void Token(Transform p,int side){
            if(side==0){
                p.localRotation=Quaternion.Euler(0,-17,0);
                Orb(p,new Vector3(.04f,0,0),new Vector3(.349f,.102f,.25f),0x428cba);
                Orb(p,new Vector3(.04f,.023f,0),new Vector3(.347f,.105f,.242f),0x61cfe2);
                for(int j=-1;j<=1;j+=2)Orb(p,new Vector3(-.143f,.015f,.046f*j),new Vector3(.164f,.094f,.109f),0x428cba).localRotation=Quaternion.Euler(0,j*32,0);
                Orb(p,new Vector3(.109f,.075f,0),Vector3.one*.052f,Ink);
                Round(p,-.012f,.070f,0,.02f,.018f,.117f,.009f,Ivory);
            }else{
                Orb(p,new Vector3(0,.01f,.064f),new Vector3(.305f,.116f,.214f),0xf26c64);
                for(int k=-1;k<=1;k++)Orb(p,new Vector3(.128f*k,.022f,k==0?-.131f:-.081f),new Vector3(.112f,.106f,.135f),Coral);
            }
        }
        static Transform Group(Transform p,string name,Vector3 pos){
            var t=new GameObject(name).transform;
            t.SetParent(p,false);t.localPosition=pos;return t;
        }
        Material Paint(int rgb){
            if(colors.TryGetValue(rgb,out var mat))return mat;
            mat=new Material(Shader.Find("DesktopPet/Paper")){color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255)};
            colors.Add(rgb,mat);return mat;
        }
        Transform Orb(Transform p,Vector3 pos,Vector3 size,int color){
            var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.Destroy(o.GetComponent<Collider>());
            o.GetComponent<Renderer>().sharedMaterial=Paint(color);
            o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;return o.transform;
        }
        // Three rounded sections form a bevel without modifying the pet mesh.
        public Transform Round(Transform p,float x,float y,float z,float w,float h,float d,float r,int c){
            var t=Group(p,"圆角构件",new Vector3(x,y,z));
            const int n=24;
            var v=new Vector3[3*n+2];var idx=new List<int>();
            float bevel=Mathf.Min(h*.23f,r*.32f);
            v[3*n]=Vector3.down*h*.5f;v[3*n+1]=Vector3.up*h*.5f;
            for(int i=0;i<n;i++){
                float angle=(i/6+i%6/5f)*Mathf.PI*.5f;
                int next=(i+1)%n;
                for(int k=0;k<3;k++){
                    float radius=r-(k==2?bevel:0);
                    v[i+k*n]=new Vector3((i<6 || i>=18?1:-1)*(w*.5f-r)+radius*Mathf.Cos(angle),k==0?-h*.5f:h*.5f-(k==1?bevel:0),(i<12?1:-1)*(d*.5f-r)+radius*Mathf.Sin(angle));
                    if(k>0){
                        int a=i+(k-1)*n,b=next+(k-1)*n;
                        idx.AddRange(new[]{a,a+n,b,b,a+n,b+n});
                    }
                }
                idx.AddRange(new[]{3*n,i,next,3*n+1,2*n+next,2*n+i});
            }
            var mesh=new Mesh{vertices=v,triangles=idx.ToArray()};mesh.RecalculateNormals();
            custom.Add(mesh);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(c);return t;
        }
        public void Show(Game kind,Match match,float time,float press){
            Board.gameObject.SetActive(kind==Game.Nine);
            Gun.gameObject.SetActive(kind==Game.Water);
            Bomb.gameObject.SetActive(kind==Game.Bomb);
            if(kind==Game.Nine){
                for(int i=0;i<9;i++)for(int s=0;s<2;s++){
                    var obj=pieces[i,s];int mark=match==null?(i==0||i==4?1:i==3||i==5?2:0):match.Board.Cells[i];
                    obj.gameObject.SetActive(mark==s+1);
                    if(mark==s+1){
                        float bounce=match!=null && match.Last==i && match.Age<.4f?Mathf.Sin(match.Age*11)*.19f:0;
                        obj.localScale=Vector3.one*(1+bounce+(match?.Board.Line!=null && System.Array.IndexOf(match.Board.Line,i)>=0?.092f*Mathf.Sin(time*8):0));
                    }
                }
            }
            if(kind==Game.Water){
                for(int i=0;i<6;i++)drops[i].gameObject.SetActive(i<(match?.Drum.Remaining??6));
                button.localScale=new Vector3(1,1-press*.6f,1);
            }
            if(kind==Game.Bomb)lamp.localScale=Vector3.one*(.19f+.05f*Mathf.Sin(time*(4+24f/Mathf.Max(1,match==null?50:match.Bomb.High-match.Bomb.Low+1))));
        }
        public void Dispose(){
            if(Root)Object.Destroy(Root.gameObject);
            foreach(var mesh in custom)Object.Destroy(mesh);
            foreach(var mat in colors.Values)Object.Destroy(mat);
        }
    }
}
