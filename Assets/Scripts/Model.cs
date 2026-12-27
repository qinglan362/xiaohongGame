using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace SameWay {
    // Small batches of hand-modeled geometry. Light, eaves and contact shadows are
    // baked into the vertex colors; even a whole campus needs only a few draw calls.
    internal sealed class Model {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Color32> colors=new List<Color32>();
        readonly List<int> triangles=new List<int>();
        public static Color Hue(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        static Color Tint(Color c,float v)=>new Color(c.r*v,c.g*v,c.b*v+(1-v)*.15f,c.a);
        public static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
        static Vector3 Ring(float x,float y,float z,float a,float w,float d) => P(x+w*Cos(a),y,z+d*Sin(a));
        void Add(Vector3 v,Color c) {vertices.Add(v);colors.Add(c);}
        public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color color){
            int i=vertices.Count;Add(a,color);Add(b,color);Add(c,color);Add(d,color);
            triangles.Add(i);triangles.Add(i+1);triangles.Add(i+2);
            triangles.Add(i);triangles.Add(i+2);triangles.Add(i+3);
        }
        public void Tri(Vector3 a,Vector3 b,Vector3 c,Color color){
            int i=vertices.Count;Add(a,color);Add(b,color);Add(c,color);
            triangles.Add(i);triangles.Add(i+1);triangles.Add(i+2);
        }
        public void Cube(float x,float y,float z,float w,float h,float d,int rgb,float light=1){
            var c=Tint(Hue(rgb),light);
            float l=x-w*.5f,r=x+w*.5f,f=z-d*.5f,b=z+d*.5f,lo=y-h*.5f,up=y+h*.5f;
            Quad(P(l,up,f),P(l,up,b),P(r,up,b),P(r,up,f),Tint(c,1.033f));
            Quad(P(l,lo,f),P(r,lo,f),P(r,up,f),P(l,up,f),Tint(c,.963f));
            Quad(P(l,lo,b),P(r,lo,b),P(r,up,b),P(l,up,b),Tint(c,.795f));
            Quad(P(l,lo,f),P(l,lo,b),P(l,up,b),P(l,up,f),Tint(c,.881f));
            Quad(P(r,lo,f),P(r,lo,b),P(r,up,b),P(r,up,f),Tint(c,.805f));
            Quad(P(l,lo,f),P(l,lo,b),P(r,lo,b),P(r,lo,f),Tint(c,.68f));
        }
        public void Beam(Vector3 a,Vector3 b,float width,int color,int edges=6) {
            Vector3 delta=(b-a).normalized;
            var u=Vector3.Cross(delta,Abs(delta.y)>.96f?Vector3.forward:Vector3.up).normalized*(width*.5f);
            var v=Vector3.Cross(delta,u);
            for(int k=0;k<edges;k++){
                float f=2*PI*k/edges,g=2*PI*(k+1)/edges;
                Vector3 p=u*Cos(f)+v*Sin(f),q=u*Cos(g)+v*Sin(g);
                Quad(a+p,b+p,b+q,a+q,Tint(Hue(color),.91f+.108f*Cos(f+1)));
                Tri(b,b+p,b+q,Hue(color));Tri(a,a+p,a+q,Hue(color));
            }
        }
        public void Oval(float x,float y,float z,float w,float h,float d,int rgb,int count=9,int bands=5){
            Color c=Hue(rgb);
            for(int j=0;j<bands;j++) {
                float a=PI*j/bands-PI/2,b=PI*(j+1)/bands-PI/2;
                float y1=y+h*Sin(a),y2=y+h*Sin(b);
                for(int i=0;i<count;i++) {
                    float f=i*2*PI/count,g=(i+1)*2*PI/count;
                    var p=Ring(x,y1,z,f,w*Cos(a),d*Cos(a));
                    var q=Ring(x,y1,z,g,w*Cos(a),d*Cos(a));
                    var r=Ring(x,y2,z,g,w*Cos(b),d*Cos(b));
                    var s=Ring(x,y2,z,f,w*Cos(b),d*Cos(b));
                    float angle=(a+b)*.5f;
                    float lum=.878f+.127f*Sin(angle)-.142f*Cos(f+.14f)*Cos(angle)-.046f*Sin(f)*Cos(angle);
                    Quad(p,q,r,s,Tint(c,lum));
                }
            }
        }
        public void Disc(float x,float y,float z,float w,float d,int rgb,int sides=14) {
            for(int i=0;i<sides;i++)Tri(P(x,y,z),Ring(x,y,z,2*PI*i/sides,w,d),Ring(x,y,z,2*PI*(i+1)/sides,w,d),Hue(rgb));
        }
        public void Shade(float x,float y,float z,float w,float d,float strength=.34f,int rgb=0x463b3b) {
            var shade=Hue(rgb);shade.a=strength;
            var clear=shade;clear.a=0;
            int n=20;
            for(int j=0;j<n;j++) {
                int i=vertices.Count;
                Add(P(x,y,z),shade);
                Add(Ring(x,y,z,2*PI*j/n,w,d),clear);
                Add(Ring(x,y,z,2*PI*(j+1)/n,w,d),clear);
                triangles.Add(i);triangles.Add(i+1);triangles.Add(i+2);
            }
        }
        public void Skirt(float x,float y,float z,float bottom,float top,float h,float depth,int rgb,int sides=18) {
            for(int i=0;i<sides;i++) {
                float a=2*PI*i/sides,b=2*PI*(i+1)/sides;
                var p=Ring(x,y,z,a,bottom,bottom*depth);var q=Ring(x,y,z,b,bottom,bottom*depth);
                var r=Ring(x,y+h,z,b,top,top*depth);var s=Ring(x,y+h,z,a,top,top*depth);
                Quad(p,q,r,s,Tint(Hue(rgb),.935f-.12f*Cos(a+.19f)-.05f*Sin(a)));
                Tri(r,s,P(x,y+h,z),Hue(rgb));Tri(q,p,P(x,y,z),Tint(Hue(rgb),.85f));
            }
        }
        public GameObject Make(string name,Transform parent,Material material) {
            var obj=new GameObject(name);
            obj.transform.SetParent(parent,false);
            var mesh=new Mesh{name=name};
            if(vertices.Count>65000)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.SetColors(colors);
            mesh.RecalculateBounds(); mesh.UploadMeshData(true);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=obj.AddComponent<MeshRenderer>();r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            r.sharedMaterial=material;
            return obj;
        }
        public void Tree(float x,float y,float z,float s,int rgb,bool tall=false) {
            Disc(x+.13f*s,y+.011f,z+.09f*s,.45f*s,.31f*s,0x849f70);
            Cube(x,y+.44f*s,z,.124f*s,.89f*s,.124f*s,0x865b40);
            if(tall)Oval(x,y+1.04f*s,z,.355f*s,.884f*s,.344f*s,rgb,8,6);
            else {
                Oval(x,y+.97f*s,z,.56f*s,.62f*s,.5f*s,rgb);
                Oval(x-.27f*s,y+.92f*s,z-.13f*s,.35f*s,.38f*s,.35f*s,rgb,7,4);
                Oval(x+.21f*s,y+1.26f*s,z,.35f*s,.42f*s,.35f*s,rgb,7,4);
            }
        }
        public void Roof(float x,float y,float z,float w,float d,float h,int roof,bool spire=false) {
            float f=z-d/2,b=z+d/2,l=x-w/2,r=x+w/2;
            float e=spire?0:w*.265f;
            var a=P(x-e,y+h,z); var t=P(x+e,y+h,z);
            var c=Hue(roof);
            Cube(x,y-.039f,z,w,.076f,d,0xffecd6);
            Quad(P(l,y,f),P(r,y,f),t,a,c);
            Quad(P(l,y,b),P(r,y,b),t,a,Tint(c,.835f));
            Tri(P(l,y,f),P(l,y,b),a,Tint(c,.926f));
            Tri(P(r,y,b),P(r,y,f),t,Tint(c,.745f));
            if(!spire) {
                Cube(x,y+h+.006f,z,e*2+.06f,.067f,.107f,roof,1.07f);
                for(int i=1;i<=3;i++) {
                    float k=i/4f;
                    Cube(x,y+k*h,z-d*.5f*(1-k),w*(1-.47f*k),.031f,.034f,roof,.91f);
                    Cube(x,y+k*h,z+d*.5f*(1-k),w*(1-.47f*k),.031f,.034f,roof,.83f);
                }
            }
        }
        public void House(float x,float y,float z,float w,float d,int levels,int wall,int roof,bool shop=false,bool top=true) {
            float height=levels*.835f;
            Cube(x,y+.06f,z,w+.19f,.12f,d+.14f,0xb7ab93);
            Cube(x,y+height*.5f+.07f,z,w,height,d,wall);
            for(int i=0;i<levels;i++){
                float t=y+.07f+i*.835f;
                int cols=Mathf.Max(2,Mathf.RoundToInt(w/.57f));
                Cube(x,t+.792f,z,w+.06f,.062f,d+.06f,0xffefd4);
                for(int sign=-1;sign<=1;sign+=2){
                    float zz=z+sign*d*.5f;
                    for(int k=0;k<cols;k++) {
                        float xx=x+((k+.5f)/cols-.5f)*w;
                        bool door=k==cols/2 && i==0;
                        Cube(xx,t+(door?.37f:.45f),zz+sign*.016f,.33f,door?.7f:.46f,.05f,0xfff2ce);
                        Cube(xx,t+(door?.36f:.45f),zz+sign*.047f,.245f,door?.61f:.35f,.026f,door?0x4c7270:0x527c82);
                        if(!door) {
                            Cube(xx,t+.45f,zz+sign*.069f,.025f,.36f,.015f,0xfff4de);
                            Cube(xx,t+.5f,zz+sign*.072f,.267f,.028f,.02f,0xfff4de);
                            Cube(xx,t+.231f,zz+sign*.065f,.398f,.053f,.146f,0xe0c091);
                            if((k+i)%3==0 && i>0) {
                                Cube(xx,t+.27f,zz+sign*.103f,.32f,.079f,.115f,0xd87b51);
                                for(int j=-1;j<=1;j++)Oval(xx+j*.093f,t+.35f,zz+sign*.09f,.074f,.07f,.07f,j==0?0xf2a266:0x7da760,6,3);
                            }
                        } else Cube(xx+.075f,t+.35f,zz+sign*.067f,.04f,.04f,.04f,0xffd96a);
                    }
                    for(int k=-1;k<=1;k+=2){
                        float xx=x+sign*w*.5f;
                        float pos=z+k*d*.216f;
                        Cube(xx+sign*.012f,t+.44f,pos,.046f,.494f,.34f,0xfff1de);
                        Cube(xx+sign*.044f,t+.44f,pos,.038f,.373f,.252f,0x466574);
                        Cube(xx+sign*.071f,t+.489f,pos,.021f,.025f,.265f,0xfff1de);
                    }
                }
            }
            float up=y+.07f+height;
            if(top) {
                Roof(x,up+.044f,z,w+.24f,d+.26f,.44f,roof);
                Cube(x+w*.27f,up+.413f,z+.09f,.21f,.59f,.215f,wall);
                Cube(x+w*.27f,up+.754f,z+.09f,.275f,.105f,.266f,roof,.84f);
            } else Cube(x,up+.011f,z,w+.13f,.07f,d+.12f,0xeac789);
            if(shop)for(int k=0;k<9;k++) {
                float xx=x+w*((k+.5f)/9-.5f),zz=z-d*.5f;
                int c=k%2==0?roof:0xfff1d4;
                Cube(xx,y+.786f,zz-.173f,w/9+.005f,.105f,.425f,c);
                Cube(xx,y+.701f,zz-.385f,w/9+.003f,.135f,.051f,c,.966f);
            }
        }
        public void Tower(float x,float y,float z) {
            Cube(x,y+1.632f,z,1.075f,3.27f,1.06f,0xf6dda5);
            Cube(x,y+2.041f,z,1.241f,.184f,1.23f,0xffeee2);
            Cube(x,y+3.17f,z,1.261f,.168f,1.24f,0xffeee2);
            for(int side=-1;side<=1;side+=2){
                for(int k=-1;k<=1;k+=2) {
                    Cube(x+k*.423f,y+1.059f,z+side*.522f,.1f,1.906f,.095f,0xfff1d9);
                    Cube(x+k*.156f,y+1.34f,z+side*.537f,.169f,.652f,.052f,0x60828a);
                    Cube(x+.537f*side,y+1.34f,z+k*.156f,.052f,.652f,.169f,0x60828a);
                }
                for(int axis=0;axis<2;axis++) {
                    Vector3 center=P(x,y+2.625f,z);
                    Vector3 n=(axis==0?Vector3.forward:Vector3.right)*side;
                    Vector3 u=axis==0?Vector3.right:Vector3.forward;
                    Beam(center+n*.52f,center+n*.57f,.79f,0x997458,18);
                    Beam(center+n*.572f,center+n*.58f,.664f,0xfffae6,18);
                    Vector3 face=center+n*.6f;
                    Beam(face,face+Vector3.up*.24f,.043f,0x355858);
                    Beam(face,face+Vector3.up*.092f+u*.155f,.049f,0x355858);
                }
            }
            Roof(x,y+3.267f,z,1.357f,1.34f,1.19f,0xd56a4b,true);
            Beam(P(x,y+4.425f,z),P(x,y+4.855f,z),.043f,0xa67842);
            Oval(x,y+4.61f,z,.112f,.102f,.112f,0xffc257);
            Tri(P(x,y+4.855f,z),P(x+.53f,y+4.71f,z),P(x,y+4.59f,z),Hue(0xe65641));
        }
        public void Lamp(float x,float y,float z,float s=1) {
            const int iron=0x415e61;
            Cube(x,y+.43f*s,z,.048f*s,.867f*s,.048f*s,iron);
            Cube(x,y+.11f*s,z,.12f*s,.23f*s,.12f*s,iron);
            Cube(x,y+.913f*s,z,.158f*s,.225f*s,.158f*s,0xffdb83);
            Cube(x,y+.78f*s,z,.209f*s,.06f*s,.21f*s,iron);
            Roof(x,y+1.087f*s,z,.261f*s,.261f*s,.112f*s,iron,true);
        }
        public void Bench(float x,float y,float z) {
            foreach(float a in new[]{-.41f,.41f}) {
                Cube(x+a,y+.145f,z,.068f,.29f,.37f,0x47666a);
                Cube(x+a,y+.33f,z+.174f,.061f,.57f,.064f,0x47666a);
            }
            for(int i=-1;i<=1;i++)Cube(x,y+.31f,z+.124f*i,1.19f,.066f,.103f,0xb87947);
            for(int i=0;i<2;i++)Cube(x,y+.462f+i*.126f,z+.175f,1.19f,.095f,.067f,0xd49154);
        }
        public void Garden(float x,float y,float z,float w) {
            Cube(x,y+.076f,z,w,.15f,.419f,0xba7658);
            Cube(x,y+.175f,z,w+.066f,.063f,.471f,0xf9dfae);
            for(int i=0;i<8;i++){
                float dx=(i-3.5f)*w/8;
                Oval(x+dx,y+.24f,z,.161f,.127f,.205f,i%2==0?0x76a866:0x538e63,6,3);
                Oval(x+dx,y+.36f,z-.059f,.08f,.091f,.085f,i%3==0?0xffdb67:i%3==1?0xff927a:0xfff4d7,6,3);
            }
        }
        public void Cat(float x,float y,float z) {
            int fur=0xef9940;
            Disc(x,y+.01f,z,.37f,.18f,0xbdaa81);
            Oval(x,y+.235f,z,.229f,.297f,.184f,fur);
            Oval(x,y+.48f,z-.04f,.251f,.198f,.218f,fur);
            Oval(x,y+.39f,z-.199f,.141f,.1f,.082f,0xffedcd);
            foreach(int side in new[]{-1,1}) {
                Tri(P(x+side*.23f,y+.55f,z-.11f),P(x+side*.194f,y+.76f,z-.085f),P(x+side*.05f,y+.585f,z-.12f),Hue(fur));
                Oval(x+side*.088f,y+.51f,z-.244f,.026f,.032f,.021f,0x472e24,6,3);
            }
            Beam(P(x,y+.124f,z),P(x+.363f,y+.09f,z),.1f,fur);
            Beam(P(x+.363f,y+.09f,z),P(x+.381f,y+.26f,z),.088f,fur);
        }
    }
}
