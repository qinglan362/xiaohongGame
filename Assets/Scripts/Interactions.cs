using System;
using UnityEngine;

namespace SameWay {
    public sealed partial class Game {
        static readonly string[] TimelineNames={"gate","track","snow","plans"};
        static readonly int[] Scramble={2,0,3,1};
        int selection,stage,rotary,done;
        float dial,progress,faultUntil,flashAt,glowTime;
        bool sealedBeat,adjusted;
        Vector2 pointer;
        void BeginActivity() {
            selection=-1;stage=0;progress=0;dial=.12f;sealedBeat=false;
            dragging=adjusted=false;faultUntil=0;flashAt=-50;
            rotary=0;
            pointer=V(450,340);
            if(beat.Kind==Turn.Map)studio.Request("bridge");
        }

        void Commit(int value=0,float lag=.57f,string sfx="page") {
            if(sealedBeat || !isStory)return;
            done=value;sealedBeat=true;glowTime=Now;
            swapAt=Now+(data.lowMotion?Mathf.Min(.23f,lag):lag);
            if(!string.IsNullOrEmpty(sfx))Sound(sfx);
            Lock(.14f);
        }
        void TickActivity() {
            if(sealedBeat) {
                if(beat.Kind==Turn.Map)town.Walk(done,Mathf.Clamp01((Now-glowTime)/Mathf.Max(.05f,swapAt-glowTime-.2f)));
                if(Now>=swapAt)MoveOn(done);
                return;
            }
            bool horiz=Input.GetKey(KeyCode.RightArrow)||Input.GetKey(KeyCode.D);
            bool left=Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A);
            float step=(horiz?1:0)-(left?1:0);
            float dt=Mathf.Min(.075f,Time.unscaledDeltaTime);
            bool holdKey=Input.GetKey(KeyCode.Space)||Input.GetKey(KeyCode.Return);
            switch(beat.Kind) {
                case Turn.Umbrella:
                case Turn.Radio: {
                    bool rain=beat.Kind==Turn.Umbrella;
                    Rect input=rain?R(410,305,780,400):R(435,435,730,196);
                    bool was=adjusted;
                    if((held||click)&&input.Contains(pressAt)) {
                        dial=Mathf.Clamp01((mouse.x-(rain?533:510))/(rain?534f:580f));
                        adjusted=true;click=false;
                    } else if(step!=0){dial=Mathf.Clamp01(dial+step*dt*.53f);adjusted=true;}
                    bool good=rain?Mathf.Abs(dial-.5f)<.095f:Mathf.Abs(dial-.69f)<.072f;
                    if(good && adjusted) {
                        if(progress<=0 && !rain)Sound("steps");
                        progress+=dt;
                        if(progress>=(rain?.92f:2.4f))Commit(0,.42f,rain?"tap":"");
                    } else progress=0;
                    if(pressed && !was) {dial=rain?.5f:.69f;adjusted=true;}
                    break;
                }
                case Turn.Note:
                    if(selection!=-1) {
                        if(held&&pressAt.y>=286&&pressAt.y<=695)dial=Mathf.Clamp01((mouse.x-486)/605);
                        if(horiz)dial=Mathf.Clamp01(dial+dt);
                        if(pressed)dial=1;
                        if(dial>.89f){Commit();done=selection;}
                    }
                    break;
                case Turn.Photo:
                    if((down||held) && pressAt.y>133&&pressAt.y<693) {
                        pointer=V(Mathf.Clamp(mouse.x,361,1239),Mathf.Clamp(mouse.y,270,515));adjusted=true;
                        click=false;
                    }
                    if(step!=0)pointer.x=Mathf.Clamp(pointer.x+step*dt*367,361,1239);
                    if(Input.GetKey(KeyCode.UpArrow))pointer.y=Mathf.Max(270,pointer.y-dt*275);
                    if(Input.GetKey(KeyCode.DownArrow))pointer.y=Mathf.Min(515,pointer.y+dt*275);
                    if(pressed)Snap();
                    break;
                case Turn.Listen:
                    if(holdKey || (held && At(800,732,545,184).Contains(pressAt))||adjusted) {
                        progress+=dt;
                        if(progress>=5.6f)Commit(0,.52f,"");
                    }
                    break;
                case Turn.Mail:
                    if(selection>=0) {
                        if(held&&At(1219,456,246,382).Contains(pressAt)){dragging=true;pointer=mouse;}
                        if(Input.GetMouseButtonUp(0)&&At(1219,456,246,382).Contains(pressAt)&&At(981,343,164,184).Contains(mouse))SealLetter();
                        if(pressed)SealLetter();
                    }
                    break;
                case Turn.Rings:
                    if(held&&pressAt.y>=321&&pressAt.y<819) {
                        dial=Mathf.Clamp01(1-Mathf.Abs(mouse.x-800)/305f);
                        adjusted=true;
                    } else if(holdKey || step!=0)dial=Mathf.Clamp01(dial+dt*.78f);
                    if(dial>.845f){dial=1;Commit(0,1.33f,"wood");}
                    break;
                case Turn.Map:
                case Turn.Build:
                    RotateTown(step);break;
            }
        }
        void RotateTown(float step) {
            if(step!=0)town.Rotate(step*Time.unscaledDeltaTime*75);
            if(held && pressAt.y>145 && pressAt.y<708) {
                if(!dragging){rotary=Mathf.RoundToInt(mouse.x);dragging=true;}
                town.Rotate((mouse.x-rotary)*.23f);
                rotary=Mathf.RoundToInt(mouse.x);
            }
        }
        void ActivityScreen() {
            bool allow=enableInput;
            enableInput=allow && !sealedBeat;
            var kind=beat.Kind;
            if(!miniature && kind!=Turn.Photo) Shape(viewport,C(0x183542,kind==Turn.Listen?.35f:kind==Turn.Rings?.24f:.37f));
            if(kind!=Turn.Listen && kind!=Turn.Rings && !sealedBeat) {
                float w=Mathf.Max(475,beat.Text.Length*27+100);
                float hintY=miniature||kind==Turn.Photo?62:151;
                Card(At(800,hintY,w,61),Fade(snow,.97f),30);
                Mid(800,hintY,w-27,59,beat.Text,26,ink);
            }
            switch(kind) {
                case Turn.Map:MapUI();break;
                case Turn.Note:NoteUI();break;
                case Turn.Umbrella:UmbrellaUI();break;
                case Turn.Radio:RadioUI();break;
                case Turn.Photo:PhotoUI();break;
                case Turn.Listen:ListenUI();break;
                case Turn.Mail:MailUI();break;
                case Turn.Calendar:CalendarUI();break;
                case Turn.Timeline:TimelineUI();break;
                case Turn.Build:BuildUI();break;
                case Turn.Rings:RingsUI();break;
            }
            if(!sealedBeat && kind!=Turn.Map&&kind!=Turn.Calendar) {
                if(Button(R(1383,821,177,46),"帮我完成",false,Glyph.Next,20)) {
                    int pick=Mathf.Max(0,selection);
                    if(kind==Turn.Photo)pointer=V(800,346);
                    if(kind==Turn.Build)town.Build(3,pick);
                    if(kind==Turn.Rings)dial=1;
                    Commit(pick,.33f);
                }
            }
            enableInput=allow;
        }
        void Hint(string text,float y=780) {
            float w=Mathf.Max(315,text.Length*23+85);
            Shape(At(800,y,w,53),C(0x193f48,.88f),26);
            Mid(800,y,w-15,53,text,22,snow);
        }
        void Reward(string s,float y=765) {
            if(!sealedBeat)return;
            Card(At(800,y,Math.Max(373,s.Length*25+100),63),teal,31);
            Mid(800,y,880,58,s,24,snow);
            for(int i=0;i<10;i++){
                float a=6.28f*i/10;
                float t=Ease((Now-glowTime)*2.2f);
                if(!data.lowMotion)Mark("gleam",At(800+Mathf.Cos(a)*(190+t*130),y+Mathf.Sin(a)*(33+t*78),18,18),honey,spin*17);
            }
        }
        int SelectRow(string[] words,float centerY,float w,int size=26) {
            float gap=20, left=800-(w*words.Length+gap*(words.Length-1))/2;
            for(int i=0;i<words.Length;i++)if(Button(At(left+w*.5f+i*(w+gap),centerY,w,64),words[i],selection==i,null,size)||Key(i+1))return i;
            return -1;
        }
        void NoteUI() {
            float x=selection<0?800:486+605*dial;
            if(selection>=0) {
                Card(At(1091,444,343,312),C(0xe7e9d6,.87f),12);
                Mid(1091,435,280,87,"给一禾",40,teal,true);
                Mark("flower",At(1091,508,54,54),Color.white);
                for(int i=0;i<7;i++)Icon(Glyph.Right,689+i*37,451,31,Fade(paper,.55f+.38f*Mathf.Cos(spin*5-i*.72f)));
            }
            var mat=GUI.matrix;
            GUIUtility.RotateAroundPivot(-5+dial*7,Px(V(x,446)));
            Card(At(x,441,339,309),C(0xffe491),6);
            Shape(At(x,306,339,39),C(0xf7d573,.5f),3);
            Mark("cat",At(x,402,181,140),Color.white);
            Mid(x,510,310,72,selection<0?"名字叫……":beat.Options[selection]+" 同学",35,plum,true);
            Shape(At(x,554,220,2),C(0xc38b4e,.8f));
            GUI.matrix=mat;
            if(!sealedBeat) {
                int n=SelectRow(beat.Options,696,218,27);
                if(n>=0){selection=n;dial=.03f;Sound("tap");}
                Hint(selection<0?"点一下想写的名字":"拖动便签到右侧，或按空格递过去",791);
            }
            Reward("她把便签夹进了书里");
        }
        void DotPerson(float x,bool boy,bool dry) {
            Dot(x,543,54,dry?paper:C(0xb1cdd8));Dot(x,543,51,boy?C(0x364856):C(0x714535));
            Dot(x,550,42,C(0xffd7b3));Dot(x-15,549,4.5f,charcoal);Dot(x+15,549,4.5f,charcoal);
            Dot(x-25,562,6,C(0xf8a582));Dot(x+25,562,6,C(0xf8a582));
            Rule(x-7,565,x, dry?569:562,3,plum);Rule(x, dry?569:562,x+7,565,3,plum);
            if(boy) {for(int i=0;i<5;i++)Dot(x-33+i*16,514+Mathf.Sin(i*2.5f)*6,14,C(0x35444a));}
            else Mark("flower",At(x+35,514,40,40),Color.white);
        }
        void UmbrellaUI() {
            Card(R(342,237,916,471),C(0xc6e7e6,.99f),34);
            for(int i=0;i<65;i++){
                float x=370+(i*139)%852,y=258+Mathf.Repeat(i*87+spin*240,322);
                if(y>360 && Mathf.Abs(x-(533+534*dial))<194)continue;
                Rule(x,y,x-5,y+16,2.6f,C(0x77aeb9,.75f));
            }
            float handle=533+534*dial;
            DotPerson(693,true,handle<851);
            DotPerson(907,false,handle>749);
            Mark("umbrella",At(handle,419,421,272),Color.white);
            Shape(R(533,640,534,7),C(0x689f9d),4);
            Shape(R(749,637,102,13),C(0xffcc60),6);
            Dot(handle,644,19,snow);Dot(handle,644,11,teal);
            if(!sealedBeat)Hint(progress>0?"就是这里，等一等……":dial<.5f?"她的肩膀还在淋雨。往右挪一挪。":"他的肩膀还在淋雨。往左挪一挪。");
            Reward("雨还在下，肩膀都干了");
        }
        void RadioUI() {
            Card(R(395,243,810,435),C(0x22474e),43,.34f);
            Shape(R(410,258,780,404),C(0x35565a),32);
            Dot(470,302,10,C(0xf78e69));SendText(492,278,410,45,"九月  /  南门现场",24,paper);
            Mid(1044,301,232,49,"00:"+(Mathf.RoundToInt(dial*47)).ToString("00")+"   /   00:47",23,paper);
            Shape(R(458,343,683,213),C(0xcedeca),13);
            int n=65;
            for(int i=0;i<n;i++) {
                float k=i/(float)(n-1);
                float z=9+Mathf.Abs(Mathf.Sin(i*1.52f+.8f))*(14+50*Mathf.Exp(-Mathf.Pow((k-.69f)*14,2))+16*Mathf.Abs(Mathf.Cos(k*11)));
                if(Mathf.Abs(k-dial)<.055f)z*=1.1f+.14f*Pulse(18);
                Shape(At(510+k*580,433,5.5f,z*2),k<dial?teal:C(0x86a89a),2);
            }
            string title=progress>0||sealedBeat?"两双脚步声，还有行李箱的轮子":dial<.29f?"风吹过树叶":dial<.62f?"附近的车铃响了":"远处的新生广播";
            Mid(800,521,658,50,title,24,charcoal);
            Shape(R(506,599,588,9),C(0x182f38),5);
            Shape(R(510+580*dial,359,3,135),C(0xd9774d));
            Card(At(510+580*dial,601,42,53),honey,9);
            for(int i=-1;i<=1;i++)Shape(At(510+580*dial+i*7,601,2,26),rust);
            if(!sealedBeat)Hint(progress>0?"别松开这段声音……":"拖动黄色滑块，在高高的声波附近停一停");
            Reward("那是你们相遇的声音");
        }
        bool Framed => Mathf.Abs(pointer.x-800)<90 && Mathf.Abs(pointer.y-342)<80;
        void Snap() {
            if(Framed) {flashAt=Now;Sound("shutter");Commit(0,.81f,"");}
            else {faultUntil=Now+2;Sound("tap",.4f);}
        }
        void PhotoUI() {
            var r=At(pointer.x,pointer.y,717,434);
            var shade=C(0x162732,.42f);
            Shape(R(viewport.x,viewport.y,viewport.width,r.y-viewport.y),shade);
            Shape(R(viewport.x,r.y,r.x-viewport.x,r.height),shade);
            Shape(R(r.xMax,r.y,viewport.xMax-r.xMax,r.height),shade);
            Shape(R(viewport.x,r.yMax,viewport.width,viewport.yMax-r.yMax),shade);
            var c=Framed?C(0x91ffcf):snow;
            for(int i=0;i<4;i++){
                float x=i%2==0?r.x:r.xMax,y=i<2?r.y:r.yMax;
                Rule(x,y,x+(i%2==0?64:-64),y,6,c);
                Rule(x,y,x,y+(i<2?64:-64),6,c);
            }
            Rule(pointer.x-11,pointer.y,pointer.x+11,pointer.y,2,c);
            Rule(pointer.x,pointer.y-11,pointer.x,pointer.y+11,2,c);
            if(!sealedBeat) {
                if(Button(At(800,755,320,68),Framed?"按下快门":"试拍",Framed,Glyph.Camera)||Key(1))Snap();
                Hint(Framed?"两个人都在镜头里了":Now<faultUntil?"挨近一点，取景框亮绿就可以拍了":"拖动取景框或按方向键，用空格拍照",847);
            }
            if(sealedBeat&&!data.lowMotion)Shape(viewport,Fade(snow,1-Ease((Now-flashAt)*3.2f)));
            Reward("咔嚓！",769);
        }
        void ListenUI() {
            string s=progress<.1f?"我刚才已经想了好多句解释。":progress<1.8f?"我把手机放回口袋。":progress<3.55f?"一辆车开走了。":progress<5.15f?"我往她那边坐了一点。":"我在听。你慢慢说。";
            Card(At(800,675,720,205),Fade(paper,.966f),29);
            Mid(800,624,693,58,s,29,ink);
            Shape(R(571,679,458,6),C(0xcfdcca),3);Shape(R(571,679,458*Mathf.Min(1,progress/5.6f),6),teal,3);
            Mid(800,729,652,56,progress>.05f?"陪她坐一会儿":"按住这里或空格，安静地陪她一会儿",25,teal);
            if(!sealedBeat&&enableInput&&Hit(At(800,732,545,142)))adjusted=true;
        }
        void SealLetter(){stage=1;Commit(selection,.72f,"wood");}
        void MailUI() {
            Card(R(365,246,722,364),paper,9);
            for(int i=0;i<32;i++) {
                Shape(R(383+21.5f*i,257,13,6),i%2==0?rust:teal);
                Shape(R(383+21.5f*i,592,13,6),i%2==0?rust:teal);
            }
            Shape(R(782,289,1.5f,279),C(0xb6bfaa));
            for(int i=0;i<4;i++)Shape(R(401,375+53*i,330,1.2f),C(0xc4c6ac));
            SendText(405,307,339,62,"一禾，你好呀。",31,ink,true);
            Mark("cat",At(495,490,106,80),Color.white);
            SendText(404,375,366,54,selection>=0?beat.Options[selection]+"。":"今天想告诉你……",26,selection<0?faint:ink);
            SendText(582,484,164,54,"陈屿",32,teal,true);
            Shape(At(982,345,90,108),C(0xd6dcca),7);Mid(982,347,90,45,"贴票处",20,faint);
            SendText(815,449,256,70,"临海路  林一禾 收",23,ink);
            Shape(R(817,510,222,1.5f),C(0xb6bfaa));
            if(stage==1) {
                Mark("stamp",At(980,346,102,121),Color.white,4);
                Mark("flower",At(939,393,72,72),Color.white);
            } else {
                if(selection>=0 && (Hit(At(982,346,158,188))||Hit(At(1219,456,166,193))))SealLetter();
                var p=dragging?pointer:V(1219,456);
                Mark("stamp",At(p.x,p.y,130,155),selection>=0?Color.white:Fade(snow,.75f),dragging?-7:6);
                int n=SelectRow(beat.Options,700,288,25);
                if(n>=0){selection=n;Sound();}
                Hint(selection<0?"选好要写的话":"拖动或点击邮票，贴好就可以寄出啦",802);
            }
            Reward("寄往八百公里以外的海边");
        }
        void CalendarUI() {
            Card(R(337,233,926,435),paper,22);
            Shape(R(337,233,926,78),teal,19);Shape(R(337,286,926,25),teal);
            string[] labelText={"第一周","第二周","第三周","第四周"};
            Mid(449,274,164,53,"周六",26,snow);
            for(int i=0;i<4;i++){
                int x=646+161*i;
                Mid(x,274,155,54,labelText[i],25,snow);
                if(i==1||i==3)Shape(At(x,479,133,282),C(0xe7efdb),17);
                for(int row=0;row<2;row++){
                    bool free=row==0?i!=0:i!=2;
                    Mid(x,401+121*row,142,66,free?"休息":row==0?"外拍":"去工地",26,free?teal:rust);
                }
                bool hot=Over(At(x,474,144,293));
                if(hot||selection==i) {
                    for(int j=0;j<48;j++){
                        float a=j*6.283f/48,b=(j+1)*6.283f/48;
                        Rule(x+70*Mathf.Cos(a),468+118*Mathf.Sin(a),x+70*Mathf.Cos(b),468+118*Mathf.Sin(b),4,hot?C(0xda8c67):rust);
                    }
                }
                if(Hit(At(x,470,148,293))||Key(i+1)) {
                    if(i==1||i==3){selection=i;Commit((i-1)/2,.75f,"wood");}
                    else {faultUntil=Now+2;Sound("tap");}
                }
            }
            for(int i=0;i<2;i++)Mid(456,401+121*i,170,59,i==0?"陈屿":"林一禾",30,i==0?teal:rust,true);
            Shape(R(365,459,864,1),C(0xadc2ad));
            if(!sealedBeat)Hint(faultUntil>Now?"这天有一个人要上班，再看看吧":"两个人都休息的那一列，选一周就好");
            Reward("下次见面的日子，定了");
        }
        void TimelineUI() {
            for(int i=0;i<4;i++) {
                int id=Scramble[i];
                float x=800+(i-1.5f)*340;
                Rect a=At(x,450,307,249);
                bool complete=id<stage;
                bool hot=Over(a);
                Photo(TimelineNames[id],Shift(a,0,hot||complete?-15:0),complete?"第"+Script.Numbers[id]+"年":(i+1).ToString("00"),(i%2==0?-3:3));
                if(complete) {Dot(x+129,320,28,teal);Icon(Glyph.Check,x+129,320,34,snow);}
                if(Hit(a)||Key(i+1)) {
                    if(id==stage) {
                        stage++;Sound("shutter",.48f); faultUntil=0;
                        if(stage==4)Commit(0,.76f,"");
                        break;
                    }
                    if(!complete)faultUntil=Now+1.9f;
                }
            }
            for(int j=0;j<4;j++) {
                Dot(728+j*48,668,10,j<stage?honey:snow);
            }
            if(!sealedBeat)Hint(Now<faultUntil?"这张还要晚一点。试试更早的那张。":new[]{"先找刚报到的那天","然后是两个人一起听录音","再后来，下了第一场雪","最后一起商量未来"}[Mathf.Min(stage,3)],759);
            Reward("原来四年，刚好握在一只手里");
        }
        void RingsUI() {
            float center=659;
            float x=Mathf.Lerp(300,51,dial);
            Mark("ring",At(800-x,center,195,195),Color.white,-7);
            Mark("ring",At(800+x,center,195,195),C(0xfff2e5),7);
            if(!sealedBeat) {
                for(int i=0;i<3;i++)Icon(Glyph.Right,660+i*39,center,31,Fade(paper,.67f+.3f*Mathf.Sin(spin*4-i)));
                for(int i=0;i<3;i++)Icon(Glyph.Left,940-i*39,center,31,Fade(paper,.67f+.3f*Mathf.Sin(spin*4-i)));
                Hint("把两枚戒指拖到一起，或按住空格",819);
            } else {
                Mark("gleam",At(800,596,71+11*Pulse(7),71+11*Pulse(7)),snow,spin*12);
                Reward("我愿意",818);
            }
        }
    }
}
