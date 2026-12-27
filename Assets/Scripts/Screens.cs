using System;
using UnityEngine;

namespace SameWay {
    public sealed partial class Game {
        int confirmCase,confirmID;
        string confirmText;
        bool CoverButton(float y,string s,Glyph icon,bool first=false) {
            Rect r=At(386,y,first?345:308,first?82:72);
            bool over=Over(r);
            float dy=over?(held?2:-3):0;
            Rect a=Shift(r,over?5:0,dy);
            Color c=first?snow:ink;
            Mark("wash",Shift(a,0,5),first?C(0x184e51,.45f):C(0x617c70,.24f));
            Mark("wash",a,first?(over?C(0x216861):C(0x2f8278)):over?C(0xffe3a6):C(0xfffbee,.97f));
            Icon(icon,a.x+56,a.center.y,first?32:31,c);
            Mid(a.center.x+7,a.center.y-1,218,67,s,first?37:32,c,true);
            if(over||first)Icon(Glyph.Right,a.xMax-38+(over?3:0),a.center.y,24,c);
            return Hit(r);
        }
        void Utilities() {
            if(Round(1394,58,data.mute?Glyph.Mute:Glyph.Volume,data.mute?"开启声音  M":"静音  M"))ToggleMute();
            if(Round(1464,58,Glyph.Full,"切换全屏  F"))Storage.Fullscreen();
            if(Round(1534,58,Glyph.Settings,"设置  Esc"))Open(Panel.Options);
        }
        void CoverScreen() {
            float rise=data.lowMotion?0:1-Ease((Now-entered)/.56f);
            opacity=1-rise;
            Mark("title",R(46,147+rise*26,681,245),Color.white);
            float shift=data.started?-31:0;
            if(CoverButton(472+shift+rise*38,!data.started?"开始故事":bookmark.completed?"查看结语":"继续故事",Glyph.Play,true)) {
                if(data.started)Continue(bookmark);else StartBook();return;
            }
            if(CoverButton(569+shift+rise*46,"校园漫步",Glyph.Map)){Open(Panel.Trips);return;}
            if(CoverButton(654+shift+rise*56,"回忆手册",Glyph.Book)){Open(Panel.Album);return;}
            if(CoverButton(739+shift+rise*62,"河畔小筑",Glyph.House)){StartSandbox();return;}
            if(data.started) {
                Rect r=At(386,789,349,53);
                Shape(r,C(0xfffbee,.9f),26);
                if(TextButton(R(235,769,128,40),Glyph.Undo,"重新开始")) {Ask(0,0,"重新从南门出发？手动书签和已收集的手记会保留。");return;}
                Shape(R(385,778,1.5f,23),C(0x8ea49a,.6f));
                if(TextButton(R(410,769,132,40),Glyph.Bookmark,"读取书签")){Open(Panel.Saves);return;}
                Mid(386,841,490,36,bookmark.completed?"十二章  ·  已读完":part.Time+"     "+part.Name,21,ink);
            }
            opacity=1;
            Utilities();
        }
        void TopBar() {
            if(visiting) {
                Card(R(44,34,258,59),Fade(snow,.94f),29,.11f);
                Mark("flower",R(57,44,39,39),Color.white,-8);
                Mid(190,64,199,52,"校园漫步",28,ink,true);
                if(Round(1394,62,Glyph.Map,"换个地方  Tab")){LeaveTrip();return;}
                if(Round(1464,62,Glyph.Home,"回到封面")){GoCover();return;}
                if(Round(1534,62,Glyph.Settings,"设置"))Open(Panel.Options);
                return;
            }
            Rect t=R(44,34,339,59);
            Card(t,Fade(snow,.94f),29,.12f);
            Mark("flower",R(57,44,39,39),Color.white,-8);
            Mid(157,63,121,48,"第"+Script.Numbers[chapter]+"章",25,teal,true);
            Shape(R(222,50,1.5f,27),C(0xc7c9ae));
            Mid(299,63,145,42,part.Time.Replace("毕业后第三年  ·  春","毕业第三年"),22,ink);
            if(Round(1394,62,Glyph.Book,"回忆手册  B"))Open(Panel.Album);
            if(Round(1464,62,Glyph.Bookmark,"存读书签  K"))Open(Panel.Saves);
            if(Round(1534,62,Glyph.Menu,"菜单与设置  Esc"))Open(Panel.Options);
        }
        void StoryScreen() {
            if(exploring&&aside!=null){SideStory();return;}
            TopBar();
            if(!isStory)return;
            if(exploring){WalkHUD();return;}
            if(hand){ActivityScreen();return;}
            if(Round(1324,62,Glyph.Map,"在这里走走  Tab")){ToggleWalk();return;}
            if(beat.Kind==Turn.Choose){ChoiceScreen();return;}
            if(!reading)return;
            float lift=data.lowMotion?0:24*(1-Ease((Now-entered)/.55f));
            float height=data.big?241:215;
            float y=858-height+lift;
            Rect sheet=R(169,y,1262,height);
            Mark("paper",Shift(Pad(sheet,2),0,7),C(0x152e34,.23f));
            Mark("paper",sheet,C(0xfffbed,.962f));
            var name=beat.Who;
            if(name!="") {
                Rect nameplate=R(201,y-29,203,64);
                Mark("wash",Shift(nameplate,0,4),C(0x663c1c,.16f),-2);
                Mark("wash",nameplate,name=="林一禾"?C(0xc56643):teal,-2);
                Mid(303,y+2,164,60,name,32,snow,true);
                Mark("flower",At(211,y-8,37,37),Color.white,14);
            } else {
                Mark("tape",At(277,y+5,151,37),C(0xf5c967,.88f),-6);
            }
            if(Now-entered<3.6f || bookmark.line==0) {
                float a=opacity;
                opacity*=bookmark.line==0?1:1-Ease((Now-entered-2.9f)/.7f);
                Label(R(850,y+13,529,44),part.Place+"   /   "+part.Name,21,faint,TextAnchor.MiddleRight);
                opacity=a;
            }
            int n=textDone?caption.Length:Mathf.Clamp(Mathf.FloorToInt(since*Speed)+1,0,caption.Length);
            string words=n==caption.Length?caption:caption.Substring(0,n);
            Label(R(235,y+55,1122,height-120),words,data.big?38:32,charcoal,TextAnchor.UpperLeft,false,true);
            Shape(R(228,y+height-63,1145,1.3f),C(0x98aa8c,.56f));
            float by=y+height-56;
            if(TextButton(R(225,by,117,41),Glyph.Back,"上一句")){BackLine();return;}
            if(TextButton(R(355,by,115,41),Glyph.History,"回看")){Open(Panel.History);return;}
            if(TextButton(R(465,by,139,41),auto?Glyph.Pause:Glyph.Play,auto?"暂停":"自动",auto)){ToggleAuto();return;}
            if(TextButton(R(584,by,132,41),Glyph.Hide,"看画")){noUI=true;Lock();return;}
            if(chapter==0 && bookmark.line<3 && !auto)Label(R(818,by,484,40),"点击或空格继续    Tab 自由走动",21,faint,TextAnchor.MiddleRight);
            else if(auto)Label(R(907,by,380,40),"自动阅读中",21,teal,TextAnchor.MiddleRight);
            else if(bookmark.line==part.Lines.Count-1)Label(R(890,by,408,40),"翻到手记背面",21,teal,TextAnchor.MiddleRight);
            if(textDone)Mark("plane",At(1345+3*Pulse(),by+19,43,38),Color.white,-5+Pulse(3)*3);
            else for(int i=0;i<3;i++)Dot(1328+i*12,by+20-2*Mathf.Sin(spin*7+i),3.2f,teal);
            if(enableInput && click && !used){auto=false;Advance();}
        }
        void ChoiceScreen() {
            var lines=beat.Options;
            Shape(viewport,C(0x182d35,.22f));
            float top=771-(lines.Length-1)*85;
            Card(At(800,top-94,Mathf.Max(416,beat.Text.Length*28+116),63),C(0x244e50,.96f),30);
            Mid(800,top-94,936,60,beat.Text,28,paper);
            for(int i=0;i<lines.Length;i++) {
                Rect a=At(800,top+i*85,712,69);
                var hot=Over(a);
                if(hot)a=Shift(a,0,-2);
                Card(a,hot?teal:Fade(snow,.984f),31);
                Dot(a.x+42,a.center.y,19,hot?paper:mint);
                Mid(a.x+42,a.center.y,46,41,(i+1).ToString(),22,ink);
                Mid(800,a.center.y,575,62,lines[i],28,hot?snow:ink);
                if(hot)Icon(Glyph.Next,a.xMax-38,a.center.y,30,snow);
                if(Hit(Pad(a,2)) || Key(i+1)){Sound("page");MoveOn(i);return;}
            }
        }
        void Photo(string id,Rect r,string caption,float tilt=0,bool large=false) {
            var mat=GUI.matrix;GUIUtility.RotateAroundPivot(tilt,Px(r.center));
            Card(r,snow,5,.18f);
            float p=large?17:10,foot=large?72:46;
            var slot=R(r.x+p,r.y+p,r.width-2*p,r.height-p-foot);
            var tex=large?studio.Get(id):studio.Thumb(id);
            if(tex)Art(tex,slot);else {Shape(slot,mint);Icon(Glyph.Camera,slot.center.x,slot.center.y,37,faint);}
            Mid(r.center.x,r.yMax-foot/2,r.width-12,foot,caption,large?29:21,ink,large);
            GUI.matrix=mat;
        }
        void Spread(int i,bool earned) {
            var item=Script.Book[i];
            var flags=earned?bookmark.flags:data.backs[i].flags;
            Card(R(190,154,1220,605),C(0xe0c289),32);
            Card(R(202,140,1196,608),paper,28,.13f);
            Shape(R(797,142,5,602),C(0xe9d9b9));
            for(int k=0;k<7;k++){
                float z=194+83*k;Dot(785,z,7,C(0xb59865));Dot(815,z,7,C(0xb59865));
                Shape(R(782,z-4,36,8),C(0x9b6949),4);
                Shape(R(782,z-4,36,3),C(0xffdfac),1);
            }
            Mid(497,214,490,56,"第"+Script.Numbers[i]+"章   "+item.Name,35,ink,true);
            Photo(item.Art,R(255,279,485,331),item.Place,-3,true);
            Mark("tape",At(494,275,137,38),C(0xf4cf77,.86f),6);
            Mid(496,672,520,50,"收好  ·  "+item.Keepsake,25,rust);
            Mark("flower",At(886,211,46,46),Color.white);
            SendText(917,184,374,54,"一禾的手记",36,ink,true);
            Label(R(1114,190,229,50),item.Time,20,faint,TextAnchor.MiddleRight);
            Shape(R(860,255,480,1.3f),C(0xcfbca2));
            Label(R(863,286,476,343),Script.Read(item.Back,flags),27,plum,TextAnchor.UpperLeft,false,true);
            Label(R(938,639,402,58),"林一禾",34,rust,TextAnchor.MiddleRight,true);
            Mark("leaf",At(1307,698,43,23),C(0x7e9c6b),-12);
            if(Hit(R(248,253,495,383))) {if(earned){detail=i;Open(Panel.Detail);}photoView=true;}
        }
        void LetterScreen() {
            Shape(viewport,C(0x153a42,.43f));
            Spread(chapter,true);
            string next=chapter+1<Script.Book.Length?"下一章  ·  "+Script.Book[chapter+1].Name:"一起走到明天";
            if(Button(At(800,819,405,67),next,true,Glyph.Next,25)||Key(1))NextPage();
        }
        void EndScreen() {
            var r=R(100,132,590,617);
            opacity=data.lowMotion?1:Ease((Now-entered)/1.1f);
            Card(r,Fade(paper,.94f),26);
            Mark("tape",At(384,130,176,42),C(0xf7cd76,.85f),-5);
            Mark("title",R(151,195,481,174),Color.white);
            Mid(397,411,555,55,"全  剧  终",33,teal,true);
            Mid(397,480,547,45,"谢谢你，陪我们走了这么远。",27,charcoal);
            Mid(397,529,555,50,"愿你也有人一起，慢慢走回家。",27,charcoal);
            if(Button(R(168,610,219,61),"回忆手册",true,Glyph.Book,25))Open(Panel.Album);
            if(Button(R(401,610,217,61),"回到封面",false,Glyph.Home,25))GoCover();
            opacity=1;
            if(Round(1530,68,Glyph.Hide,"看画")){noUI=true;Lock();}
        }
    }
}
