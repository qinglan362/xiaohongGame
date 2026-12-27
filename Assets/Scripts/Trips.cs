using UnityEngine;

namespace SameWay {
    public sealed partial class Game {
        // Trips share the scenery, keepsakes and actors but have their own unsaved position.
        static readonly string[] TripArt={"gate","library","rain","track","market","snow","post","plans","grad","home","vows","after","bridge","post"};
        static readonly int[] TripOrder={0,12,1,2,3,4,5,6,13,7,8,9,10,11};
        static readonly int[] TripLines={7,9,10,13,3,12,4,6,3,5,8,6,19,11};
        void Trips() {
            TabHeading("校园漫步","选一处走走，不改变故事进度。每个地方都藏了两件路边小事。     已发现  "+TotalFound()+" / 28",R(112,34,1376,830));
            if(Round(1410,94,Glyph.Close,"返回  Esc")){ClosePanel();return;}
            for(int i=0;i<TripOrder.Length;i++){
                int id=TripOrder[i];
                var tile=R(165+i%5*258,183+i/5*219,238,185);
                bool hot=Over(tile);
                var t=Shift(tile,0,hot?-6:0);
                Photo(TripArt[id],t,Stroll.Places[id],hot?0:(i%3-1)*1.12f);
                int mask=(data.found>>(2*id))&3;
                float u=t.xMax-42, v=t.y+31;
                Shape(At(u,v,55,30),Fade(ink,.84f),15);
                for(int j=0;j<2;j++) {
                    if((mask&(1<<j))!=0)Icon(Glyph.Check,u-11+22*j,v,18,snow);
                    else Mark("gleam",At(u-11+22*j,v,17,17),C(0xffcf6e));
                }
                if(hot)Mark("flower",At(t.x+14,t.y+12,44,44),Color.white);
                if(Hit(Pad(tile,4))){ChooseTrip(id);return;}
            }
            Icon(Glyph.Map,1316,656,42,teal);
            Mid(1316,711,245,41,"按空格寻找小事",24,teal);
            Mid(1316,757,252,41,"Tab  换个地方",22,faint);
        }
        void ChooseTrip(int place) {
            int c=place==12?0:place==13?6:place;
            excursion=new Bookmark{chapter=c,line=TripLines[place],pathDone=-1,flags=(int[])data.now.flags.Clone()};
            screen=ScreenMode.Story;panel=Panel.None;noUI=auto=wasMoving=false;aside=null;
            town.Hide();studio.Cue(part.Music,place==2,false);
            walk.Begin(bookmark,true,true);
            walkSince=entered=Now;
            Sound("page");Lock(.25f);
        }
        void LeaveTrip() {
            Save();GoCover();Open(Panel.Trips);
        }
        void FindExtra() {
            Stroll.Stop nearest=null;
            float score=float.MaxValue;
            foreach(var item in walk.Extras) {
                float d=Vector2.Distance(item.Stand,walk.Feet);
                if((data.found&(1<<item.Index))!=0)d+=100f;
                if(walk.Close(item) && (data.found&(1<<item.Index))!=0)d+=40f;
                if(d<score){score=d;nearest=item;}
            }
            Aim(nearest);
        }
    }
}
