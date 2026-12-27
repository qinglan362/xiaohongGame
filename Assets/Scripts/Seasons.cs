using UnityEngine;
using static UnityEngine.Mathf;
using static SameWay.Model;
namespace SameWay {
    internal sealed partial class Stroll {
        void Wheel(float x,float y,float z,float r,int col) {
            for(int i=0;i<14;i++) {
                float a=i*2*PI/14,b=(i+1)*2*PI/14;
                var p=P(x+Cos(a)*r,y+Sin(a)*r,z);
                m.Beam(p,P(x+Cos(b)*r,y+Sin(b)*r,z),.047f,col);
                if(i%2==0)m.Beam(P(x,y,z),p,.014f,0xcfd8d3,4);
            }
        }
        void Bike(float x,float z,int col) {
            Wheel(x-.473f,.373f,z,.331f,Dark);Wheel(x+.473f,.373f,z,.331f,Dark);
            var front=P(x+.416f,.87f,z);var seat=P(x-.177f,.796f,z);var pedal=P(x-.042f,.31f,z);
            m.Beam(P(x-.473f,.366f,z),seat,.063f,col);
            m.Beam(P(x-.473f,.366f,z),pedal,.067f,col);
            m.Beam(seat,pedal,.068f,col);m.Beam(seat,front,.073f,col);
            m.Beam(pedal,front,.077f,col);m.Beam(front,P(x+.473f,.376f,z),.066f,col);
            m.Beam(P(x+.356f,1.053f,z),front,.047f,Dark);
            m.Cube(x+.357f,1.081f,z,.076f,.089f,.474f,Dark);
            m.Oval(x-.17f,.85f,z,.154f,.061f,.131f,Wood);
            m.Cube(x+.669f,.897f,z,.278f,.263f,.297f,0xcc9854);
            Block(x,z,1.61f,.23f);
        }
        void Rain() {
            Path(0,-1.292f,18.991f,7.65f,0x9dbab5,0x8fa8a6);
            m.House(-3.333f,.017f,4.934f,9.681f,2.078f,4,0xf7ce8c,0xa14d3e);
            ground.Block(-3.332f,4.41f,9.589f,1.083f);
            m.Cube(-3.381f,2.637f,3.11f,9.488f,.215f,2.046f,Cream);
            m.Roof(-3.287f,2.758f,3.133f,9.86f,2.332f,.643f,Brick);
            for(int i=0;i<4;i++){
                float x=-7.62f+i*2.878f;
                m.Cube(x,1.374f,2.419f,.195f,2.731f,.189f,0xf2c47b);
                m.Cube(x,.324f,2.419f,.317f,.64f,.325f,0xa97552);
                Block(x,2.419f,.259f,.259f);
            }
            Stall(6.101f,2.96f,Teal,2,3.65f);
            Citizen(5.7f,3.93f,4);
            Tree(3.126f,3.103f,2.46f,0x498a5d);
            Bush(2.543f,1.868f,1.118f);
            for(int i=0;i<2;i++){
                float u=-7.867f+i*3.74f;
                m.Cube(u,.91f,-3.678f,.082f,1.86f,.092f,Dark);Block(u,-3.678f,.076f,.082f);
                Bike(-6.87f+1.83f*i,-3.54f,i==0?0xe66a44:0x377a7a);
            }
            m.Roof(-6.036f,1.862f,-3.791f,4.432f,1.296f,.447f,0x4b927c);
            Lamp(5.659f,-3.125f);Bench(4.321f,-3.69f);
            Tree(8.241f,-2.889f,2.256f);Tree(-8.345f,-1.25f,1.768f);
            Blossoms(1.18f,-5.272f,6.126f,0xd690b3,21);
            for(int i=0;i<9;i++){
                float x=Cos(i*8.685f)*5.88f,z=Sin(i*12.658f+23)*2.63f-.39f;
                m.Disc(x,.014f,z,.74f,.329f,0x8caeb5);
                m.Disc(x-.039f,.018f,z,.659f,.299f,0x9dcbd4);
                m.Disc(x+.22f,.022f,z-.084f,.212f,.034f,0xe4faf5,9);
            }
            Extra(4.19f,-3.62f,1.067f,"湿漉漉的长椅","昨天我们还在这里等公交。她把右边的位置拍了拍，像叫我坐下一样。");
            Extra(-.31f,-2.891f,.243f,"踩一脚水洼","她轻轻踩了一脚。我刚想躲，才看见她已经把伞往我这边挪了。");
        }
        void Track() {
            Pave(0,-1.731f,18.814f,4.394f,0xc35b4b);
            for(int i=0;i<=5;i++)Pave(0,-3.895f+i*.871f,18.719f,.034f,Cream,.014f);
            Pave(-4.648f,-1.715f,.114f,4.376f,Cream,.016f);
            for(int k=0;k<5;k++) {
                int c=k%2==0?Cream:0xe69862;
                Pave(-4.648f,-3.469f+k*.863f,.419f,.38f,c,.015f);
                Pave(-4.646f,-3.468f+k*.863f,.172f,.211f,Brick,.018f);
            }
            for(int i=0;i<4;i++) {
                float z=2.794f+i*.847f;
                m.Cube(.311f,.175f+i*.392f,z,13.299f,.394f,.88f,i%2==0?0xdca66d:0xf3c894);
                for(int j=0;j<13;j++) {
                    float x=-5.409f+j*.926f;
                    if(j>=5&&j<=7)continue;
                    m.Cube(x,.45f+.392f*i,z,.777f,.12f,.519f,(j/3+i)%2==0?0x6eaa9d:0xf4b14e);
                    m.Cube(x,.598f+.392f*i,z+.237f,.777f,.418f,.109f,(j/3+i)%2==0?0x549589:0xe69743);
                }
            }
            Block(.311f,4.09f,13.299f,3.324f);
            for(int s=-1;s<=1;s+=2){
                Tree(8.19f*s,1.771f,2.42f,0x6e9e4e);
                Lamp(s*7.1f,3.186f,3.521f);
                Tree(s*6.61f,5.46f,2.34f,0xd2a43c);
                Bush(s*6.21f,-4.974f,1.22f);Blossoms(s*5.421f,-5.247f,4.869f);
            }
            m.Tower(-2.072f,0,6.18f);
            Bottle(1.397f,.425f,2.717f,Teal);Bottle(1.695f,.428f,2.735f,0xffb347);
            m.Oval(5.661f,.279f,-3.659f,.272f,.27f,.27f,0xe37c31,14,7);
            m.Beam(P(5.66f,.016f,-3.659f),P(5.66f,.544f,-3.659f),.037f,Dark);
            Extra(5.66f,-3.659f,.629f,"偏离跑道的球","球滚到脚边。我没忍住踢了一脚，她给我的射门打了个六分。满分是一百。");
            Extra(1.647f,2.347f,1.21f,"两瓶水","两瓶水，瓶盖都拧松了。她说是怕我紧张，手上没力气。");
        }
        void Market() {
            Path(0,-.686f,19.08f,8.019f,0xc99574,0xa77866);
            for(int j=0;j<5;j++){
                var x=-6.574f+j*3.295f;
                Stall(x,3.069f,j%2==0?0xcc5445:0x318080,j==1?3:j==3?2:1);
                Citizen(x+.459f,4.028f,j+1);
            }
            for(int j=0;j<5;j++){
                float x=-8.418f+j*4.19f;
                m.Beam(P(x,0,1.35f),P(x,4.471f,1.35f),.092f,Wood);
                Block(x,1.35f,.089f,.089f,.152f);
                float u=x+.264f;
                m.Oval(u,3.191f,1.374f,.29f,.434f,.321f,0xfe7045,12,6);
                m.Cube(u,2.832f,1.369f,.224f,.086f,.23f,Butter);
                m.Beam(P(u,2.785f,1.367f),P(u,2.49f,1.362f),.033f,Butter);
                shades.Shade(u,.018f,1.231f,1.982f,1.322f,.36f,0xffc051);
                if(j<4)Garland(x+2.095f,1.36f,4.189f,4.19f,true);
            }
            for(int i=0;i<3;i++) {
                float x=-5.886f+i*5.99f;
                m.House(x,0,5.736f,5.631f,1.73f,4,0x9e6671,0x455775);
            }
            Lamp(-7.269f,-3.71f,2.639f);Lamp(6.783f,-3.271f,2.493f);
            Bench(-4.679f,-3.441f);Kitten(-4.668f,-3.318f,.608f);
            Citizen(-1.132f,1.447f,3,165);Citizen(5.911f,1.285f,5,137);
            Rail(0,-5.297f,17.682f,19,0x9e5a42);
            CameraStand(1.52f,-2.793f);
            Extra(-4.67f,-3.311f,1.448f,"夜市的老朋友","「不可以吃冰淇淋。」她蹲下来，认认真真地对着猫说。");
            Extra(-6.68f,2.201f,2.522f,"一袋橘子","我先把最甜的一瓣递给她，她也正要把最甜的那瓣递给我。");
        }
        void CameraStand(float x,float z) {
            for(int i=0;i<3;i++)m.Beam(P(x,.97f,z),P(x+Cos(i*PI*2/3)*.447f,0,z+Sin(i*PI*2/3)*.449f),.049f,Dark);
            m.Cube(x,1.107f,z,.51f,.331f,.234f,Dark);
            m.Beam(P(x,1.116f,z-.115f),P(x,1.116f,z-.226f),.247f,0x9db3af,12);
            m.Beam(P(x,1.118f,z-.228f),P(x,1.118f,z-.247f),.187f,Dark,12);
            m.Cube(x+.147f,1.301f,z,.087f,.061f,.118f,Brick);
            Block(x,z,.453f,.442f);
        }
        void Winter() {
            Path(0,.42f,18.909f,5.21f,0xc5d2e2,0xa1b4be);
            Pave(0,-4.051f,18.962f,3.423f,0x647489);
            for(int i=-5;i<=5;i++)Pave(i*1.73f,-4.24f,1.13f,.081f,0xffedc9,.013f);
            Bench(3.699f,1.876f,3.64f);
            m.Cube(3.71f,1.164f,2.627f,4.781f,2.311f,.12f,0x729799);
            Block(3.71f,2.617f,4.796f,.209f);
            m.Cube(3.711f,2.44f,2.121f,5.076f,.205f,1.93f,Teal);
            m.Cube(3.711f,2.574f,2.122f,5.213f,.123f,2.006f,0xf3f7fc);
            for(int j=0;j<3;j++)m.Cube(2.196f+1.482f*j,1.567f,2.54f,1.235f,1.119f,.078f,j==0?Cream:0x90acb4);
            for(int s=-1;s<=1;s+=2) {
                Tree(s*7.615f,3.241f,2.313f,0x648489);
                Tree(s*8.398f,.401f,1.703f,0x508373,true);
                m.Oval(s*6.212f,.069f,.246f,.997f,.217f,.584f,0xf4f8ff,10,4);
            }
            Lamp(.784f,.651f,2.745f);Lamp(-5.055f,.469f,2.51f);
            Tree(-4.15f,2.32f,2.34f,0x759998,true);
            Notice(-1.97f,2.704f,true);
            m.Cube(6.313f,1.081f,.076f,.085f,2.197f,.088f,Dark);
            m.Beam(P(6.318f,1.95f,.051f),P(6.318f,1.95f,-.064f),.718f,0xe86848,20);
            m.Beam(P(6.318f,1.95f,-.078f),P(6.318f,1.95f,-.107f),.586f,Cream,20);
            m.Cube(6.318f,1.95f,-.146f,.296f,.268f,.101f,Teal);
            Block(6.32f,.071f,.157f,.18f);
            var bus=new Model();
            bus.Cube(0,1.076f,0,5.717f,1.576f,1.57f,0xec9b50);
            bus.Cube(0,1.894f,0,5.843f,.152f,1.616f,Cream);
            for(int i=0;i<6;i++)bus.Cube((i-2.5f)*.926f,1.369f,-.811f,.789f,.699f,.097f,0xffdd8d);
            for(int s=-1;s<=1;s+=2)bus.Beam(P(s*1.783f,.36f,-.74f),P(s*1.783f,.36f,-.901f),.712f,Dark,12);
            Drift(bus,"末班车",-12,0,4.19f,5,.67f,4.3f);
            ground.Block(0,4.519f,21,2.087f,0);
            Extra(-2.06f,2.623f,2.566f,"校园展海报","海报的右下角有她的名字。旁边那条无障碍坡道，她画到凌晨三点。");
            Extra(6.264f,.126f,2.44f,"末班车时刻","还有十八分钟。够我好好听她把今天的事讲完。");
        }
    }
}
