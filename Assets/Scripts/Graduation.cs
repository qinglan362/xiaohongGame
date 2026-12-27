using UnityEngine;
using static UnityEngine.Mathf;

namespace SameWay {
    public sealed partial class Game {
        static readonly Vector2[] LostPrints={
            new Vector2(-1.76f,-2.625f), new Vector2(-4.91f,-.56f),
            new Vector2(1.636f,1.164f), new Vector2(5.787f,-1.377f)
        };
        bool Gathering=>exploring&&!visiting&&walk.Main!=null&&chapter==8&&bookmark.line==6&&(bookmark.picked&15)!=15;
        bool Missing(int i)=>(bookmark.picked&(1<<i))==0;
        int PrintCount() {
            int count=0;
            for(int i=0;i<LostPrints.Length;i++)if(!Missing(i))count++;
            return count;
        }
        void GatherPrints() {
            for(int i=0;i<LostPrints.Length;i++) {
                if(!Missing(i)||(walk.Feet-LostPrints[i]).sqrMagnitude>.76f)continue;
                bookmark.picked|=1<<i;
                Sound("page",.63f);Save();
                if(!Gathering)Say("四张都在。去长椅上把它们放回相册吧。");
            }
        }
        void SeekPrint() {
            int nearest=-1;float distance=float.MaxValue;
            for(int i=0;i<LostPrints.Length;i++) {
                if(!Missing(i))continue;
                float d=(walk.Feet-LostPrints[i]).sqrMagnitude;
                if(d<distance){nearest=i;distance=d;}
            }
            if(nearest>=0){walk.Go(LostPrints[nearest]);Sound("tap",.48f);}
        }
        void PrintMarkers() {
            for(int i=0;i<LostPrints.Length;i++) {
                if(!Missing(i))continue;
                var p=walk.Pixel(LostPrints[i],.12f);
                var c=new Vector2(Clamp(p.x,79,1521),Clamp(p.y,186,754));
                float y=c.y-14+4*Sin(spin*3.7f+i);
                var r=At(c.x,y,91,65);
                if(!data.lowMotion&&Over(Pad(r,9)))r=Pad(r,6);
                var m=GUI.matrix;
                GUIUtility.RotateAroundPivot((i%2==0?-9:7)+3*Sin(spin*2+i*2),Px(r.center));
                Card(r,snow,3,.23f);
                var slot=R(r.x+5,r.y+5,r.width-10,r.height-17);
                var tex=studio.Thumb(TimelineNames[i]);
                if(tex)Art(tex,slot);else Shape(slot,mint);
                GUI.matrix=m;
                Mark("gleam",At(c.x+37,y-28,28,28),C(0xffbe40),10*Pulse());
                if(Hit(Pad(r,14))){walk.Go(LostPrints[i]);Sound("tap",.48f);return;}
            }
        }
    }
}
