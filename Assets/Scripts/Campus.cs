using UnityEngine;
using static UnityEngine.Mathf;
using static SameWay.Model;
using Object=UnityEngine.Object;

namespace SameWay {
    internal sealed class Campus {
        public enum View { None,Map,House,Play }
        const float Land=.51f;
        readonly Camera cam;
        readonly Material mat;
        GameObject root,moving,marker;
        Transform[] people,ducks,smoke;
        Vector3[] floaters;
        public View Mode {get;private set;}
        public static readonly int[] Walls={0xfbe2a7,0xffb293,0xc3e5ce,0xd7c5dd};
        public static readonly int[] Tiles={0xd56045,0xdf933d,0x398e88,0x7277a5};
        public static readonly Vector3[][] Route={
            new[]{P(0,Land,-3.3f),P(0,Land,-2.26f),P(-2,Land,-2.26f),P(-2,Land,-1),P(-2,.81f,0),P(-2,Land,1),P(-2,Land,1.9f),P(.13f,Land,1.9f),P(.13f,Land,2.64f)},
            new[]{P(0,Land,-3.3f),P(0,Land,-2.26f),P(3,Land,-2.26f),P(3,Land,-1),P(3,.81f,0),P(3,Land,1),P(3,Land,1.9f),P(.13f,Land,1.9f),P(.13f,Land,2.64f)}
        };
        float angle,clock,hop,distance;
        Vector3 center;
        int[] tiles;
        int selected=-1;
        public Campus(Camera camera) {
            cam=camera; cam.orthographic=true;
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=Hue(0x90d4d5);
            mat=new Material(Shader.Find("SameWay/Harbor"));
        }
        static void Release(GameObject g) {
            if(!g)return;
            g.SetActive(false);
            foreach(var m in g.GetComponentsInChildren<MeshFilter>(true))Object.Destroy(m.sharedMesh);
            Object.Destroy(g);
        }
        public void Hide() {if(root)root.SetActive(false);Mode=View.None;}
        public void Dispose() {Release(root); Object.Destroy(mat);}
        public void Show(View mode,int[] layouts) {
            Release(root);
            root=new GameObject("栖湾");
            moving=null;marker=null;selected=-1;houses=null;
            Mode=mode;tiles=layouts;people=null;smoke=null;
            angle=mode==View.Map?-25:-31;
            center=mode==View.Map?P(.15f,1.53f,.07f):mode==View.House?P(0,1.22f,0):P(0,1.04f,0);
            distance=mode==View.Map?6.39f:mode==View.House?4.89f:6.94f;
            PositionCamera();
            var m=new Model();
            m.Quad(P(-95,0,-95),P(95,0,-95),P(95,0,95),P(-95,0,95),new Color(1,1,1,0));
            if(mode==View.Map)Map(m);
            if(mode==View.House)Yard(m);
            if(mode==View.Play)Neighborhood(m);
            m.Make("岸边",root.transform,mat);
            if(mode==View.Map){
                people=new[]{Walker(false),Walker(true)};
                Walk(0,0);
            }
            if(mode==View.House)Build(0,-1);
            if(mode==View.Play)Rebuild();
            Flock(mode==View.Map?-5.4f:mode==View.House?-4.9f:-6.32f,mode==View.Map?-5.28f:-3f);
        }
        void PositionCamera() {
            float tilt=Mode==View.Map?34:Mode==View.House?32:38;
            cam.orthographicSize=distance*Max(1,1.77778f/cam.aspect);
            cam.transform.rotation=Quaternion.Euler(tilt,angle,0);
            cam.transform.position=center-cam.transform.forward*32;
        }
        public void Rotate(float amount){
            if(Mode==View.None)return;
            angle+=amount;PositionCamera();
        }
        public Vector2 Project(Vector3 p) {
            Vector3 v=cam.WorldToScreenPoint(p);
            float s=Min(Screen.width/1600f,Screen.height/900f);
            return new Vector2(800+(v.x-Screen.width*.5f)/s,450-(v.y-Screen.height*.5f)/s);
        }
        public void Tick(float delta,bool freeze,bool still) {
            PositionCamera();
            if(freeze)return;
            if(!still)clock+=delta;
            if(moving && hop<1) {
                hop=still?1:Min(1,hop+delta*3.64f);
                moving.transform.localPosition=P(0,.64f*Pow(1-hop,2)*(1.2f+Cos(hop*9)),0);
                moving.transform.localScale=P(1,1-.1f*Sin(PI*hop),1);
            }
            if(ducks!=null)for(int i=0;i<ducks.Length;i++) {
                var v=floaters[i];v.y+=.028f*Sin(clock*2.81f+i*2);
                v.x+=Sin(clock*.36f)*.728f;
                ducks[i].localPosition=v;ducks[i].localRotation=Quaternion.Euler(0,-90+Cos(clock*.36f)*75,Sin(clock*3+i)*4);
            }
            if(smoke!=null)for(int j=0;j<smoke.Length;j++){
                float k=Repeat(clock*.32f+j/4f,1);
                smoke[j].localPosition=P(.54f+k*.5f,3.06f+k*.9f,.14f);
                smoke[j].localScale=Vector3.one*(Sin(k*PI)*.68f+.05f);
            }
        }
        static void Quay(Model m,float x,float z,float w,float d,int ground) {
            m.Cube(x,.029f,z,w+.47f,.021f,d+.43f,0x79c1bd);
            m.Cube(x,.042f,z,w+.236f,.012f,d+.235f,0xc5ede1);
            m.Cube(x,.188f,z,w,.364f,d,0xb0a48b);
            m.Cube(x,.357f,z,w+.06f,.102f,d+.08f,0xeacc98);
            m.Cube(x,.45f,z,w+.082f,.114f,d+.092f,ground);
            for(int s=-1;s<=1;s+=2) {
                int cols=CeilToInt(w/.57f);
                for(int i=0;i<cols;i++)m.Cube(x+(i+.5f-cols*.5f)*w/cols,.23f,z+s*d*.5f,w/cols-.026f,.226f,.014f,(i%3==0)?0xd0bea2:0xdccbb1);
                cols=CeilToInt(d/.57f);
                for(int i=0;i<cols;i++)m.Cube(x+s*w*.5f,.226f,z+(i+.5f-cols*.5f)*d/cols,.02f,.209f,d/cols-.032f,0xdccbb1);
            }
        }
        static void Bridge(Model m,float x) {
            for(int i=0;i<20;i++) {
                float f=i/20f*PI,g=(i+1)/20f*PI;
                float z=-1.137f*Cos(f),z2=-1.137f*Cos(g),y=.502f+.315f*Sin(f),y2=.502f+.315f*Sin(g);
                m.Quad(P(x-.57f,y,z),P(x+.57f,y,z),P(x+.57f,y2,z2),P(x-.57f,y2,z2),Hue(i%2==0?0xecd7b2:0xf2debe));
                for(int s=-1;s<=1;s+=2) {
                    float xx=x+s*.57f;
                    m.Quad(P(xx,y,z),P(xx,y2,z2),P(xx,.02f+.593f*Sin(g),z2),P(xx,.02f+.593f*Sin(f),z),Hue(i%2==0?0xd5b791:0xdac0a0));
                    m.Beam(P(xx,y+.234f,z),P(xx,y2+.234f,z2),.082f,0xffefd6);
                    if(i%2==0)m.Cube(xx,y+.125f,z,.071f,.25f,.071f,0xe1c199);
                }
            }
        }
        void Map(Model m) {
            Quay(m,0,-2.69f,12,3.21f,0xb5ce84);
            Quay(m,0,2.69f,12,3.21f,0xb5ce84);
            m.Cube(0,.511f,-2.26f,11.93f,.02f,.88f,0xf4daa4);
            m.Cube(0,.511f,1.9f,11.93f,.02f,.87f,0xf4daa4);
            m.Cube(0,.522f,-3.23f,1.31f,.018f,2.13f,0xf4daa4);
            m.Cube(0,.522f,2.86f,1.51f,.018f,2.13f,0xf4daa4);
            foreach(float x in new[]{-2f,3f}){
                Bridge(m,x);
                for(int i=-1;i<=1;i+=2) {
                    m.Cube(x,.524f,i*1.666f,1.06f,.024f,1.14f,0xf1dbb8);
                    m.Lamp(x+.71f,Land,i*1.33f,.827f);
                }
            }
            m.House(-4.949f,Land,3.216f,1.688f,1.421f,2,0xfde2ac,0xe4724a,true);
            m.House(-3.397f,Land,3.524f,1.279f,1.291f,3,0xa3cbbb,0x418d81);
            m.House(-1.721f,Land,3.33f,1.6f,1.43f,2,0xffd9a8,0xc75442);
            m.House(1.921f,Land,3.529f,1.86f,1.291f,2,0xfff1d1,0xdf8256);
            m.House(4.981f,Land,3.27f,1.54f,1.69f,2,0xf7b694,0xc9614c,true);
            m.Tower(.116f,Land,3.53f);
            m.Tree(-.755f,Land,2.76f,.753f,0x78a456,true);
            m.Tree(.944f,Land,3.45f,.92f,0x739954,true);
            m.Garden(.95f,Land,2.57f,.745f);
            m.Tree(3.624f,Land,3.4f,1.08f,0xe9ae44);
            m.Tree(4.034f,Land,2.614f,.88f,0x96ad53,true);
            m.House(-5.15f,Land,-3.454f,1.38f,1.25f,2,0xe99974,0xbd5a41,true);
            m.House(-3.46f,Land,-3.49f,1.58f,1.176f,1,0xf9dfaf,0x4b9d92,true);
            m.Tree(-2.32f,Land,-3.59f,.89f,0xe7ac47);
            m.Garden(-1.48f,Land,-3.25f,1.108f);
            m.House(5.017f,Land,-3.389f,1.65f,1.14f,1,0xebca8d,0xcd6952,true);
            m.Tree(3.602f,Land,-3.322f,1.26f,0x5d9b66);
            m.Tree(2.633f,Land,-3.61f,.944f,0x8eb259,true);
            m.Bench(1.53f,Land,-3.333f);
            m.Bench(-.329f,Land,-1.337f);
            m.Cat(-3.37f,Land,-1.42f);
            for(int i=0;i<3;i++)m.Tree(1.06f+i*.647f,Land,-1.408f,.744f+i*.12f,i%2==0?0x7bad57:0x6aa769,true);
            m.Tree(-4.677f,Land,-1.48f,.829f,0x78a753);
            m.Tree(-5.56f,Land,1.403f,.88f,0x97b961);
            m.Garden(-3.91f,Land,1.308f,1.83f);
            m.Garden(1.04f,Land,1.317f,1.92f);
            m.Tree(5.49f,Land,-1.464f,.844f,0x78a753);
            m.Tree(4.58f,Land,-1.432f,.949f,0x699c4e);
            for(int s=-1;s<=1;s+=2) {
                m.Cube(.67f*s,1.108f,-3.823f,.28f,1.224f,.36f,0xf8e3c1);
                m.Cube(.67f*s,.673f,-3.823f,.4f,.23f,.45f,0xdab48a);
                m.Lamp(1.13f*s,Land,-3.903f,.73f);
                m.Cube(2.046f*s,Land+.198f,-4.078f,2.48f,.396f,.13f,0xfcebc7);
                m.Cube(2.046f*s,Land+.433f,-4.078f,2.535f,.06f,.18f,0xcb6b49);
            }
            m.Cube(0,1.717f,-3.823f,1.702f,.298f,.392f,0xfae7bc);
            m.Roof(0,1.907f,-3.823f,1.959f,.64f,.269f,0xd66146);
            m.Cube(0,1.73f,-4.03f,.874f,.204f,.04f,0x2e6664);
            for(int k=-1;k<=1;k++)m.Cube(k*.213f,1.732f,-4.06f,.109f,.103f,.02f,0xffd488);
            Boat(m,-4.56f,0);
            Boat(m,5.18f,.014f);
        }
        void Boat(Model m,float x,float z) {
            m.Disc(x,.042f,z,.84f,.34f,0x5aa4a7);
            m.Oval(x,.122f,z,.668f,.161f,.244f,0x874f3a,9,4);
            m.Oval(x,.19f,z,.563f,.107f,.183f,0xe79e61);
            m.Beam(P(x,.258f,z),P(x,1.25f,z),.036f,0x715342);
            m.Tri(P(x,.379f,z),P(x-.613f,.412f,z),P(x,1.21f,z),Hue(0xfff5d8));
            m.Tri(P(x+.051f,.4f,z),P(x+.532f,.408f,z),P(x+.046f,1.08f,z),Hue(0xf88361));
        }
        Transform Walker(bool woman) {
            var person=new Model();float size=woman?.953f:1;
            int hair=woman?0x703e28:0x313942;
            person.Oval(0,.63f,0,.201f,.214f,.189f,hair);
            person.Oval(0,.608f,-.05f,.177f,.174f,.174f,0xffc992);
            foreach(int s in new[]{-1,1}) {
                person.Oval(.067f*s,.632f,-.209f,.013f,.019f,.018f,0x4b3527,6,3);
                person.Cube(.063f*s,.124f,0,.074f,.223f,.078f,woman?0xffc89e:0x2f4960);
                person.Cube(.063f*s,.053f,-.016f,.099f,.089f,.149f,0xfff2ca);
                person.Oval(.136f*s,.332f,0,.039f,.13f,.045f,0xffc699,6,3);
            }
            person.Oval(0,.716f,-.106f,.183f,.089f,.102f,hair);
            person.Oval(0,.341f,0,.137f,.192f,.122f,woman?0xffce50:0xffffec);
            if(woman) {
                person.Oval(0,.236f,0,.184f,.116f,.154f,0x3d9389);
                person.Oval(-.156f,.719f,-.15f,.055f,.054f,.051f,0xffcc37);
            } else person.Cube(0,.353f,.128f,.214f,.24f,.09f,0x355974);
            var t=person.Make(woman?"林一禾":"陈屿",root.transform,mat).transform;
            t.localScale=Vector3.one*size;return t;
        }
        public void Walk(int option,float ratio) {
            var pts=Route[option];
            float u=Clamp01(ratio)*(pts.Length-1);
            int j=Min(pts.Length-2,FloorToInt(u));
            var pos=Vector3.Lerp(pts[j],pts[j+1],u-j);
            var dir=(pts[j+1]-pts[j]).normalized;
            if(people==null)return;
            for(int i=0;i<2;i++){
                float stride=u*8.8f+i*.82f;
                people[i].localPosition=pos+Vector3.Cross(dir,Vector3.up)*(i==0?.237f:-.237f)+Vector3.up*(.052f*Abs(Sin(stride))+.022f);
                people[i].localRotation=Quaternion.LookRotation(-dir)*Quaternion.Euler(0,0,Sin(stride)*5);
            }
        }
        void Flock(float x,float z) {
            ducks=new Transform[3];floaters=new Vector3[3];
            for(int i=0;i<3;i++){
                var duck=new Model();
                int color=i==0?0xfff5d4:0xffd067;
                duck.Disc(0,.025f,0,.212f,.257f,0xa6ded1);
                duck.Oval(0,.118f,0,.144f,.117f,.193f,color);
                duck.Oval(0,.235f,-.106f,.101f,.098f,.097f,color);
                duck.Cube(0,.224f,-.213f,.084f,.05f,.089f,0xf68d37);
                duck.Oval(-.074f,.262f,-.158f,.017f,.017f,.017f,0x233e3e,5,3);
                duck.Oval(.074f,.262f,-.158f,.017f,.017f,.017f,0x233e3e,5,3);
                ducks[i]=duck.Make("小鸭",root.transform,mat).transform;
                ducks[i].localScale=Vector3.one*(i==0?1:.73f);
                floaters[i]=P(x+i*.55f,0,z+.223f*Sin(2*i));
                ducks[i].localPosition=floaters[i];
            }
        }
        void Yard(Model m) {
            Quay(m,0,0,6.55f,4.89f,0xb5cc7a);
            m.Cube(0,Land,-1.817f,1.019f,.036f,1.176f,0xefdaae);
            m.Cube(0,Land,-2.13f,6.33f,.033f,.48f,0xefdaae);
            m.Tree(-2.46f,Land,.785f,1.491f,0x7cad51);
            m.Tree(-1.793f,Land,1.641f,.883f,0x5b996c,true);
            m.Tree(2.34f,Land,1.53f,1.423f,0xf3b441);
            m.Garden(-1.946f,Land,-.419f,1.662f);
            m.Lamp(-2.687f,Land,-1.775f,1.16f);
            m.Lamp(2.698f,Land,-1.775f,1.16f);
            Boat(m,4.284f,-1.212f);
            for(int i=0;i<=8;i++) {
                m.Cube(i*.66f-2.64f,.789f,2.187f,.136f,.557f,.117f,0xfff2d4);
            }
            m.Cube(0,.869f,2.187f,5.36f,.101f,.083f,0xfff2d4);
        }
        public void Build(int count,int prop) {
            Release(moving);moving=null;smoke=null;
            var m=new Model();
            if(count==0){m.Cube(0,Land+.071f,0,2.685f,.123f,2.26f,0xe4c8a0);}
            else {
                m.House(0,Land,0,2.347f,1.917f,Min(2,count),0xffdaa0,0xd96745,true,count>2);
                if(prop==0)m.Bench(1.824f,Land,-1.209f);
                if(prop==1)m.Garden(1.849f,Land,-1.15f,1.27f);
                if(prop==2){m.Cube(2,.576f,-1.16f,.945f,.133f,.716f,0xe3b877);m.Cat(2,.626f,-1.2f);}
            }
            moving=m.Make("新家",root.transform,mat); hop=count>0&&prop<0?0:1;
            if(count>=3) {
                smoke=new Transform[4];
                for(int i=0;i<4;i++){
                    var puff=new Model();puff.Oval(0,0,0,.192f,.206f,.168f,0xfffaeb,8,4);
                    smoke[i]=puff.Make("炊烟",moving.transform,mat).transform;
                }
            }
        }
        static Vector3 Plot(int i)=>P((i%5-2)*1.74f,Land,(i/5-2)*1.74f);
        void Neighborhood(Model m) {
            Quay(m,0,0,9.87f,9.87f,0xf3d3a1);
            for(int i=0;i<25;i++){
                var p=Plot(i);m.Cube(p.x,p.y+.027f,p.z,1.58f,.047f,1.58f,0xc4d68e);
                m.Disc(p.x,p.y+.061f,p.z,.069f,.069f,0xf5efcf);
            }
            for(int k=-1;k<=1;k+=2) {
                m.Lamp(k*4.568f,Land,-4.512f);
                m.Tree(k*4.472f,Land,4.52f,.96f,0x6c9c58,true);
                m.Garden(k*3.046f,Land,-4.54f,1.627f);
                m.Garden(k*3.029f,Land,4.546f,1.637f);
                m.Tree(k*4.596f,Land,.283f,.955f,0x84a951,true);
                m.Tree(k*4.688f,Land,1.563f,.782f,0xdda946);
            }
            Boat(m,6.022f,.432f);
            m.Bench(-1.214f,Land,-4.57f);m.Cat(.841f,Land,-4.43f);
        }
        GameObject[] houses;
        public void Rebuild() {
            if(houses==null)houses=new GameObject[25];
            for(int i=0;i<25;i++)Change(i,false);
        }
        public void Change(int i,bool animated) {
            Release(houses[i]);houses[i]=null;
            if(tiles[i]==0)return;
            var p=Plot(i);
            int n=tiles[i]%10,col=tiles[i]/10;
            var m=new Model();
            if(n==4)m.Tree(p.x,Land+.052f,p.z,1.08f,new[]{0x709d50,0xe8a74d,0x51936c,0xe6a8a2}[col],col==2);
            else m.House(p.x,Land+.054f,p.z,1.349f,1.267f,n,Walls[col],Tiles[col],(i+col)%2==0);
            houses[i]=m.Make("河畔小筑",root.transform,mat);
            if(animated){if(moving)moving.transform.localPosition=Vector3.zero;if(moving)moving.transform.localScale=Vector3.one; moving=houses[i]; hop=0;}
        }
        public int Hover() {
            var ray=cam.ScreenPointToRay(Input.mousePosition);
            int best=-1;float t=999f;
            for(int i=0;i<25;i++) {
                var p=Plot(i);int kind=tiles[i]%10;
                float y=kind==0?.08f:kind==4?1.75f:.33f+kind*.835f;
                Bounds b=new Bounds(p+Vector3.up*(y*.5f),new Vector3(1.724f,y,1.723f));
                if(b.IntersectRay(ray,out var d)&&d<t){best=i;t=d;}
            }
            if(best!=selected) {
                selected=best;Release(marker);marker=null;
                if(best>=0) {
                    var m=new Model();var p=Plot(best);
                    for(int k=-1;k<=1;k+=2){
                        m.Cube(p.x,.602f,p.z+.791f*k,1.65f,.069f,.086f,0xfffcce);
                        m.Cube(p.x+.791f*k,.602f,p.z,.08f,.069f,1.65f,0xfffcce);
                    }
                    marker=m.Make("落点",root.transform,mat);
                }
            }
            return best;
        }
    }
}
