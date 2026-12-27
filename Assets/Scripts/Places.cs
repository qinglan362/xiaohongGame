using UnityEngine;

namespace SameWay {
    internal sealed partial class Stroll {
        internal sealed class Stop {
            public readonly string Action,Line;
            public readonly Vector2 At;
            public Vector2 Stand;
            public readonly float Height,Range;
            public readonly int Index;
            public bool Side=>Index>=0;
            public Stop(string action,float x,float z,float y=1.4f,string text="",int side=-1,float range=1.51f) {
                Action=action;At=Stand=new Vector2(x,z);Height=y;Index=side;Line=text;Range=range;
            }
        }
        internal static readonly string[] Places={
            "南门迎新处","图书馆二楼","三教连廊","操场西看台","南门夜市","末班车站","临海路","桥头面馆","钟楼草坪","新家的客厅","南门外的河岸","落日步道","钟楼桥","栖湾邮局"
        };
        public static int Section(int c,int l)=>c==0&&l>=13?12:c==6&&l>=10?13:c;
        public static bool CloseUp(int c,int l) {
            switch(c) {
                case 0:return l>=3&&l<=5 || l==14||l>=22;
                case 1:return l==2||l==3||l==7||l==8||l>=20;
                case 2:return l==3||l==4||l>=16;
                case 3:return l==5||l==6||l==7||l>=16&&l<=20;
                case 4:return l==1||l==2||l==3||l==9||l==10||l==11||l>=18;
                case 5:return l>=5&&l<=9 || l==17 || l>=22;
                case 6:return l==2||l==3||l>=14;
                case 7:return l>=7&&l<=10||l>=20;
                case 8:return l==3||l==4||l>=12;
                case 9:return l==2||l==3||l>=9&&l<=13||l>=17;
                case 10:return l>=4&&l<=6||l>=12&&l<=14||l>=17;
                case 11:return l==2||l==3||l>=10;
            }
            return false;
        }
        public static Stop Task(int c,int l,int[] flags) {
            switch(c) {
                case 0:
                    if(l==0)return new Stop("和她打个招呼",1.45f,-.36f,2.03f,"同学，等一下！");
                    if(l==12)return new Stop("一起看校园地图",5.85f,2.39f,2.33f,"钟楼在哪边呢？");
                    if(l==13)return flags[0]==0?new Stop("找桥上的橘猫",-3.65f,.28f,.91f,"等一下，小橘！", -1,1.12f):
                        new Stop("沿着树荫过桥",3.65f,.28f,.91f,"它也要去钟楼吗？",-1,1.12f);
                    if(l==20)return new Stop("去钟楼领校园卡",.15f,3.46f,1.43f);
                    break;
                case 1:
                    if(l==0)return new Stop("去靠窗的座位",3.56f,1.16f,2,"这儿，给你留了座。");
                    if(l==6)return new Stop("去窗边看看橘猫",6.31f,3.07f,1.51f,"又来蹭课啦？");
                    if(l==13)return new Stop("帮她补完图纸",-2.18f,-1.56f,1.17f);
                    break;
                case 2:
                    if(l==0)return new Stop("去连廊下避雨",-2.68f,1.39f,2,"陈屿！这边！");
                    if(l==9)return new Stop("走到同一把伞下",1.46f,-.64f,1.76f);
                    if(l==15)return flags[4]==0?new Stop("一起去买热牛奶",6.01f,2.09f,1.65f):new Stop("去车棚下听雨",-5.79f,-2.79f,1.76f);
                    break;
                case 3:
                    if(l==0)return new Stop("带着录音笔去找她",4.52f,.95f,2.05f,"你今天也下课这么晚？");
                    if(l==8)return new Stop("坐到看台边听录音",.35f,2.22f,1.02f);
                    if(l==15)return new Stop("陪她走到起跑线",-4.65f,-2.64f,.24f,"那段录音，叫什么？");
                    break;
                case 4:
                    if(l==0)return new Stop("一起去逛夜市",-3.2f,2.35f,1.76f,"闻到炒粉的香味了。");
                    if(l==5)return new Stop("买两瓶橘子汽水",4.9f,2.33f,1.54f);
                    if(l==8)return new Stop("在灯笼下拍张合照",1.52f,-2.79f,1.42f,"手机架好了！");
                    break;
                case 5:
                    if(l==0)return new Stop("查看手机里的消息",-3.31f,-1.63f,1.04f);
                    if(l==3)return new Stop("找到等车的一禾",4.13f,1.08f,2.05f);
                    if(l==10)return new Stop("坐到她身边",2.62f,1.85f,1.05f);
                    break;
                case 6:
                    if(l==0)return new Stop("替一禾去海边打电话",4.61f,-1.7f,1.09f,"今天，换你走一禾的路。");
                    if(l==7)return new Stop("听听防波堤上的风",-2.9f,-2.83f,1.12f);
                    if(l==11)return new Stop("替陈屿寄出明信片",4.87f,.34f,1.94f);
                    break;
                case 7:
                    if(l==0)return new Stop("找到面馆里的她",3.75f,1.3f,2.08f,"两碗面，不要香菜。");
                    if(l==13)return new Stop("去翻墙边的日历",-4.42f,3.86f,2.26f);
                    if(l==20)return new Stop("回到桌边回复邮件",2.72f,.8f,1.26f);
                    break;
                case 8:
                    if(l==0)return new Stop("去草坪找一禾",3.13f,.28f,2,"帽穗又歪了，过来。");
                    if(l==6)return new Stop("打开长椅上的相册",-4.04f,1.04f,1.08f);
                    if(l==11)return new Stop("到镜头前站好",.66f,-2.96f,1.21f);
                    break;
                case 9:
                    if(l==0)return new Stop("一起打开搬家纸箱",-2.13f,.8f,1.28f,"这个箱子上画了只猫。");
                    if(l==5)return new Stop("搭起桌上的小屋",3.38f,-.32f,1.38f);
                    if(l==9)return new Stop("把藏好的小盒子拿来",-4.79f,2.98f,1.6f);
                    if(l==16)return new Stop("和她站到窗前",2.04f,2.98f,1.83f);
                    break;
                case 10:
                    if(l==0)return new Stop("穿过花瓣，走向一禾",.02f,2.31f,2.03f,"慢慢来，我等你。");
                    if(l==8)return new Stop("在花门下说出誓言",-.96f,2.91f,2.24f);
                    if(l==16)return new Stop("从花台上拿起戒指",3.01f,2.13f,1.21f);
                    break;
                case 11:
                    if(l==0)return new Stop("去摊位拿买好的菜",-4.41f,2.13f,1.45f);
                    if(l==5)return new Stop("牵着手走到岔路口",1.15f,-.92f,1.64f,"总觉得落下了什么。");
                    if(l==6)return flags[14]==0?new Stop("回摊位买一袋盐",-4.41f,2.13f,1.4f):new Stop("一起去看落日",6.34f,-2.33f,1.2f);
                    if(l==12)return new Stop("和她一起回家",5.65f,2.53f,2.22f);
                    break;
            }
            return null;
        }
        public static Vector2 Spawn(int i,int path) {
            switch(i) {
                case 0:return new Vector2(-3.76f,-1.67f);
                case 2:return new Vector2(-6.36f,-.82f);
                case 5:return new Vector2(-7.21f,-1.4f);
                case 10:return new Vector2(0,-4.13f);
                case 12:return new Vector2(path==0?-.78f:.83f,-3.41f);
                case 9:return new Vector2(-5.76f,-2.87f);
                default:return new Vector2(-5.45f,-2.39f);
            }
        }
        static Vector2 Standby(int i) {
            switch(i) {
                case 0:return new Vector2(1.45f,-.36f);
                case 1:return new Vector2(3.56f,1.16f);
                case 2:return new Vector2(-2.68f,1.39f);
                case 3:return new Vector2(4.52f,.95f);
                case 5:return new Vector2(4.13f,1.08f);
                case 7:return new Vector2(3.75f,1.3f);
                case 8:return new Vector2(3.13f,.28f);
                case 10:return new Vector2(.02f,2.31f);
                default:return Spawn(i,0)+new Vector2(.97f,.062f);
            }
        }
        bool InitiallyTogether=>zone==4||zone==9||zone==11||zone==12;
        bool Together=>InitiallyTogether||zone!=5&&zone!=6&&zone!=13&&(line>0||(!Walking&&line==0));
        public bool Solo=>zone==6||zone==13;
        public string Player=>zone==6?"林一禾":"陈屿";
        public string Location=>Places[zone];
        void Extra(float x,float z,float y,string name,string note) {
            var s=new Stop(name,x,z,y,note,zone*2+extras.Count,1.7f);
            extras.Add(s);
        }
    }
}
