using UnityEngine;
using static UnityEngine.Mathf;
using static SameWay.Model;
namespace SameWay {
    internal sealed partial class Stroll {
        void Coast() {
            Path(0,-1.83f,18.94f,2.713f,0xf5d6a1,0xe5b881);
            m.House(-5.92f,.015f,3.46f,4.076f,3.499f,3,0xf3aba1,0xcd644d,true);
            Block(-5.92f,3.46f,4.13f,3.557f);
            m.House(-2.329f,.015f,3.787f,2.766f,2.891f,3,0xffdf92,0x378c92);
            Block(-2.329f,3.787f,2.766f,2.897f);
            for(int i=0;i<3;i++) {
                m.Skirt(5.744f,i*1.059f,3.612f,.916f-i*.132f,.793f-i*.132f,1.067f,1,i%2==0?Cream:Brick,16);
            }
            m.Skirt(5.744f,3.19f,3.612f,.606f,.606f,.619f,1,0xffcc63,16);
            m.Roof(5.744f,3.899f,3.612f,1.568f,1.616f,.718f,Brick,true);
            Block(5.74f,3.613f,1.79f,1.79f);
            Rail(0,-5.46f,18.402f,16);
            for(int k=-4;k<=4;k++) {
                m.Oval(k*2.08f,-.202f,-6.27f,.793f,.484f,.471f,k%2==0?0xc59471:0xb2805b,8,4);
                m.Oval(k*2.042f+.681f,-.459f,-6.894f,.612f,.366f,.387f,0xb37b5b,7,4);
            }
            Lamp(-2.911f,-3.74f,2.297f);Bench(4.467f,-2.921f);Bike(-5.999f,.356f,Teal);
            Tree(2.422f,2.591f,2.378f,0x6dae60);Bush(3.538f,2.185f,1.229f);
            Blossoms(1.519f,.438f,3.764f,0xff9f82,15);
            Boat(1.58f,6.371f);Boat(-3.064f,-8.143f);
            Extra(-6.02f,.362f,1.29f,"临海路的单车","我学会骑单车了。等陈屿来，我要骑在前头，让他跟着我认路。");
            Extra(5.799f,3.372f,3.49f,"海边的灯塔","好想告诉他，船回来之前，岸上的灯就会先亮。");
        }
        void Post() {
            Path(0,-1.11f,18.983f,4.328f);
            m.House(4.979f,0,3.623f,6.657f,3.325f,4,0xffe2a8,0x287e71,true);
            Block(4.979f,3.623f,6.669f,3.355f);
            m.Garden(2.431f,0,1.532f,1.45f);
            Letterbox(4.87f,.34f);Lamp(6.129f,.32f);Bike(7.31f,.31f,0xb6583a);
            for(int k=0;k<4;k++)Tree(-7.539f+2.045f*k,3.111f,2.214f+.344f*Sin(k*4),k%2==0?0x74a047:0x518752);
            Bench(-4.168f,1.32f);Kitten(-3.881f,1.221f,.607f);
            Bench(.369f,-3.626f);Direction(-1.26f,-3.72f);
            Bush(-5.667f,-4.378f);Bush(5.576f,-4.245f);
            Rail(0,-5.626f,18.178f,15);
            Blossoms(-4.831f,-5.173f,6.27f);Blossoms(3.921f,-5.131f,5.18f);
            Extra(-3.83f,1.171f,1.529f,"一个空座","猫只占着半边长椅。你是不是也替她留了座？");
            Extra(.423f,-3.586f,1.124f,"一小片树影","等一禾回来，应该还是坐在这里，什么话都不说也不尴尬。");
        }
        void Sunflower(float x,float z,float height=1) {
            m.Beam(P(x,.026f,z),P(x,height,z),.059f,Jade);
            m.Oval(x+.118f,height*.47f,z,.214f,.087f,.136f,0x74a64a);
            m.Oval(x-.14f,height*.647f,z,.227f,.11f,.112f,0x518b53);
            for(int j=0;j<8;j++)m.Oval(x+.197f*Cos(j*PI/4),height+.197f*Sin(j*PI/4),z,.102f,.119f,.082f,Butter,6,3);
            m.Oval(x,height,z-.063f,.151f,.168f,.124f,0x9d5d32);
        }
        void Lawn() {
            Pave(-.613f,-.27f,18.136f,2.117f,0xd2d981);
            Pave(.11f,-.279f,2.112f,10.97f,0xe5da89,.009f);
            m.Tower(.144f,.026f,4.682f);
            Block(.144f,4.677f,1.68f,1.653f);
            for(int s=-1;s<=1;s+=2) {
                m.House(s*4.246f,0,4.456f,6.746f,1.924f,3,0xf4c89c,Brick);
                Block(s*4.246f,4.456f,6.741f,1.924f);
                Tree(s*7.216f,1.871f,2.412f);
                Lamp(s*2.265f,2.684f);
                for(int k=0;k<7;k++)Sunflower(s*(2.54f+.829f*k),-4.681f+.176f*Cos(k*11),.755f+.196f*Sin(17*k));
                Blossoms(s*5.313f,-4.942f,5.751f,0xfffbdf,18);
                for(int k=0;k<3;k++)Citizen(s*(2.93f+.828f*k),2.589f+.338f*(k%2),k+2+2*s,k*20-21);
                Garland(s*4.43f,3.461f,6.424f,3.347f);
            }
            Bench(-4.07f,1.12f);
            m.Cube(-4.046f,.628f,1.079f,.678f,.127f,.479f,Teal);
            m.Cube(-4.046f,.706f,1.079f,.338f,.044f,.215f,Cream);
            CameraStand(.66f,-2.966f);
            Kitten(5.874f,-2.668f,.032f);
            Extra(5.868f,-2.67f,.914f,"编外毕业生","这位同学逃了四年的课，今天倒是来得比我们都早。");
            Extra(-2.988f,-4.391f,1.121f,"留一朵向日葵","我想把最小的那朵晒干，夹在毕业证里。她说，好呀，合上就算一张合照。");
        }
        void Wedding() {
            Pave(0,-.26f,2.779f,10.78f,0xf5ca98);
            Pave(0,-.26f,2.54f,10.78f,0xfff2d2,.009f);
            Rail(0,4.81f,18.779f,18);
            for(int s=-1;s<=1;s+=2) {
                for(int row=0;row<3;row++)for(int j=0;j<3;j++)Seat((2.63f+j*1.398f)*s,-3.926f+1.59f*row,-1);
                Tree(7.616f*s,2.88f,2.781f,0x77ab5a);
                Lamp(s*6.596f,-2.158f,2.132f);
                Garland(s*5.206f,3.536f,5.11f,3.81f,true);
                Citizen(s*5.89f,1.962f,1+s,s*44);
                Citizen(s*4.733f,2.59f,3+s,s*39);
                Blossoms(s*5.586f,.226f,6.169f,0xff9e91,26);
                for(int j=0;j<7;j++)Blossoms(s*1.682f,j*1.184f-4.192f,.438f,0xffb3a8,5);
                m.Cube(s*2.13f,1.227f,3.411f,.118f,2.472f,.132f,0xb57948);
                Block(s*2.13f,3.411f,.19f,.224f);
                Pot(s*2.14f,3.401f,.017f,1.49f,Cream);
            }
            for(int i=0;i<30;i++) {
                float angle=i*PI/29,x=2.139f*Cos(angle),y=2.246f+1.958f*Sin(angle);
                m.Oval(x,y,3.418f,.268f,.267f,.22f,i%2==0?0x709b51:0x508a58,7,4);
                m.Oval(x+.056f,y+.031f,3.246f,.17f,.193f,.169f,i%4==0?0xff9e87:Cream,8,4);
                m.Oval(x+.039f,y+.017f,3.102f,.083f,.089f,.082f,Butter,6,3);
            }
            for(int i=0;i<55;i++)m.Disc(Sin(i*74)*1.099f,.02f,i*.16f-5.076f,.043f,.062f,i%2==0?0xe9a49c:Butter,6);
            Table(3.114f,2.149f,1.124f,.973f);
            m.Cube(3.059f,1.143f,2.14f,.376f,.246f,.343f,Brick);
            m.Cube(3.059f,1.277f,2.14f,.389f,.064f,.36f,Butter);
            Boat(-3.651f,7.23f);Boat(5.624f,8.22f);
            Extra(-4.057f,-2.249f,1.241f,"一张座位卡","林妈妈的名字后面有个铅笔画的小太阳。这个画法我认得。");
            Extra(-2.2f,3.321f,1.737f,"多出来的一枝花","花店老板多送了一枝。他说留给你们明天早上看。");
        }
        void Sunday() {
            Path(0,-.776f,18.862f,4.174f,0xf0c595,0xd2a07d);
            Stall(-4.416f,3.072f,Brick,1,3.489f);Stall(-.76f,3.094f,Teal,3,3.43f);
            Citizen(-4.21f,4.024f,2);Citizen(-.73f,4.046f,1);
            m.House(5.656f,0,3.982f,4.383f,2.661f,3,0xffdfa9,0xce5840);
            Block(5.656f,3.982f,4.38f,2.631f);
            Tree(2.58f,3.014f,1.876f,0xe6ac52);Tree(-7.488f,2.54f,2.434f);
            Direction(1.15f,-.956f);
            Bench(-2.21f,-3.661f);Bike(-6.298f,-3.495f,Teal);
            Rail(.025f,-5.112f,17.587f,18);
            Lamp(6.786f,-3.19f);Lamp(-4.413f,-3.438f);
            Blossoms(3.65f,-4.488f,4.71f);Blossoms(-5.271f,-4.651f,3.626f);
            Kitten(-2.648f,-3.729f,.567f);
            Extra(-2.679f,-3.711f,1.499f,"一声熟悉的喵","它还是只肯让一禾摸肚子。我已经努力了快八年了。");
            Extra(-6.267f,-3.411f,1.32f,"旧单车","车铃生锈了。叮的一声，我又听见那年九月，南门口有人喊我同学。");
        }
    }
}
