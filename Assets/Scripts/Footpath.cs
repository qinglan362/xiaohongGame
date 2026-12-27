using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace SameWay {
    // All coordinates here are metres in the x,z plane. Props and their collision
    // boundaries are placed together, including the stretches of open water.
    internal sealed class Footpath {
        const int W=91,H=55;
        const float Step=.20f;
        readonly List<Rect> walls=new List<Rect>();
        readonly bool[] open=new bool[W*H];
        readonly int[] prev=new int[W*H],queue=new int[W*H];
        Rect area=new Rect(-8.0f,-4.44f,16,8.24f);
        static Vector2 Node(int k)=>new Vector2((k%W-W/2)*Step,(k/W-H/2)*Step);
        public void Limit(float x,float z,float w,float h) {area=new Rect(x,z,w,h);}
        public void Block(float x,float z,float w,float h,float margin=.25f) {
            walls.Add(new Rect(x-w*.5f-margin,z-h*.5f-margin,w+margin*2,h+margin*2));
        }
        public bool Clear(Vector2 p) {
            if(!area.Contains(p))return false;
            for(int i=0;i<walls.Count;i++)if(walls[i].Contains(p))return false;
            return true;
        }
        public void Bake() {for(int i=0;i<open.Length;i++)open[i]=Clear(Node(i));}
        int Nearest(Vector2 p) {
            float d=float.MaxValue;int result=-1;
            for(int i=0;i<open.Length;i++){
                if(!open[i])continue;
                float dist=(Node(i)-p).sqrMagnitude;
                if(dist<d){result=i;d=dist;if(d<.001f)break;}
            }
            if(result<0)throw new Exception("Scene has no accessible floor");
            return result;
        }
        public Vector2 Floor(Vector2 p)=>Clear(p)?p:Node(Nearest(p));
        public bool Direct(Vector2 a,Vector2 b) {
            if(!Clear(b))return false;
            int steps=CeilToInt((b-a).magnitude/.09f);
            for(int i=1;i<steps;i++)if(!Clear(Vector2.Lerp(a,b,i/(float)steps)))return false;
            return true;
        }
        public Vector2 Slide(Vector2 pos,Vector2 delta) {
            int n=Max(1,CeilToInt(delta.magnitude/.068f));delta/=n;
            for(int i=0;i<n;i++) {
                if(Clear(pos+delta)){pos+=delta;continue;}
                var a=pos+new Vector2(delta.x,0);
                var b=pos+new Vector2(0,delta.y);
                if(Clear(a)&&(!Clear(b)||Abs(delta.x)>Abs(delta.y)))pos=a;
                else if(Clear(b))pos=b;
            }
            return pos;
        }
        static readonly int[] adjacent={-1,1,-W,W,-W-1,-W+1,W-1,W+1};
        // Breadth first routing over a small grid, followed by line-of-sight smoothing.
        public bool Route(Vector2 from,Vector2 target,List<Vector2> path) {
            path.Clear();target=Floor(target);
            if(Direct(from,target)){path.Add(target);return true;}
            int start=Nearest(from),end=Nearest(target),front=0,tail=1;
            for(int i=0;i<prev.Length;i++)prev[i]=-1;
            queue[0]=start;prev[start]=start;
            while(front<tail && prev[end]<0){
                int a=queue[front++];
                for(int j=0;j<adjacent.Length;j++){
                    int k=a+adjacent[j];
                    if(k<0 || k>=open.Length || prev[k]>=0 || !open[k])continue;
                    if(j>=4&&(!open[k%W+a/W*W]||!open[a%W+k/W*W]))continue;
                    prev[k]=a;queue[tail++]=k;
                }
            }
            if(prev[end]<0)return false;
            int amount=0;
            for(int k=end;k!=start;k=prev[k])queue[amount++]=k;
            var here=from;
            for(int i=amount-1;i>=0;){
                int j=0;
                while(j<i&&!Direct(here,Node(queue[j])))j++;
                var next=Node(queue[j]);
                if(!Direct(here,next))return false;
                path.Add(next);here=next;i=j-1;
            }
            if((here-target).sqrMagnitude>.0002f)path.Add(target);
            if(path.Count==0)path.Add(target);
            return true;
        }
    }
}
