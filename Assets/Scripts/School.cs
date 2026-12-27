using UnityEngine;
using static UnityEngine.Mathf;
using static SameWay.Model;
namespace SameWay {
    internal sealed partial class Stroll {
        void Notice(float x,float z,bool calendar=false) {
            m.Cube(x,1.397f,z,2.469f,1.625f,.139f,Wood);
            m.Cube(x,1.397f,z-.083f,2.231f,1.421f,.049f,0xf9edc7);
            foreach(int s in new[]{-1,1})m.Cube(x+s*1.04f,.713f,z+.075f,.117f,1.438f,.135f,Wood);
            m.Roof(x,2.182f,z,2.78f,.789f,.268f,Teal);
            if(calendar){
                for(int i=0;i<4;i++)m.Cube(x-.77f+i*.5f,1.35f,z-.135f,.415f,.924f,.038f,i%2==0?0xaec4cf:0xe3b783);
            }else{
                m.Cube(x,1.42f,z-.111f,2.034f,.282f,.047f,0x67cace);
                for(int j=-1;j<=1;j+=2) {
                    m.Cube(x+.58f*j,1.45f,z-.14f,.114f,.985f,.042f,0xe8c779);
                    for(int i=0;i<4;i++)m.Cube(x-.764f+.498f*i,1.42f+j*.445f,z-.151f,.343f,.222f,.054f,i%2==0?0x91bc71:0xe08c53);
                }
                m.Oval(x+.32f,1.776f,z-.216f,.124f,.124f,.054f,Brick);
            }
            Block(x,z,2.5f,.35f);
        }
        void Direction(float x,float z) {
            m.Cube(x,.894f,z,.102f,1.764f,.101f,Wood);
            for(int i=0;i<2;i++){
                int s=i==0?1:-1,c=i==0?Teal:Brick;
                float y=1.277f+i*.385f;
                m.Cube(x,y,z-.051f,.917f,.27f,.104f,c);
                m.Tri(P(x+.454f*s,y+.205f,z-.108f),P(x+.716f*s,y,z-.108f),P(x+.454f*s,y-.205f,z-.108f),Hue(c));
                m.Cube(x,y,z-.107f,.396f,.04f,.015f,Cream);
                m.Beam(P(x+.075f*s,y+.112f,z-.107f),P(x+.211f*s,y,z-.107f),.052f,Cream);
                m.Beam(P(x+.075f*s,y-.112f,z-.107f),P(x+.211f*s,y,z-.107f),.052f,Cream);
            }
            Block(x,z,.199f,.193f);
        }
        void Gate() {
            Path(0,-.607f,18.98f,3.216f);
            Path(.259f,2.803f,4.84f,3.544f);
            Pave(-.23f,-3.9f,4.744f,3.52f,0xe6ce98);
            const float z=4.215f;
            for(int sign=-1;sign<=1;sign+=2) {
                float x=2.459f*sign+.25f;
                m.Cube(x,1.52f,z,.702f,3.04f,.783f,0xf5d29a);
                m.Cube(x,.46f,z,.953f,.883f,.929f,0xd7a778);
                m.Cube(x,2.914f,z,.927f,.223f,1.153f,Cream);
                m.Cube(x,1.787f,z-.447f,.338f,1.619f,.133f,Teal);
                m.Cube(x+sign*3.66f,.519f,z,7.2f,1.038f,.49f,0xf2cd93);
                m.Cube(x+sign*3.66f,1.066f,z,7.25f,.148f,.571f,Cream);
                m.Roof(x,3.092f,z,1.265f,1.329f,.509f,Brick,true);
                m.Lamp(x,3.659f,z,.626f);
                m.Beam(P(x+sign*.25f,3.192f,z),P(x+sign*.25f,4.892f,z),.048f,Wood);
                m.Tri(P(x+sign*.25f,4.89f,z),P(x+sign*1.09f,4.617f,z),P(x+sign*.25f,4.268f,z),Hue(sign==1?Teal:Brick));
                Block(x,z,.94f,.881f);
                Tree(7.991f*sign,3.81f,2.59f,sign==1?0xe6b147:0x6ba050);
                Lamp(7.95f*sign,-2.597f,2.216f);
                Tree(8.27f*sign,-4.92f,1.79f,0x8db259);
                Bush(6.39f*sign,-4.84f,1.42f);
                Blossoms(sign*4.984f,-5.151f,4.93f,0xfff6c8,19);
                Rail(5.804f*sign,-5.617f,6.61f,9);
            }
            m.Cube(.25f,2.879f,z,4.796f,.642f,.47f,0xf6d59d);
            m.Roof(.25f,3.242f,z,5.349f,.913f,.44f,Brick);
            m.Cube(.25f,2.918f,z-.28f,3.15f,.688f,.143f,0x286662);
            Garland(-5.28f,3.29f,5.27f,3.15f);
            Garland(5.51f,3.43f,5.23f,3.29f);
            Stall(-5.31f,2.48f,Brick);
            Citizen(-5.062f,3.647f,2,11);
            Citizen(-6.069f,1.26f,3,147);
            Citizen(-3.897f,1.206f,4,193);
            Tree(-3.034f,3.068f,1.543f);
            m.Garden(3.608f,.035f,2.68f,1.52f);Block(3.608f,2.68f,1.46f,.35f);
            Notice(5.85f,2.39f);
            Direction(-2.97f,.94f);
            Bench(4.44f,-3.076f);
            Pot(5.926f,-2.97f,.014f,1.31f,Teal);
            Blossoms(-4.661f,-3.263f,3.56f,0xff9c72,16);
            Kitten(-5.421f,-2.917f);
            Extra(-5.421f,-2.917f,.923f,"摸摸橘猫","它用尾巴扫了一下我的鞋带。第一次见面，就知道我不会系。");
            Extra(-5.31f,2.201f,2.651f,"迎新摊位","学姐递来两把一样的纸扇。我说还没有室友。她说，给旁边那位呀。");
            Baggage();
        }
        void Crossing() {
            ground.Limit(-7.82f,-4.308f,15.64f,8.25f);
            Island(0,-3.741f,18.39f,4.42f,0xbfd981);
            Island(0,3.701f,18.39f,4.37f,0xadcf77);
            Pave(0,-3.03f,18.24f,1.91f);
            Pave(0,2.759f,18.24f,1.944f);
            ground.Block(0,0,5.555f,3.658f,0);
            for(int j=-1;j<=1;j+=2) {
                ground.Block(j*6.85f,0,4.577f,3.65f,0);
                float x=j*3.65f;
                for(int k=0;k<18;k++){
                    float a=k/18f*3.094f-1.547f,b=a+3.094f/18;
                    float y=.431f*Cos(a*PI/3.08f),yy=.431f*Cos(b*PI/3.08f);
                    m.Quad(P(x-1.217f,y,a),P(x+1.217f,y,a),P(x+1.217f,yy,b),P(x-1.217f,yy,b),Hue(k%2==0?0xffe0b0:0xf5d49f));
                    for(int s=-1;s<=1;s+=2) {
                        float u=x+1.18f*s;
                        m.Quad(P(u,y,a),P(u,yy,b),P(u,yy-.276f,b),P(u,y-.276f,a),Hue(0xcb9971));
                        m.Beam(P(u,y+.436f,a),P(u,yy+.436f,b),.094f,Cream);
                        if(k%2==0)m.Cube(u,y+.188f,a,.084f,.475f,.089f,Cream);
                    }
                }
                Tree(j*7.45f,2.29f,1.6f);
                Lamp(j*2.34f,1.978f,1.8f);Lamp(j*2.34f,-1.984f,1.8f);
                Rail(j*6.929f,1.724f,3.91f,7);Rail(j*6.929f,-1.724f,3.91f,7);
                Blossoms(j*5.7f,-4.65f,4.18f,0xf99a79);
                Bench(j*2.344f,-4.45f);
            }
            for(int i=0;i<4;i++)Tree(5.26f+i*.96f,-1.947f,1.28f+i*.126f,0x6aa453,true);
            m.Tower(.163f,.031f,5.04f);
            m.House(-3.41f,0,4.92f,4.85f,1.816f,3,0xf3c997,Brick);
            m.House(3.607f,0,4.872f,4.986f,1.826f,3,0xffe9be,0xd67750);
            Stall(.15f,4.11f,Teal,0,2.33f);
            Kitten(branch==0?-3.65f:3.65f,.28f,.481f,1.14f);
            Duck(-1.12f,-.568f);Duck(.16f,-.39f,.68f);Boat(-6.273f,-.318f);
            Baggage();
            Extra(-2.34f,-1.991f,2.01f,"一盏路灯","灯杆上贴了张招新启事。最下面有人拿铅笔补了一行，欢迎路痴。");
            Extra(2.22f,-4.4f,1,"桥头长椅","一禾把行李箱转了半圈，给我腾出座位。我们各喝了半瓶水。");
        }
    }
}
