using UnityEngine;
using static UnityEngine.Mathf;

namespace SameWay {
    public sealed partial class Game {
        Stroll.Stop aside;
        float walkSince,checkpoint,stepTime;
        bool wasMoving;
        static readonly string[] chats={
            "我刚才在树底下站了半天，还以为大学里的路都是圆的。",
            "我没占座。只是把书包放在旁边，等一个人来问。",
            "慢点呀。你走一步，我得走一步半。",
            "以前跑八百米，最喜欢最后半圈。现在想多走一圈。",
            "先不告诉你哪家最好吃。好不容易来一趟，得一家一家试。",
            "能不能先别问我冷不冷？我想把今天的事说完。",
            "今天的海是汽水颜色的。陈屿听得出来吗？",
            "你看那边的楼。要是以后我来画，阳台得能放下两把椅子。",
            "学士服的口袋好大。你能摸到我藏在里面的东西吗？",
            "窗帘还没装。今天晚上先拿那张画废的图纸挡一挡吧。",
            "站近一点。悄悄告诉你，我现在手心里全是汗。",
            "明天的菜也一起买了吧。算了，给明天留个出门的借口。",
            "你走里面吧。我怕你等会儿顾着看地图，走进水里。",
            "上回从这儿寄信，寄给了八百公里外的人。"
        };
        bool TravelTick() {
            bool pause=panel!=Panel.None||noUI||aside!=null;
            bool can=exploring&&!blocked&&!pause;
            bool Held(KeyCode a,KeyCode b)=>Input.GetKey(a)||Input.GetKey(b);
            Vector2 input=Vector2.zero;
            if(can){
                input=V((Held(KeyCode.D,KeyCode.RightArrow)?1:0)-(Held(KeyCode.A,KeyCode.LeftArrow)?1:0),
                    (Held(KeyCode.W,KeyCode.UpArrow)?1:0)-(Held(KeyCode.S,KeyCode.DownArrow)?1:0));
            }
            var found=walk.Tick(input,Held(KeyCode.LeftShift,KeyCode.RightShift),Time.unscaledDeltaTime,pause,data.lowMotion,
                reading&&!textDone?beat.Who:"");
            if(!can)return false;
            bool moving=walk.Velocity>.08f;
            if(moving&&Now>=stepTime){
                stepTime=Now+(walk.Velocity>4.4f?.205f:.296f);
                Sound("walk",.46f);
            }
            if(moving&&Now>checkpoint||!moving&&wasMoving){Save();checkpoint=Now+.53f;}
            wasMoving=moving;
            if(Gathering)GatherPrints();
            if(found==null)return false;
            Visit(found);return true;
        }
        void ToggleWalk() {
            if(visiting){LeaveTrip();return;}
            if(exploring) {
                if(walk.Main!=null){Aim(walk.Main);return;}
                walk.Position(bookmark);
                Prepare();showWhole=true;Lock();return;
            }
            if(!isStory||hand)return;
            auto=false;walkSince=Now;
            walk.Begin(bookmark,true,!walk.Active);
            walk.Position(bookmark);Save();Lock();
        }
        void Visit(Stroll.Stop s) {
            if(s==null)return;
            if(Gathering&&s==walk.Main){SeekPrint();return;}
            walk.StopMoving();walk.Position(bookmark);
            if(s.Side) {
                data.found|=1<<s.Index;
                aside=s;Sound("tap");Save();Lock(.16f);return;
            }
            bookmark.pathDone|=1<<bookmark.line;
            if(!walk.Solo)walk.LookAtHer();
            Sound("page",.7f);
            entered=Now;
            Prepare();
            Lock(.21f);
        }
        void Aim(Stroll.Stop s) {
            if(s==null)return;
            if(Gathering&&s==walk.Main){SeekPrint();return;}
            if(walk.Close(s)){Visit(s);return;}
            if(!walk.Go(s.Stand,s))Say("换个方向靠近看看");
            else Sound("tap",.54f);
        }
        void SmallTalk() {
            if(!walk.Solo && (walk.Feet-walk.Companion).sqrMagnitude>5.29f){
                walk.Go(walk.Companion);return;
            }
            walk.StopMoving();walk.LookAtHer();
            aside=new Stroll.Stop(walk.Solo?walk.Player:"林一禾",0,0,1,chats[walk.Room]);
            Sound("tap",.66f);Lock();
        }
        void WalkControls() {
            if(Input.GetKeyDown(KeyCode.H)){noUI=true;walk.StopMoving();Lock();return;}
            if(Input.GetKeyDown(KeyCode.G)||visiting&&pressed){FindExtra();return;}
            if(Input.GetKeyDown(KeyCode.Q)){SmallTalk();return;}
            if(Input.GetKeyDown(KeyCode.E)) {
                var s=walk.Closest();
                if(s!=null)Visit(s);
                else if(!walk.Solo && (walk.Feet-walk.Companion).sqrMagnitude<3.452f)SmallTalk();
                else Say("走近带标记的人或物，再按 E");
                return;
            }
            if(pressed) {
                if(walk.Main!=null)Aim(walk.Main);
                else ToggleWalk();
            }
        }
        void Landmark() {
            if(walk.Room==0) {
                Vector2 c=walk.Pixel(V(.25f,3.824f),2.944f);
                if(c.y>46 && c.y<780) {
                    float s=(walk.Pixel(V(.25f,3.82f),3.959f)-c).magnitude;
                    var m=GUI.matrix;
                    GUIUtility.RotateAroundPivot(6.3f,Px(c));
                    Mid(c.x,c.y,3.108f*s,s,"栖 湾 大 学",RoundToInt(s*.487f),C(0xffecac),true);
                    GUI.matrix=m;
                }
            }
        }
        void SideStory() {
            Shape(viewport,C(0x193640,.17f));
            Mark("paper",R(295,633,1010,208),C(0xfff9e8,.98f));
            Mark("tape",At(428,641,132,41),C(0xf4ce77),-7);
            Mark(aside.Side?"gleam":"flower",At(370,691,37,37),aside.Side?rust:Color.white);
            SendText(399,655,460,67,aside.Action,32,teal,true);
            if(aside.Side)Label(R(798,672,440,39),"路边小事    "+TotalFound()+" / 28",22,rust,TextAnchor.MiddleRight);
            Label(R(359,725,884,86),aside.Line,27,charcoal,TextAnchor.UpperLeft,false,true);
            Mark("plane",At(1233,802,40,36),Color.white,5*Pulse());
        }
        int TotalFound() {
            int n=0;
            for(int i=0;i<28;i++)if((data.found&(1<<i))!=0)n++;
            return n;
        }
        bool OnPerson(Vector2 feet) {
            var p=walk.Pixel(feet,.987f);
            return Hit(At(p.x,p.y,124,192));
        }
        void WalkHUD() {
            var current=walk.Main;
            bool roam=current==null;
            var goal=Gathering?"捡回风吹走的照片   "+PrintCount()+" / 4":roam?"自由走走":current.Action;
            bool arrived=!Gathering&&walk.Close(current);
            float w=Max(354,(goal.Length+walk.Location.Length)*25+116);
            var bar=At(800,63,w,60);
            Card(bar,Fade(snow,.957f),30,.096f);
            Icon(Glyph.Map,bar.x+34,63,29,teal);
            Mid(820,63,w-67,55,walk.Location+"   /   "+goal,24,ink);
            if(!roam&&Hit(bar)){Aim(current);return;}
            if(walk.Moving){
                var p=walk.Pixel(walk.End,.044f);
                for(int i=0;i<13;i++){
                    float a=i*PI*2/13+spin*.477f;
                    Dot(p.x+Cos(a)*29,p.y+Sin(a)*16,3.35f,snow);
                }
            }
            var player=walk.Pixel(walk.Feet,2.226f);
            if(player.y>=103) {
                float y=player.y-3+Pulse(4)*3;
                if(!arrived&&(Now-walkSince<3.85f||walk.Room==6)) {
                    Shape(At(player.x,y-24,104,36),C(0x194f52,.89f),18);
                    Mid(player.x,y-24,104,36,walk.Player,21,snow);
                }
                Rule(player.x-8,y,player.x,y+7,4,teal);Rule(player.x,y+7,player.x+8,y,4,teal);
            }
            foreach(var stop in walk.Extras){
                bool checkedOnce=(data.found&(1<<stop.Index))!=0;
                var v=walk.Pixel(stop.At,stop.Height+.23f);
                if(v.y<111||v.y>792||v.x<24||v.x>1576)continue;
                var r=At(v.x,v.y,66,75);
                bool focus=Over(r)||walk.Close(stop);
                float y=v.y+3*Pulse(4);
                Dot(v.x,y+3,19,C(0x644732,.18f));Dot(v.x,y,19,checkedOnce?teal:paper);
                if(checkedOnce)Icon(Glyph.Check,v.x,y,22,snow);
                else Mark("gleam",At(v.x,y,27,27),C(0xe58937),spin*17);
                if(focus) {
                    float width=stop.Action.Length*22+50;
                    var a=At(Clamp(v.x,width*.5f+18,1582-width*.5f),y-49,width,41);
                    Card(a,paper,18);Label(a,stop.Action,21,ink);
                }
                if(Hit(r)){Aim(stop);return;}
            }
            if(Gathering)PrintMarkers();
            else if(!roam){
                var p=walk.Pixel(current.At,current.Height+.206f);
                var q=walk.Pixel(current.At,.052f);
                bool first=chapter==0&&bookmark.line==0;
                string words=arrived?"E   "+current.Action:!string.IsNullOrEmpty(current.Line)?current.Line:current.Action;
                float width=Max(137,words.Length*23+56);
                float x=Clamp(p.x,42+width*.5f,1558-width*.5f), y=Clamp(p.y-36+3*Pulse(3),137,730);
                var area=At(x,y,width,53);
                bool hot=Over(area);
                Card(area,arrived||hot?teal:paper,26,.172f);
                Mid(x,y,width-18,48,words,23,arrived||hot?snow:ink);
                Dot(x,y+33,6,arrived?teal:paper);Dot(x,y+45,3.78f,arrived?teal:paper);
                for(int i=0;i<17;i++) {
                    float a=i*.3696f+spin*.52f;
                    Dot(q.x+45*Cos(a),q.y+22*Sin(a),3.13f,Fade(paper,.95f));
                }
                if(Hit(Pad(area,7))||Hit(R(p.x-61,Min(p.y,q.y),122,Abs(q.y-p.y)+27))||Hit(At(q.x,q.y,142,88))){
                    Aim(current);return;
                }
                if(first&&Now-walkSince<7&&!arrived&&!walk.Moving) {
                    var p2=walk.Pixel(walk.Feet,.012f);
                    var distance=q-p2;
                    if(distance.magnitude>247)for(int i=0;i<5;i++) {
                        var v=p2+distance.normalized*(78+i*19+Repeat(spin*37,19));
                        Dot(v.x,v.y,4.76f,Fade(snow,.94f-i*.098f));
                    }
                }
            }
            var closest=walk.Closest();
            string hint=visiting?"空格  寻找小事":roam?"Tab  回到故事":arrived?"E   "+current.Action:walk.Moving?"正在走过去":Gathering?"空格  去捡照片":"空格  前往目标";
            float hw=Max(231,hint.Length*23+74);
            var action=At(1350,827,hw,60);
            if(Button(action,hint,true,roam?Glyph.Back:Glyph.Next,23)){
                if(visiting)FindExtra();else if(roam)ToggleWalk();else Aim(current);return;
            }
            var h=R(52,800,713,57);
            Shape(h,C(0x173e44,.852f),28);
            Mid(404,828,674,54,"WASD / 方向键 移动     E 互动     Shift 快走     点击地面寻路",21,snow);
            if(closest!=null && closest.Side) {
                if(Button(At(948,827,300,57),"E  "+closest.Action,false,null,22)){Visit(closest);return;}
            } else if(!walk.Solo&&(walk.Companion-walk.Feet).sqrMagnitude<5.29f&&!arrived) {
                if(Button(At(898,827,191,55),"Q  聊聊天",false,Glyph.Heart,21)){SmallTalk();return;}
            }
            if(!enableInput||used)return;
            if(!walk.Solo&&OnPerson(walk.Companion)){SmallTalk();return;}
            if(click&&mouse.y>100&&mouse.y<794) {
                walk.Go(walk.GroundAt(Input.mousePosition));used=true;
            }
        }
    }
}
