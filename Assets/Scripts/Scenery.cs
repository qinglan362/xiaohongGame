using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static SameWay.Model;

namespace SameWay {
    internal sealed partial class Stroll {
        const int Cream=0xfff4d9, Teal=0x327b76, Dark=0x395360, Brick=0xde6443, Wood=0xae6b42,
            Jade=0x6ea25b, Sand=0xf4d89c, Peach=0xfa9c6b, Blue=0x639eaf, Butter=0xffca59;
        Model m,shades;
        bool night=>zone==4||zone==5;
        bool room=>zone==1||zone==7||zone==9;
        class Drifter {
            public Transform node;
            public Vector3 origin;
            public float speed,range;
            public int type;
        }
        Transform Drift(Model shape,string name,float x,float y,float z,int style=0,float rate=1,float distance=.16f) {
            var obj=shape.Make(name,root.transform,mat).transform;
            obj.localPosition=P(x,y,z);
            motion.Add(new Drifter{node=obj,origin=obj.localPosition,speed=rate,range=distance,type=style});
            return obj;
        }
        void UpdateMotion(float dt) {
            for(int i=0;i<motion.Count;i++){
                var a=motion[i];float t=(lowMotion?0:clock)*a.speed+i*1.35f;
                var p=a.origin;
                switch(a.type){
                    case 0:p.y+=Sin(t)*a.range;a.node.localRotation=Quaternion.Euler(0,0,4*Cos(t));break;
                    case 1:p.x+=Sin(t*.54f)*a.range;p.y+=.039f*Cos(t*4);a.node.localRotation=Quaternion.Euler(0,-97*Cos(t*.54f),3*Sin(t*4));break;
                    case 2:p.y+=Abs(Sin(t))*.045f;a.node.localRotation=Quaternion.Euler(0,20*Sin(t*.7f),0);break;
                    case 3:a.node.localRotation=Quaternion.Euler(0,0,a.range*Sin(t));break;
                    case 4:{
                        float f=Repeat(t,.99f);p.y+=f*.72f;p.x+=f*.21f;
                        a.node.localScale=Vector3.one*(.035f+Sin(f*PI)*a.range);break;
                    }
                    case 5:p.x=Repeat(t*a.range+17,34)-17;break;
                    case 6:a.node.localRotation=Quaternion.Euler(0,t*29,0);break;
                }
                a.node.localPosition=p;
            }
        }
        void BuildPlace() {
            m=new Model();shades=new Model();
            int tone=zone==2?0xd6e6ef:zone==3||zone==11?0xffddb9:zone==4?0xdbc2de:zone==5?0xc5d3f4:0xfffdf8;
            mat.SetColor("_Tone",Hue(tone));
            mat.SetColor("_Sea",Hue(night?0x496580:zone==11?0xec9580:zone==6?0x3db5bf:0x64c5c6));
            mat.SetColor("_Tide",Hue(night?0x898cb2:zone==11?0xffdfad:0xb6e9df));
            m.Quad(P(-85,-.564f,-85),P(85,-.564f,-85),P(85,-.564f,85),P(-85,-.564f,85),new Color(1,1,1,0));
            if(room)RoomShell();
            else if(zone!=12) {
                int grass=zone==5?0xe6eef9:zone==6?0xf3daa9:zone==4?0x927e8b:zone==3?0xb4c679:zone==2?0x8abd92:0xb1cf81;
                Island(0,-.32f,19.2f,11.59f,grass);
                if(zone!=6 && zone!=10)Horizon();
                else {
                    Duck(-4.36f,-6.99f);Duck(-5.06f,-7.33f,.66f);
                    Boat(8.2f,-6.96f);Boat(-9.99f,3.09f);
                }
            }
            switch(zone) {
                case 0:Gate();break;
                case 1:Library();break;
                case 2:Rain();break;
                case 3:Track();break;
                case 4:Market();break;
                case 5:Winter();break;
                case 6:Coast();break;
                case 7:Cafe();break;
                case 8:Lawn();break;
                case 9:Home();break;
                case 10:Wedding();break;
                case 11:Sunday();break;
                case 12:Crossing();break;
                case 13:Post();break;
            }
            m.Make("街景",root.transform,mat);
            shades.Make("日影",root.transform,soft);
            m=shades=null;
        }
        void Block(float x,float z,float w,float d,float extra=.25f) {
            ground.Block(x,z,w,d,extra);
            shades.Shade(x+.1f,.026f,z,w*.92f+.42f,d*.82f+.37f,.37f);
        }
        void Island(float x,float z,float w,float d,int col) {
            m.Cube(x,-.549f,z,w+.49f,.071f,d+.51f,0x9dceba);
            m.Cube(x,-.332f,z,w,.432f,d,0xba9271);
            m.Cube(x,-.153f,z,w+.07f,.114f,d+.07f,0xe1b98c);
            m.Cube(x,-.059f,z,w+.18f,.104f,d+.18f,col);
            int count=CeilToInt(w/.83f);
            for(int i=0;i<count;i++)m.Cube(x+(i+.5f-count*.5f)*w/count,-.27f,z-d*.5f,w/count-.021f,.42f,.084f,i%2==0?0xe4be91:0xf1d59e);
        }
        void Pave(float x,float z,float w,float d,int col=Sand,float y=.002f) {
            m.Cube(x,y-.009f,z,w,.018f,d,col);
        }
        void Path(float x,float z,float w,float d,int tile=0xf1d79f,int line=0xe1bc8d) {
            Pave(x,z,w,d,line);
            int u=Max(1,RoundToInt(w/1.12f)),v=Max(1,RoundToInt(d/.81f));
            for(int a=0;a<u;a++)for(int b=0;b<v;b++) {
                float xx=x+(a+.5f-u*.5f)*w/u,zz=z+(b+.5f-v*.5f)*d/v;
                m.Cube(xx,-.002f,zz,w/u-.018f,.021f,d/v-.018f,tile,.974f+.025f*Cos(a*9+b*5));
            }
        }
        void Horizon() {
            m.Cube(0,-.421f,12,52,.7f,12.86f,night?0x485575:0x9ab783);
            for(int k=-6;k<=6;k++){
                var x=k*3.45f;
                float z=9.51f+Sin(73*k)*1.39f;
                m.House(x,0,z,3.29f,2.56f,3+Abs(k*47)%3,
                    night?(k%2==0?0x636586:0x667892):k%3==0?0xf5b797:k%2==0?0xffe2ac:0xc7dbc4,
                    zone==5?Cream:night?0x484766:k%2==0?0xd95c48:0xcd7b4e);
                m.Tree(x+1.47f,0,6.91f,1.88f,night?0x486573:k%2==0?0x6b9b52:0x88ac5d,true);
            }
            if(zone!=5) {
                Duck(3.4f,-7.52f);Duck(2.71f,-7.63f,.66f);
                Duck(2.14f,-7.24f,.66f);
            }
        }
        void Bush(float x,float z,float s=1,int tint=0x699f52) {
            m.Oval(x,.19f*s,z,.62f*s,.45f*s,.51f*s,tint,8,5);
            m.Oval(x+.38f*s,.16f*s,z-.11f*s,.43f*s,.32f*s,.4f*s,0x89b158,7,4);
            for(int j=0;j<4;j++)m.Oval(x+Sin(x*21+j*5)*.45f*s,(.26f+.11f*j)*s,z-.29f*s,.071f*s,.085f*s,.09f*s,j%2==0?Cream:Butter,6,3);
            shades.Shade(x,.024f,z,.99f*s,.64f*s);
        }
        void Tree(float x,float z,float s,int col=0x72a850,bool tall=false) {
            m.Tree(x,.012f,z,s,col,tall);
            Block(x,z,.44f*s,.39f*s);
            shades.Shade(x+.45f*s,.023f,z+.09f*s,.9f*s,.64f*s,.324f,0x284738);
            if(zone==5) {
                m.Oval(x,1.48f*s,z,.47f*s,.26f*s,.49f*s,0xf5f8ff,9,5);
                m.Oval(x-.26f*s,1.21f*s,z-.04f*s,.347f*s,.121f*s,.338f*s,0xf5f8ff);
            }
        }
        void Blossoms(float x,float z,float width,int col=0xfff5d8,int count=12) {
            for(int i=0;i<count;i++){
                float u=x+width*(i/(float)count-.48f),v=z+Sin(i*18+x)*.23f,h=.151f+.17f*Abs(Sin(i*4+z));
                m.Beam(P(u,.014f,v),P(u+.04f,h,v),.032f,0x589154,4);
                m.Oval(u+.04f,h,v,.081f,.066f,.083f,i%4==0?Butter:col,6,3);
            }
        }
        void Pot(float x,float z,float y=0,float s=1,int col=Brick) {
            m.Skirt(x,y,z,.186f*s,.259f*s,.367f*s,1,col,10);
            m.Skirt(x,y+.326f*s,z,.283f*s,.284f*s,.095f*s,1,col,10);
            for(int i=0;i<8;i++){
                float a=i*2*PI/8;
                var tip=P(x+Cos(a)*(.253f+.13f*(i%2))*s,y+(.56f+.13f*(i%3))*s,z+Sin(a)*.257f*s);
                m.Beam(P(x,y+.39f*s,z),tip,.116f*s,i%2==0?0x568f58:0x86b752);
                m.Oval(tip.x,tip.y,tip.z,.126f*s,.113f*s,.114f*s,0x74a454,7,4);
                if(i%3==0)m.Oval(tip.x,tip.y+.114f*s,tip.z,.087f*s,.112f*s,.087f*s,Butter,7,4);
            }
            if(y<.1f)Block(x,z,.39f*s,.39f*s);
        }
        void Lamp(float x,float z,float s=1.9f) {
            m.Lamp(x,.025f,z,s);Block(x,z,.135f,.135f);
            if(night)shades.Shade(x,.026f,z,2.15f,1.71f,.65f,0xffcc83);
        }
        void Bench(float x,float z,float width=2.13f) {
            foreach(int i in new[]{-1,1}) {
                var xx=x+i*(width*.5f-.16f);
                m.Cube(xx,.239f,z,.108f,.5f,.59f,Dark);
                m.Cube(xx,.51f,z+.274f,.091f,.96f,.089f,Dark);
            }
            for(int i=-1;i<=1;i++)m.Cube(x,.511f,z+i*.212f,width,.089f,.193f,0xc3834b);
            for(int i=0;i<2;i++)m.Cube(x,.736f+i*.226f,z+.28f,width,.164f,.071f,0xd69156);
            Block(x,z,width,.57f);
        }
        void Rail(float x,float z,float width,int bars,int col=0xffeac5) {
            for(int i=0;i<=bars;i++){
                float xx=x+(i/(float)bars-.5f)*width;
                m.Cube(xx,.32f,z,.091f,.644f,.101f,col);
                m.Cube(xx,.67f,z,.134f,.061f,.145f,col);
            }
            for(int i=0;i<2;i++)m.Cube(x,.269f+i*.305f,z,width,.079f,.073f,col);
        }
        void Garland(float x,float z,float width,float y,bool glow=false) {
            int steps=CeilToInt(width/.74f);
            Vector3 last=P(x-width*.5f,y,z);
            for(int i=1;i<=steps;i++) {
                float f=i/(float)steps;
                Vector3 p=P(x+width*(f-.5f),y-.64f*Sin(f*PI),z);
                var c=(last+p)*.5f;
                m.Beam(last,p,.033f,glow?Dark:0x8d7756,5);
                if(glow) {
                    m.Beam(c,c-Vector3.up*.125f,.04f,Dark,5);
                    m.Oval(c.x,c.y-.202f,c.z,.104f,.131f,.087f,i%2==0?0xffd572:Cream,7,4);
                } else {
                    m.Tri(Vector3.Lerp(last,p,.128f),Vector3.Lerp(last,p,.872f),c-Vector3.up*.404f,Hue(i%4==0?Teal:i%4==1?Brick:i%4==2?Butter:Cream));
                }
                last=p;
            }
        }
        void Kitten(float x,float z,float y=.03f,float s=1) {
            var a=new Model();a.Cat(0,0,0);
            var node=Drift(a,"橘猫",x,y,z,2,1.45f);
            node.localScale=Vector3.one*s;
            shades.Shade(x,y+.013f,z,.49f*s,.28f*s);
        }
        void Duck(float x,float z,float s=1) {
            var a=new Model();
            a.Oval(0,0,0,.18f,.126f,.259f,s<1?0xffd867:Cream);
            a.Oval(0,.16f,-.146f,.131f,.147f,.147f,s<1?0xffcf5b:Cream);
            a.Cube(0,.14f,-.277f,.117f,.058f,.113f,0xef8237);
            a.Disc(0,-.057f,0,.27f,.355f,0xa0e9d7);
            var node=Drift(a,"浮鸭",x,-.468f,z,1,.54f,1.08f);
            node.localScale=Vector3.one*s;
        }
        void Boat(float x,float z) {
            var a=new Model();
            a.Oval(0,0,0,.87f,.283f,.36f,0xa56445);
            a.Oval(0,.136f,0,.85f,.172f,.339f,0xe9aa69);
            a.Beam(P(0,.19f,0),P(0,1.89f,0),.052f,Wood);
            a.Tri(P(-.79f,.39f,0),P(-.032f,1.834f,0),P(-.032f,.39f,0),Hue(Cream));
            a.Tri(P(.068f,.4f,0),P(.068f,1.576f,0),P(.67f,.4f,0),Hue(Brick));
            Drift(a,"帆船",x,-.451f,z,0,1.7f,.053f);
        }
        void Citizen(float x,float z,int id,float rot=0) {
            // Simplified passers-by occupy only the scenery beyond the path.
            var a=new Model();int[] clothes={0xeb9361,0x62a9b4,0xf7cb5a,0x679676,0xe1a0a9,0xf9f1d4};
            int hair=id%2==0?0x795447:0x423c44;
            a.Oval(0,1.13f,.04f,.305f,.34f,.318f,hair);
            a.Oval(0,1.075f,-.07f,.282f,.258f,.265f,0xffc997);
            a.Oval(0,1.282f,-.074f,.286f,.188f,.268f,hair);
            a.Skirt(0,.382f,0,.246f,.181f,.43f,.81f,clothes[id%6]);
            foreach(int s in new[]{-1,1}){
                a.Cube(s*.104f,.199f,0,.121f,.409f,.164f,Dark);
                a.Oval(s*.095f,1.093f,-.327f,.031f,.044f,.02f,Dark,6,4);
                a.Oval(s*.21f,.57f,.016f,.072f,.195f,.081f,clothes[id%6]);
            }
            var n=a.Make("路人",root.transform,mat).transform;
            n.localPosition=P(x,.018f,z);n.localRotation=Quaternion.Euler(0,rot,0);
            Block(x,z,.31f,.31f,.18f);
        }
        void Stall(float x,float z,int col,int goods=0,float w=2.96f) {
            m.Cube(x,.487f,z,w*.91f,.969f,1.344f,Wood);
            for(int i=0;i<9;i++)m.Cube(x+w*(i-4)/10,.579f,z-.68f,w*.095f,.63f,.034f,goods==3?0x507969:0xe2ac66);
            m.Cube(x,.997f,z,w,.123f,1.51f,0xffda93);
            for(int j=-1;j<=1;j+=2){
                m.Cube(x+j*w*.445f,1.187f,z+.482f,.084f,2.375f,.101f,Wood);
                m.Cube(x+j*w*.445f,1.184f,z-.61f,.084f,2.37f,.097f,Wood);
            }
            for(int k=0;k<9;k++){
                float a=x-w*.55f+w*1.1f*k/9,b=a+w*1.1f/9;
                int tone=k%2==0?col:Cream;
                m.Quad(P(a,2.139f,z-1.09f),P(b,2.139f,z-1.09f),P(b,2.763f,z+.19f),P(a,2.763f,z+.19f),Hue(tone));
                m.Quad(P(a,2.763f,z+.19f),P(b,2.763f,z+.19f),P(b,2.132f,z+.976f),P(a,2.132f,z+.976f),Hue(tone));
                m.Cube((a+b)/2,2.092f,z-1.054f,b-a,.207f,.118f,tone);
                m.Oval((a+b)*.5f,2.016f,z-1.065f,(b-a)*.49f,.131f,.079f,tone,8,4);
            }
            for(int i=-2;i<=2;i++)for(int j=0;j<2;j++){
                float u=x+i*.379f,v=z-.38f+j*.434f;
                if(goods==0)m.Cube(u,1.112f,v,.303f,.117f,.401f,i%2==0?Cream:0xa9dadd);
                if(goods==1)m.Oval(u,1.206f,v,.184f,.179f,.182f,j==0?0xfe9833:0x8aba55);
                if(goods==2)Bottle(u,1.065f,v,i%2==0?0xe98b35:0xb0dac2);
                if(goods==3)m.Oval(u,1.17f,v,.167f,.124f,.165f,j==0?Cream:0xfab866);
            }
            Block(x,z,w,1.6f);
        }
        void Bottle(float x,float y,float z,int tint) {
            m.Skirt(x,y,z,.102f,.089f,.355f,1,tint,8);
            m.Skirt(x,y+.117f,z,.106f,.101f,.132f,1,Cream,8);
            m.Skirt(x,y+.344f,z,.087f,.044f,.093f,1,tint,8);
            m.Skirt(x,y+.43f,z,.044f,.043f,.11f,1,tint,8);
            m.Cube(x,y+.549f,z,.102f,.055f,.106f,Brick);
        }
        void Letterbox(float x,float z) {
            m.Skirt(x,.032f,z,.446f,.318f,.27f,1,0x245454,12);
            m.Skirt(x,.252f,z,.35f,.35f,1.23f,1,0x2d8375,14);
            m.Skirt(x,1.327f,z,.377f,.368f,.19f,1,Teal,14);
            m.Oval(x,1.477f,z,.408f,.196f,.403f,0x499375,12,5);
            m.Cube(x,1.188f,z-.349f,.462f,.137f,.063f,0x1d4943);
            m.Cube(x,1.296f,z-.386f,.502f,.067f,.173f,0x53a076);
            m.Cube(x,.82f,z-.365f,.27f,.207f,.021f,Cream);
            Block(x,z,.72f,.66f);
        }
        void Baggage() {
            var a=new Model();
            a.Cube(0,.531f,0,.641f,.961f,.44f,0x6dc6b3);
            for(int j=-2;j<=2;j++)a.Cube(j*.116f,.54f,-.229f,.054f,.789f,.035f,0x8bd6c4);
            for(int s=-1;s<=1;s+=2){
                a.Cube(.126f*s,1.221f,0,.036f,.518f,.043f,Dark);
                a.Oval(s*.217f,.072f,0,.077f,.088f,.107f,Dark);
            }
            a.Cube(0,1.485f,0,.35f,.073f,.08f,Dark);
            a.Beam(P(.1f,1.397f,-.045f),P(.317f,1.137f,-.093f),.093f,0x4c9d4b);
            a.Beam(P(.13f,1.397f,-.045f),P(.103f,1.096f,-.123f),.077f,0x82b855);
            caseHandle=a.Make("绿格子丝带",root.transform,mat).transform;
        }
        void UpdateParasol() {
            bool open=line>=9;
            if(open&&!parasol){
                var a=new Model();
                a.Beam(P(0,-1.29f,0),P(0,.49f,0),.046f,0x745441);
                for(int j=0;j<12;j++){
                    float p=j*PI/6,q=(j+1)*PI/6;
                    var l=P(1.31f*Cos(p),0,1.31f*Sin(p));
                    var r=P(1.31f*Cos(q),0,1.31f*Sin(q));
                    var u=l*.61f+Vector3.up*.343f;var v=r*.61f+Vector3.up*.343f;
                    var c=Hue(j%2==0?0xffcf44:0xffbb31);
                    a.Tri(u,v,P(0,.515f,0),c);a.Quad(u,v,r,l,c);a.Beam(l,r,.032f,Cream);
                }
                a.Oval(0,.519f,0,.079f,.087f,.073f,0xbf752c);
                parasol=a.Make("小黄",root.transform,mat).transform;
            }
            if(parasol)parasol.gameObject.SetActive(open);
        }
    }
}
