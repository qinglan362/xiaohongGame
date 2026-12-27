using UnityEngine;
using static UnityEngine.Mathf;
using static SameWay.Model;

namespace SameWay {
    // Articulated little people. Local forward is -Z. Hands, shoes and satchels
    // follow the skeleton, so the actors can turn and walk in any direction.
    internal sealed class Doll {
        public readonly Transform root;
        readonly Transform hips,head,eyes,shadow;
        readonly Transform[] arms=new Transform[2], legs=new Transform[2];
        readonly bool girl;
        readonly float size;
        float cycle,weight;
        const int Skin=0xffcea5,White=0xfffae7,Black=0x3a3039;
        public Doll(Transform parent,Material mat,Material soft,bool lady,int chapter,int citizen=0) {
            girl=lady;
            bool guest=citizen!=0;
            size=guest?.75f:girl?.931f:1;
            bool dress=chapter==10, gown=chapter==8, winter=chapter==5;
            bool bag=chapter<5&&!gown;
            int hair=guest?(citizen%2==0?0x593934:0x3f3f45):girl?0x7c4633:0x393340;
            int fringe=guest?hair:girl?0x94533a:0x463e49;
            int coat=dress?(girl?White:0xf8edd2):gown?0x34415d:winter?(girl?0xe8a769:0x48737e):
                girl?0xffce55:0xfff7df;
            int lower=dress?(girl?0xfff4d9:0x405262):gown?0x35455e:girl?0x23877b:0x38455e;
            if(guest)coat=new[]{0x82b9c7,0xdf7b5f,0x77b49b,0xe6a648,0xc9a9c8,0xd3dba1}[citizen%6];
            Transform Holder(string name,Transform p,Vector3 v){
                var g=new GameObject(name).transform;g.SetParent(p,false);g.localPosition=v;return g;
            }
            root=Holder(guest?"行人":girl?"林一禾":"陈屿",parent,Vector3.zero);
            hips=Holder("腰",root,Vector3.zero);
            var m=new Model();
            m.Shade(.075f,.002f,.035f,.621f,.36f,.52f);
            m.Shade(.17f,.002f,.076f,.86f,.426f,.24f);
            shadow=m.Make("影子",root,soft).transform;
            root.localScale=Vector3.one*size;
            m=new Model();
            m.Skirt(0,.597f,0,.279f,.228f,.456f,.76f,coat);
            m.Oval(0,1,0,.241f,.121f,.167f,coat);
            m.Beam(P(0,1,0),P(0,1.22f,0),.178f,Skin,12);
            if(girl||gown){
                m.Skirt(0,dress?.15f:gown?.29f:.292f,0,dress?.52f:gown?.321f:.385f,.26f,dress?.59f:gown?.43f:.44f,.8f,lower,18);
                m.Skirt(0,.69f,0,.277f,.265f,.05f,.81f,dress?0xf5bd75:lower);
                if(!gown)for(int i=0;i<3;i++)m.Oval(0,.812f+i*.08f,-.19f,.018f,.019f,.018f,White,6,3);
            }else {
                m.Oval(0,.575f,0,.244f,.153f,.175f,lower);
                m.Tri(P(-.14f,1.045f,-.162f),P(.14f,1.045f,-.162f),P(0,.692f,-.245f),Hue(dress?0x966150:0x378984));
                for(int j=0;j<2;j++)m.Oval(0,.643f+.084f*j,-.21f,.014f,.017f,.015f,0xb6a484,6,3);
            }
            if(!guest&&bag&&!girl) {
                m.Oval(0,.838f,.233f,.296f,.346f,.156f,0x35455e);
                m.Oval(0,.775f,.344f,.236f,.165f,.068f,0x496880);
                m.Cube(0,.854f,.411f,.105f,.046f,.018f,0xffc676);
                for(int s=-1;s<=1;s+=2)m.Beam(P(.188f*s,1.065f,-.132f),P(.238f*s,.68f,-.14f),.075f,0x35455e);
            }
            if(!guest&&girl && bag) {
                m.Beam(P(.185f,1.044f,-.166f),P(-.353f,.615f,-.181f),.06f,White);
                m.Oval(-.321f,.548f,-.071f,.153f,.184f,.17f,0xffefc2);
                m.Oval(-.331f,.599f,-.199f,.098f,.08f,.037f,0xf3ba62);
            }
            if(winter||gown || (dress&&!girl)){
                var cloth=dress?0x8e533f:gown?0xe88985:girl?0xbe4e47:0xf0b554;
                m.Oval(0,1.035f,-.041f,.302f,.098f,.241f,cloth);
                m.Beam(P(.1f,1.04f,-.202f),P(-.011f,.755f,-.228f),.138f,cloth);
            }
            m.Make("衣襟",hips,mat);
            for(int j=0;j<2;j++){
                int side=j*2-1;
                m=new Model();
                m.Beam(P(0,0,0),P(0,-.45f,0),girl?.123f:.164f,girl?(winter?0x66565d:Skin):lower,9);
                if(girl)m.Beam(P(0,-.31f,0),P(0,-.45f,0),.143f,White,8);
                m.Oval(0,-.46f,-.045f,.109f,.084f,.163f,dress?0x644239:0xfff8e5,10,5);
                m.Oval(0,-.503f,-.054f,.113f,.04f,.161f,dress?0x533c37:0xdbad82,10,4);
                legs[j]=m.Make("鞋",hips,mat).transform;
                legs[j].localPosition=P(side*.124f,.551f,0);
                m=new Model();
                m.Oval(0,0,0,.117f,.107f,.121f,coat,9,4);
                m.Beam(P(0,0,0),P(.056f*side,-.35f,-.041f),.126f,Skin,9);
                m.Beam(P(0,.01f,0),P(side*.05f,winter||gown||dress?-.331f:-.153f,-.036f),gown?.232f:.209f,coat,10);
                m.Oval(side*.053f,-.369f,-.045f,.082f,.096f,.091f,Skin,10,5);
                arms[j]=m.Make("袖",hips,mat).transform;
                arms[j].localPosition=P(side*.23f,.99f,0);
            }
            head=Holder("头",hips,P(0,1.431f,0));
            m=new Model();
            m.Oval(0,.051f,.047f,.47f,.48f,.424f,hair,20,12);
            m.Oval(0,-.021f,-.073f,.435f,.405f,.391f,Skin,24,14);
            m.Oval(0,.26f,-.009f,.489f,.301f,.429f,hair,20,10);
            for(int j=-1;j<=1;j+=2){
                m.Oval(.417f*j,-.071f,-.052f,.078f,.104f,.067f,Skin,10,5);
                m.Oval(.256f*j,-.125f,-.37f,.071f,.032f,.029f,0xf2977d,10,5);
                m.Oval(.391f*j,.099f,-.144f,.086f,.169f,.171f,hair);
                if(girl){
                    m.Oval(.402f*j,-.035f,.062f,.14f,.366f,.381f,hair,13,8);
                    m.Oval(.34f*j,-.173f,.151f,.164f,.26f,.298f,fringe,12,7);
                }
            }
            if(girl)m.Oval(0,-.11f,.248f,.47f,.367f,.273f,hair,16,8);
            for(int j=0;j<7;j++) {
                float u=(j-3)*.113f;
                float f=.211f+.095f*u*u+(j%3==0?.045f:0)+u*.08f;
                m.Oval(u,f,-.35f+u*u*.964f,.155f,girl?.133f:.151f,.113f,j%2==0?fringe:hair,10,6);
            }
            if(!gown){
                if(!girl){
                    m.Oval(.02f,.436f,.056f,.354f,.162f,.346f,fringe,14,8);
                    m.Beam(P(.021f,.463f,0),P(.242f,.596f,.053f),.104f,hair,7);
                    m.Oval(.207f,.597f,.04f,.102f,.042f,.072f,hair);
                } else {
                    float fx=.372f,fy=.141f;
                    for(int i=0;i<7;i++){
                        float a=i*6.283f/7;
                        m.Oval(fx+.083f*Cos(a),fy+.083f*Sin(a),-.352f,.047f,.052f,.042f,dress?0xfff9e6:0xffdf66,8,4);
                    }
                    m.Oval(fx,fy,-.397f,.06f,.063f,.036f,0xef833c,10,5);
                    if(dress)m.Oval(0,.018f,.36f,.531f,.669f,.206f,0xffecd7,14,8);
                }
            }else {
                m.Skirt(0,.324f,0,.416f,.413f,.185f,1,0x283447,16);
                m.Cube(0,.525f,0,.964f,.052f,.951f,0x263649);
                m.Oval(0,.567f,0,.063f,.041f,.06f,0xf2bf54);
                m.Beam(P(0,.573f,0),P(.44f,.554f,-.44f),.022f,0xe9b255);
                m.Beam(P(.44f,.554f,-.44f),P(.462f,.093f,-.452f),.047f,0xf9bd5d);
            }
            for(int s=-1;s<=1;s+=2)m.Beam(P(s*.064f,-.153f,-.445f),P(0,-.185f,-.446f),.019f,0x9b5140);
            m.Make("表情",head,mat);
            m=new Model();
            for(int s=-1;s<=1;s+=2) {
                m.Oval(.158f*s,0,0,.048f,.072f,.037f,Black,12,7);
                m.Oval(.158f*s-.013f,.028f,-.035f,.017f,.018f,.012f,0xfffceb,8,4);
            }
            eyes=m.Make("眼睛",head,mat).transform;
            eyes.localPosition=P(0,-.033f,-.431f);
        }
        public void Pose(Vector2 pos,float y,Vector2 facing,float speed,float t,float dt,bool talking,bool still=false,bool wave=false,bool snap=false) {
            weight=MoveTowards(weight,Clamp01(speed*.4f),dt*8);
            cycle+=dt*Min(speed,5f)*3.76f;
            float stride=Sin(cycle)*weight;
            float offset=girl?1.77f:0;
            float breathe=still?0:Sin(t*2.72f+offset);
            root.localPosition=P(pos.x,y,pos.y);
            if(facing.sqrMagnitude>.00001f) {
                Quaternion aim=Quaternion.LookRotation(P(-facing.x,0,-facing.y));
                root.localRotation=snap?aim:Quaternion.Slerp(root.localRotation,aim,1-Exp(-dt*16));
            }
            float bob=Abs(stride)*.061f+breathe*.012f;
            hips.localPosition=P(0,bob,0);
            shadow.localScale=P(1-Abs(stride)*.08f,1,1);
            for(int i=0;i<2;i++){
                float a=(i==0?stride:-stride);
                legs[i].localRotation=Quaternion.Euler(a*31,0,0);
                arms[i].localRotation=Quaternion.Euler(-a*33+5,0,i==1&&wave?123+Sin(6*t)*12:(i==0?-9:9));
            }
            head.localRotation=Quaternion.Euler(8+(talking?Sin(t*11)*4:breathe*1.45f),0,(talking?4:1.3f)*breathe+stride*3.1f);
            eyes.localScale=P(1,Repeat(t+offset,4.1f)<.124f && !still?.118f:1,1);
        }
    }
}
