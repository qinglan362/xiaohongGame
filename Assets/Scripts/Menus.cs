using UnityEngine;
using System;

namespace SameWay {
    public sealed partial class Game {
        void Options() {
            bool playing=screen!=ScreenMode.Cover;
            var r=R(390,62,820,778);
            TabHeading("旅途设置",saved?"每句自动保存。手动书签和回忆手册也保存在本机。":"当前仅保留本次会话的进度。",r);
            if(Round(1149,123,Glyph.Close,"关闭  Esc")){ClosePanel();return;}
            string[] names={"背景音乐","场景音效","文字速度"};
            for(int i=0;i<3;i++){
                int y=234+i*73;
                SendText(460,y-25,160,48,names[i],27,ink);
                var slider=R(648,y-17,380,34);
                float v=i==0?data.music:i==1?data.sound:data.speed;
                if(Slider(slider,ref v)){
                    if(i==0)data.music=v;
                    else if(i==1)data.sound=v;
                    else data.speed=v;
                    if(i!=2)data.mute=false;
                    dirty=true;
                }
                Label(R(1030,y-23,101,46),Mathf.RoundToInt(100*v)+"%",25,teal,TextAnchor.MiddleRight);
            }
            Shape(R(457,423,680,1.2f),C(0xd1c6a6));
            Switch(460,471,"直接显示整句",ref data.instant);
            Switch(827,471,"大号对白",ref data.big);
            Switch(460,536,"减少动效",ref data.lowMotion);
            Switch(827,536,"静音",ref data.mute);
            Mid(800,601,790,38,"WASD 走动   E 互动   Tab 漫步   空格 继续   L 回看   F 全屏",21,faint);
            if(Button(At(559,668,200,56),"制作信息",false,Glyph.Info,23)){Open(Panel.Credits);return;}
            if(Button(At(800,668,215,56),playing?"回到封面":"切换全屏",false,playing?Glyph.Home:Glyph.Full,23)){
                Save();if(playing)GoCover();else Storage.Fullscreen();return;
            }
#if UNITY_WEBGL && !UNITY_EDITOR
            if(Button(At(1040,668,204,56),visiting?"换个地方":"回忆手册",false,Glyph.Book,23)){if(visiting)LeaveTrip();else Open(Panel.Album);return;}
#else
            if(Button(At(1040,668,204,56),"退出游戏",false,Glyph.Close,23)){Ask(4,0,"保存进度并退出游戏？");return;}
#endif
            if(Button(At(800,769,306,65),playing?"回到游戏":"回到封面",true,Glyph.Back)){ClosePanel();}
        }
        void Switch(float x,float y,string s,ref bool on) {
            var bg=At(x+239,y,67,35);
            Shape(bg,on?teal:C(0xc7d0c4),18);
            Dot(bg.center.x+(on?16:-16),y,14,snow);
            SendText(x,y-24,193,48,s,25,ink);
            if(Hit(R(x-5,y-25,289,51))) {on=!on;dirty=true;Sound();}
        }
        void Credits() {
            var r=R(395,111,810,672);
            TabHeading("关于这段路","明天也顺路    /    Same Way Tomorrow     v"+Application.version,r);
            if(Round(1148,170,Glyph.Close,"返回")){ClosePanel();return;}
            Mid(800,304,700,50,"陈屿收集声音，林一禾画房子。",31,ink,true);
            Mid(800,365,730,58,"献给每个曾经想和某个人多走一会儿的人。",26,charcoal);
            Shape(R(481,437,636,1),C(0xcebc9f));
            Mid(800,495,708,42,"剧本与程序    Qinglan  ×  Codex     /     引擎    Unity",23,faint);
            Mid(800,547,710,42,"场景插画    OpenAI 图像生成     /     配乐    Sound",23,faint);
            Mid(800,599,746,42,"字体    霞鹜文楷、马善政毛笔楷书的字形子集",23,faint);
            if(Button(At(800,706,240,61),"返回",true,Glyph.Back))ClosePanel();
        }
        void Album() {
            int count=0;for(int i=0;i<Script.Book.Length;i++)if(data.Has(i))count++;
            var r=R(157,33,1286,835);
            TabHeading("回忆手册","收集的手记  "+count+" / 12     ·     读完一章，翻到照片背面看看她写了什么。",r);
            if(Round(1380,95,Glyph.Close,"返回  Esc")){ClosePanel();return;}
            for(int i=0;i<Script.Book.Length;i++) {
                int x=217+(i%4)*299, y=184+(i/4)*219;
                var tile=R(x,y,265,191);
                var ch=Script.Book[i];
                if(data.Has(i)) {
                    bool over=Over(tile);
                    Photo(ch.Art,Shift(tile,0,over?-5:0),(i+1).ToString("00")+"  "+ch.Name,over?0:(i%3-1)*1.6f);
                    if(over)Mark("flower",At(tile.xMax-18,tile.y+12,46,46),Color.white);
                    if(Hit(Pad(tile,4))) {detail=i;Open(Panel.Detail);studio.Request(ch.Art);return;}
                } else if(i<=data.opened) {
                    Card(tile,mint,7);
                    var pic=studio.Thumb(ch.Art);
                    if(pic)Art(pic,R(x+9,y+9,247,132),.65f);
                    Dot(x+132,y+72,33,teal);Icon(Glyph.Play,x+135,y+72,32,snow);
                    Mid(x+132,y+164,252,44,data.started && i==chapter?"继续这一章":"从这里开始",22,ink);
                    if(Hit(tile)){
                        if(data.started && i==chapter && !bookmark.completed){if(isStory)ClosePanel();else Continue(bookmark);}
                        else if(!data.started)StartBook(i);
                        else Ask(1,i,"从《"+ch.Name+"》重新开始？自动进度会更新，手动书签会保留。");
                        return;
                    }
                } else {
                    Shape(tile,C(0xeae7d7),7);
                    Icon(Glyph.Lock,x+132,y+74,35,C(0x96a391));
                    Mid(x+132,y+143,258,37,"第"+Script.Numbers[i]+"章",23,C(0x828f83));
                }
            }
        }
        void Detail() {
            if(photoView) {
                Shape(viewport,C(0x163841));
                Art(studio.Get(Script.Book[detail].Art),viewport);
                if(Round(1526,67,Glyph.Close,"返回手记")||(enableInput&&click&&!used)){photoView=false;Lock();}
                return;
            }
            Spread(detail,false);
            if(Round(1377,166,Glyph.Close,"返回手册")){ClosePanel();return;}
            if(Button(At(644,818,244,63),"看完整插画",false,Glyph.Camera,24)){photoView=true;Lock();return;}
            if(Button(At(961,818,297,63),"重温这一章",true,Glyph.Undo,25)) {
                Ask(1,detail,"从《"+Script.Book[detail].Name+"》重新开始？自动进度会更新，手动书签会保留。");return;
            }
            if(detail>0 && data.Has(detail-1)&&Round(121,444,Glyph.Left,"上一篇")) {detail--;Sound("page");}
            if(detail<Script.Book.Length-1 && data.Has(detail+1)&&Round(1478,444,Glyph.Right,"下一篇")) {detail++;Sound("page");}
        }
        void History() {
            var r=R(261,53,1078,794);
            TabHeading("对白回看",part.Name+"     ·     滚轮或上下键翻阅这一章的对话",r);
            if(Round(1277,111,Glyph.Close,"关闭")){ClosePanel();return;}
            int first=Mathf.Max(0,historyEnd-5);
            for(int i=first;i<=historyEnd;i++) {
                var b=part.Lines[i];
                int y=201+(i-first)*91;
                string s=b.Kind==Turn.Line?data.Read(b.Text):i<bookmark.line&&b.Key>=0?b.Options[Mathf.Clamp(bookmark.flags[b.Key],0,b.Options.Length-1)]:b.Text;
                bool line=b.Kind==Turn.Line;
                string who=line?(b.Who==""?"旁白":b.Who):(b.Kind==Turn.Choose?"选择":"互动");
                Shape(R(318,y+6,119,43),line?(b.Who=="林一禾"?C(0xf7d7c4):mint):C(0xf7e4ae),21);
                Mid(378,y+27,118,45,who,23,ink);
                Label(R(468,y,804,81),s,23,charcoal,TextAnchor.UpperLeft,false,true);
                Shape(R(324,y+81,942,1),C(0xdbcdb5,.66f));
            }
            if(Button(At(520,785,180,54),"更早",false,Glyph.Left,23,false,first>0))historyEnd=Mathf.Max(0,first-1);
            if(Button(At(1080,785,180,54),"更晚",false,Glyph.Right,23,false,historyEnd<bookmark.line))historyEnd=Mathf.Min(bookmark.line,historyEnd+6);
            Mid(800,785,306,54,(first+1)+" – "+(historyEnd+1)+"  /  "+(bookmark.line+1),22,ink);
        }
        void SaveSlot(int i) {
            var copy=bookmark.Clone();
            copy.date=DateTime.Now.ToString("MM.dd  HH:mm");
            data.slots[i]=copy; Save();Say("已夹好第 "+(i+1)+" 枚书签");Sound("page");Lock();
        }
        void Slots() {
            Rect r=R(321,84,958,732);
            TabHeading("书签","自动进度随阅读更新。手动书签只在你选择存入时改变。",r);
            if(Round(1212,146,Glyph.Close,"关闭")){ClosePanel();return;}
            for(int i=0;i<3;i++) {
                int y=238+176*i;
                var b=data.slots[i];
                bool filled=!string.IsNullOrEmpty(b.date);
                Shape(R(377,y,843,153),C(0xe8eddd),20);
                if(filled) {
                    var ch=Script.Book[b.chapter];
                    Art(studio.Thumb(ch.Art),R(396,y+18,207,116));
                    SendText(637,y+29,305,49,(i+1).ToString("00")+"   "+ch.Name,26,ink);
                    SendText(637,y+81,320,37,b.date+"    第 "+(b.line+1)+" 句",21,faint);
                } else {
                    Icon(Glyph.Bookmark,458,y+77,49,C(0x93a99a));
                    SendText(525,y+45,328,54,"空书签    0"+(i+1),26,faint);
                }
                if(isStory && Button(At(1010,y+76,112,51),"存入",false,null,23)) {
                    if(filled)Ask(2,i,"覆盖第 "+(i+1)+" 枚手动书签？"); else SaveSlot(i);return;
                }
                if(Button(At(1140,y+76,112,51),"读取",true,null,23,false,filled)) {
                    if(isStory)Ask(3,i,"读取书签并替换当前自动进度？");else Continue(b);return;
                }
            }
        }
        void Ask(int kind,int which,string text) {
            confirmCase=kind;confirmText=text;confirmID=which;
            parent=panel;Open(Panel.Confirm);
        }
        void Confirm() {
            var rect=At(800,450,660,320);
            Card(rect,paper,25);
            Mark("tape",At(800,290,133,45),C(0xf3cb73),-5);
            Label(R(537,347,526,118),confirmText,27,ink,TextAnchor.MiddleCenter,false,true);
            if(Button(At(663,527,209,60),"取消")){ClosePanel();return;}
            if(Button(At(934,527,209,60),"确定",true)) {
                if(confirmCase==0||confirmCase==1)StartBook(confirmID);
                else if(confirmCase==2){panel=parent;SaveSlot(confirmID);}
                else if(confirmCase==3)Continue(data.slots[confirmID]);
                else if(confirmCase==4){Save();Application.Quit();}
            }
        }
    }
}
