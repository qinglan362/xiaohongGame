using UnityEngine;
using static UnityEngine.Mathf;
using static SameWay.Model;

namespace SameWay {
    internal sealed partial class Stroll {
        void RoomShell() {
            ground.Limit(-7.722f,-4.344f,15.444f,8.325f);
            Island(0,-.272f,16.916f,10.987f,0x9d6946);
            for(int j=0;j<22;j++) {
                float z=-5.425f+.47f*j;
                for(int k=0;k<6;k++) {
                    float u=Max(-8.44f,-9.88f+k*3.25f+(j%2)*1.25f);
                    float r=Min(8.44f,-9.88f+(k+1)*3.25f+(j%2)*1.25f);
                    if(r-u>.06f)m.Cube((u+r)*.5f,-.017f,z,r-u-.021f,.043f,.454f,zone==7?0xdbaa75:0xebb983,.951f+.054f*Cos(k*26+j*15));
                }
            }
            m.Cube(0,1.869f,4.649f,17.08f,3.8f,.35f,zone==1?0xf9ddac:zone==7?0xcbe1c1:0xfbe1b2);
            m.Cube(0,.452f,4.408f,16.94f,.913f,.132f,zone==7?Teal:Wood);
            m.Cube(0,.937f,4.387f,16.95f,.109f,.185f,Cream);
            m.Cube(0,3.835f,4.628f,17.295f,.185f,.479f,0xaf6843);
            for(int i=-1;i<=1;i+=2) {
                m.Cube(8.35f*i,.648f,-.569f,.296f,1.326f,10.279f,0xf6d9a9);
                m.Cube(8.35f*i,1.351f,-.569f,.399f,.089f,10.279f,0xb7744c);
                m.Cube(8.351f*i,1.927f,4.388f,.296f,3.854f,.391f,Wood);
                m.Cube(8.339f*i,-.395f,-.655f,.335f,.466f,10.16f,0xc98b50);
                Pot(i*7.53f,3.55f,0,1.498f);
            }
            m.Cube(0,-.242f,-5.84f,17.06f,.543f,.186f,0xab6746);
            m.Cube(0,.034f,-5.64f,17.091f,.131f,.219f,0xffdfa4);
            for(int j=0;j<3;j++) {
                var x=4.45f+-1.654f*j;
                m.Quad(P(x-.16f,.018f,3.92f),P(x+1.39f,.018f,3.92f),P(x+3.48f,.018f,-2.87f),P(x+1.92f,.018f,-2.87f),Hue(0xf3cd89));
            }
            for(int j=-2;j<=2;j++){
                float x=j*2.65f;
                float h=3.12f+Sin(j*23)*.346f;
                m.Beam(P(x,h,3.6f),P(x,3.819f,3.6f),.027f,Dark);
                m.Skirt(x,h-.15f,3.6f,.258f,.08f,.221f,1,zone==7?Brick:Teal,12);
                m.Oval(x,h-.199f,3.6f,.111f,.094f,.12f,0xfff0a4);
            }
        }
        void Window(float x,float width,bool curtains) {
            float z=4.293f;
            m.Cube(x,2.224f,z,width,2.42f,.12f,0xb77643);
            m.Cube(x,2.223f,z-.076f,width-.185f,2.237f,.049f,zone==7?0x98bcc0:0x85cfde);
            for(int i=0;i<9;i++) {
                float u=x+(i-4)*(width-.54f)/8;
                m.Oval(u,1.525f+.207f*Sin(i*7),z-.117f,.323f,.344f,.025f,i%2==0?0x91b96d:0xbac86b);
            }
            int parts=CeilToInt(width/1.319f);
            for(int i=0;i<=parts;i++)m.Cube(x-width*.5f+width*i/parts,2.243f,z-.164f,.074f,2.375f,.094f,Cream);
            m.Cube(x,2.761f,z-.169f,width,.088f,.079f,Cream);
            m.Cube(x,1.104f,z-.197f,width+.292f,.153f,.395f,0xfff4d9);
            if(curtains) for(int side=-1;side<=1;side+=2)for(int i=0;i<4;i++) {
                float u=x+side*(width*.5f-i*.135f);
                m.Cube(u,2.205f,z-.21f-.057f*(i%2),.157f,2.714f,.143f,i%2==0?0xe9885f:0xffab74);
            }
        }
        void Shelf(float x,float z,float width,int count) {
            int[] spines={0xc15339,0x327f79,0xe6ae55,0x93be9c,0x495e78,0xf8e4b9,0xcc784f};
            float h=count*.567f+.231f;
            m.Cube(x,h*.5f,z+.261f,width,h,.12f,0x824d3b);
            foreach(int s in new[]{-1,1})m.Cube(x+s*width*.49f,h*.5f,z,.127f,h,.719f,0xb66940);
            for(int i=0;i<=count;i++) {
                float y=.152f+i*.563f;
                m.Cube(x,y,z,width,.096f,.73f,0xce8050);
                if(i==count)break;
                int num=FloorToInt((width-.21f)/.154f);
                for(int j=0;j<num;j++) {
                    float u=x+(j-(num-1)*.5f)*.154f,high=.422f+.053f*Cos(j*47+i*7);
                    m.Cube(u,y+.05f+high*.5f,z,.133f,high,.567f,spines[(i*71+j*17+j/3)%7]);
                    m.Cube(u,y+.147f,z-.288f,.109f,.044f,.024f,0xf7d799);
                }
            }
            Block(x,z,width,.71f);
        }
        void Seat(float x,float z,float rot=1) {
            var c=zone==7?Teal:0xd38a47;
            for(int s=-1;s<=1;s+=2) {
                m.Cube(x+.287f*s,.269f,z-.241f,.072f,.529f,.078f,Wood);
                m.Cube(x+.287f*s,.269f,z+.241f,.072f,.529f,.078f,Wood);
                m.Cube(x+.287f*s,.795f,z+rot*.25f,.071f,.595f,.076f,Wood);
            }
            m.Cube(x,.521f,z,.751f,.081f,.69f,c);
            m.Cube(x,.971f,z+.25f*rot,.687f,.254f,.087f,c);
            Block(x,z,.629f,.579f,.184f);
        }
        void Table(float x,float z,float w,float d,bool books=false) {
            foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
                m.Cube(x+i*(w*.5f-.14f),.454f,z+j*(d*.5f-.153f),.13f,.93f,.125f,Wood);
            m.Cube(x,.91f,z,w,.158f,d,0xda8b54);
            m.Cube(x,.997f,z,w-.015f,.029f,d-.02f,0xf2bd77);
            Block(x,z,w,d);
            if(books){
                for(int j=0;j<4;j++)m.Cube(x-.933f,1.069f+.091f*j,z-.021f,.431f,.089f,.537f,j%2==0?Teal:Brick);
                m.Cube(x+.216f,1.028f,z,.946f,.038f,.646f,Cream);
                m.Cube(x+.156f,1.057f,z,.482f,.043f,.593f,0xfaf3d8);
                m.Cube(x+.557f,1.081f,z-.142f,.038f,.047f,.358f,0x3e6665);
                float u=x+w*.35f;
                m.Skirt(u,1.031f,z+.286f,.186f,.126f,.085f,1,Teal);
                m.Beam(P(u,1.03f,z+.286f),P(u,1.562f,z+.286f),.039f,0xae7841);
                m.Oval(u,1.647f,z+.274f,.338f,.152f,.196f,Teal);
                m.Oval(u,1.592f,z+.255f,.326f,.057f,.169f,0xffe8a0);
            }
        }
        void Rug(float x,float z,float w,float h) {
            Pave(x,z,w,h,Teal,.024f);
            Pave(x,z,w-.185f,h-.184f,0xffd08c,.027f);
            Pave(x,z,w-.29f,h-.29f,0x429284,.031f);
            for(int i=-3;i<=3;i++)m.Disc(x+i*w*.109f,.034f,z,.085f,.086f,0xf9e1a7,4);
        }
        void Library() {
            Window(4.054f,6.034f,false);
            Shelf(-5.429f,3.93f,3.241f,5);Shelf(-1.808f,3.93f,3.74f,5);
            Shelf(-6.28f,.47f,2.698f,3);
            Shelf(5.69f,-3.8f,3.253f,2);
            Table(-2.181f,-1.568f,3.144f,1.211f,true);
            Table(2.086f,1.26f,2.268f,1.389f,true);
            Seat(-2.179f,-.44f);Seat(-3.084f,-2.611f,-1);
            Seat(1.77f,2.445f);Seat(1.472f,.231f,-1);
            Kitten(6.31f,3.069f,.786f);
            m.Cube(6.316f,.381f,3.083f,1.148f,.714f,1.009f,0xcc8850);
            m.Cube(6.316f,.73f,3.083f,1.199f,.119f,1.036f,0xffd69e);
            Block(6.316f,3.083f,1.147f,.97f);
            Pot(4.73f,3.38f);
            Pot(-6.811f,-3.835f,0,1.163f,Teal);
            Extra(-5.382f,3.636f,2.976f,"借阅卡","《住宅设计》被同一个人借走了四次。最后一栏，她在名字旁画了扇门。");
            Extra(5.78f,-3.81f,1.56f,"夹在书里的花","花已经压得很平。翻过去，是两个很小的铅笔字，等你。");
        }
        void Bowl(float x,float z) {
            m.Skirt(x,1.022f,z,.156f,.316f,.201f,1,Cream);
            m.Disc(x,1.229f,z,.26f,.26f,0xbb7237);
            for(int i=-1;i<=1;i++)m.Oval(x+.091f*i,1.231f,z+.052f,.064f,.038f,.077f,0x76a053,7,4);
            for(int i=0;i<2;i++)m.Beam(P(x-.261f,1.255f,z-.103f-i*.048f),P(x+.448f,1.267f,z+.058f-i*.048f),.025f,Wood);
            for(int i=0;i<2;i++){var a=new Model();a.Oval(0,0,0,.111f,.124f,.107f,Cream,7,4);Drift(a,"热气",x,1.232f,z,4,.54f,.69f);}
        }
        void Cafe() {
            Window(3.379f,5.838f,true);Window(-1.49f,1.881f,false);
            for(int s=-1;s<=1;s+=2) {
                Table(s*4.846f,-2.942f,2.49f,1.267f);
                Seat(s*5.41f,-1.872f);Seat(s*4.161f,-4.024f,-1);
                Bowl(s*5.126f,-2.89f);
                Bottle(s*4.076f,1.045f,-2.859f,0xed9f36);
            }
            Table(2.349f,1.199f,2.232f,1.332f);
            Bowl(1.684f,1.381f);Bowl(2.963f,1.211f);
            m.Cube(2.683f,1.049f,.801f,.392f,.043f,.209f,Dark);
            Seat(2.669f,2.307f);Seat(1.926f,.174f,-1);
            m.Cube(-4.382f,2.193f,4.203f,1.827f,1.881f,.201f,Cream);
            m.Cube(-4.382f,2.935f,4.074f,1.842f,.402f,.094f,Brick);
            for(int x=0;x<6;x++)for(int y=0;y<4;y++)
                m.Cube(-4.983f+x*.239f,2.51f-y*.315f,4.084f,.127f,.16f,.078f,x==5?Brick:Teal);
            m.Cube(-6.63f,.638f,2.024f,2.614f,1.23f,1.194f,0xb06e49);
            m.Cube(-6.63f,1.295f,2.02f,2.71f,.157f,1.244f,Sand);
            for(int i=0;i<5;i++)Bottle(-7.524f+.308f*i,1.399f,2.14f,0xe69237);
            Block(-6.63f,2.024f,2.615f,1.194f);Pot(-6.998f,.322f);
            Extra(-6.67f,1.44f,1.98f,"柜台的零钱","老板娘还记得我们。她把找回的两块钱换成了两颗橘子糖。");
            Extra(5.073f,-2.91f,1.423f,"隔壁桌的面","好香。等你把事情想明白了，我再陪你来加一碗。");
        }
        void Box(float x,float z,float y,float s=1,bool stacked=false) {
            m.Cube(x,y+.379f*s,z,.979f*s,.74f*s,.874f*s,0xd79c61);
            m.Cube(x,y+.753f*s,z,.16f*s,.024f,.874f*s,0xffcf87);
            m.Cube(x,y+.603f*s,z-.439f*s,.16f*s,.319f*s,.016f,0xffce85);
            m.Cube(x+.198f*s,y+.275f*s,z-.444f*s,.368f*s,.213f*s,.02f,Cream);
            if(!stacked)Block(x,z,.979f*s,.874f*s);
        }
        void Home() {
            Window(2.279f,6.38f,true);
            Rug(1.077f,-1.025f,7.956f,4.216f);
            Shelf(-4.87f,3.89f,3.54f,4);
            m.Cube(-4.79f,.433f,2.821f,.611f,.83f,.594f,0xffde9c);
            m.Oval(-4.79f,.94f,2.821f,.341f,.22f,.287f,Cream);
            Block(-4.79f,2.821f,.582f,.597f);
            for(int i=0;i<3;i++) {
                float x=-.28f+1.087f*i;
                m.Cube(x,.381f,1.872f,1.07f,.692f,1.142f,0x81bd9c);
                m.Cube(x,.826f,2.34f,1.073f,.94f,.268f,0x6ca78e);
                if(i!=1)m.Oval(x,.935f,1.992f,.376f,.319f,.196f,i==0?Butter:Cream);
            }
            Block(.796f,1.967f,3.296f,1.091f);
            Table(3.432f,-.424f,2.401f,1.221f);
            m.House(3.44f,1.026f,-.421f,.907f,.734f,1,Cream,Brick);
            Box(-2.116f,.8f,.018f,1.235f);Box(-3.452f,.819f,0);
            Box(-3.453f,.819f,.754f,.81f,true);Box(6.338f,-2.899f,0,1.151f);
            Box(6.31f,-1.78f,.018f,.89f);Kitten(6.384f,-2.907f,.884f);
            Pot(-7.029f,-2.309f,.018f,1.63f,Teal);
            Pot(5.906f,2.588f,.022f,2.1f);Lamp(-1.348f,2.604f);
            Extra(6.372f,-2.916f,1.741f,"纸箱里的猫","新家的第一位房客，用一声呼噜交了押金。");
            Extra(-.271f,1.814f,1.43f,"鹅黄的靠垫","试坐沙发的时候，一禾睡着了。我坐得腿都麻了，也没舍得挪。");
        }
    }
}
