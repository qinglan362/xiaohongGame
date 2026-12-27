using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static SameWay.Model;
using Object=UnityEngine.Object;

namespace SameWay {
    internal sealed partial class Stroll {
        readonly Camera cam;
        readonly Material mat,soft;
        Footpath ground;
        readonly List<Stop> extras=new List<Stop>();
        readonly List<Vector2> route=new List<Vector2>(),trail=new List<Vector2>();
        readonly List<Drifter> motion=new List<Drifter>();
        GameObject root;
        Doll hero,friend;
        Vector2 pos,mate,face,otherFace;
        Vector2 markA,markB;
        bool steppingAside;
        int zone=-1,line,branch;
        Vector3 focus;
        float zoom,clock,progress,tapAge;
        bool active,near,lowMotion;
        Transform parasol,caseHandle;
        bool firstFrame;
        Stop target;
        public Stop Main {get;private set;}
        public bool Walking {get;private set;}
        public bool Active=>active;
        public bool Moving=>route.Count!=0;
        public bool Destination=>target!=null;
        public IList<Stop> Extras=>extras;
        public Vector2 Feet=>pos;
        public Vector2 Companion=>mate;
        public Vector2 End=>route.Count==0?pos:route[route.Count-1];
        public float Velocity {get;private set;}
        public float Clock=>clock;
        public int Room=>zone;
        public bool Close(Stop point) => point!=null && (pos-point.Stand).sqrMagnitude<point.Range*point.Range;
        public Vector2 FocusPoint=>Main==null?mate:Main.Stand;
        public Stroll(Camera camera) {
            cam=camera;
            mat=new Material(Shader.Find("SameWay/Harbor"));
            soft=new Material(Shader.Find("SameWay/Shade"));
        }
        public void Hide() {
            if(root)root.SetActive(false);active=false;Walking=false;
            StopMoving();
        }
        void Clear() {
            if(root) {
                root.SetActive(false);
                foreach(var f in root.GetComponentsInChildren<MeshFilter>(true))Object.Destroy(f.sharedMesh);
                Object.Destroy(root);root=null;
            }
            zone=-1;target=Main=null;
            parasol=caseHandle=null;
            motion.Clear();extras.Clear();trail.Clear();route.Clear();
        }
        public void Dispose() {Clear();Object.Destroy(mat);Object.Destroy(soft);}
        public void StopMoving() {route.Clear();target=null;}
        public void Position(Bookmark b) {
            if(!active || !root || zone!=Section(b.chapter,b.line))return;
            b.room=zone+1;b.px=pos.x;b.pz=pos.y;b.gx=mate.x;b.gz=mate.y;
        }
        public void Begin(Bookmark b,bool free,bool reset=false) {
            int next=Section(b.chapter,b.line);
            bool rebuild=!root||next!=zone||(next==12&&branch!=b.flags[0]);
            bool wake=!active||rebuild||reset;
            if(rebuild) {
                Clear();
                zone=next;branch=b.flags[0];
                root=new GameObject("一起走 · "+Places[zone]);
                ground=new Footpath();
                BuildPlace();
                ground.Bake();
                hero=new Doll(root.transform,mat,soft,zone==6,b.chapter);
                friend=Solo?null:new Doll(root.transform,mat,soft,true,b.chapter);
                foreach(var e in extras)e.Stand=ground.Floor(e.At);
                CheckPaths();
            }
            if(rebuild||reset) {
                bool restore=b.room==zone+1;
                pos=ground.Floor(restore?new Vector2(b.px,b.pz):Spawn(zone,branch));
                mate=ground.Floor(restore?new Vector2(b.gx,b.gz):InitiallyTogether?pos+new Vector2(.92f,.17f):Standby(zone));
                face=new Vector2(.53f,-.88f);otherFace=new Vector2(-.55f,-.77f);
                trail.Clear();clock=1.94f;progress=0;
            }
            bool wasWalking=Walking;
            line=b.line;
            root.SetActive(true);active=true;
            Walking=free;
            StopMoving();
            Main=free?Task(b.chapter,line,b.flags):null;
            if(Main!=null && (b.pathDone&(1<<line))!=0)Main=null;
            if(Main!=null)Main.Stand=ground.Floor(Main.At);
            if(zone==2)UpdateParasol();
            if(wake||wasWalking!=Walking)tapAge=0;
            firstFrame=wake;near=false;Velocity=0;
            steppingAside=false;
            if(!Walking&&friend!=null&&(mate-pos).magnitude<3.5f){StagePair();LookAtHer();}
            Pose(0,0,.02f,false,false);
            CameraStep(.02f);
            firstFrame=false;
        }
        void CheckPaths() {
            var start=ground.Floor(Spawn(zone,branch));
            int c=zone==12?0:zone==13?6:zone;
            var paths=new List<Vector2>();
            foreach(var p in extras)Check(start,p,paths);
            for(int i=0;i<Script.Book[c].Lines.Count;i++) {
                if(Section(c,i)!=zone)continue;
                foreach(int option in new[]{0,1}) {
                    int[] flags=new int[Script.Keys];
                    flags[0]=flags[4]=flags[14]=option;
                    var point=Task(c,i,flags);
                    if(point!=null)Check(start,point,paths);
                }
            }
        }
        void Check(Vector2 source,Stop s,List<Vector2> path) {
            if(!ground.Route(source,s.At,path))Debug.LogError("Unreachable: "+Location+" / "+s.Action);
            if(Vector2.Distance(ground.Floor(s.At),s.At)>1.3f)Debug.LogWarning("Stand too far: "+Location+" / "+s.Action);
        }
        public Stop Closest() {
            if(Close(Main))return Main;
            Stop best=null;float d=99;
            foreach(var s in extras) {
                float f=(pos-s.Stand).magnitude;
                if(f<d && Close(s)){best=s;d=f;}
            }
            return best;
        }
        public void LookAtHer() {
            Vector2 dir=(mate-pos).normalized;
            if(dir.sqrMagnitude<.01f)dir=Vector2.right;
            face=(dir+Vector2.down*.96f).normalized;
            otherFace=(-dir+Vector2.down*.96f).normalized;
        }
        // Face each other across the shot, even when the player approached from below.
        // Keep the adjustment on walkable ground and animate both actors into place.
        void StagePair() {
            var right=zone==10?Vector2.right:new Vector2(.9816f,.1908f);
            var up=new Vector2(-right.y,right.x);
            var center=(pos+mate)*.5f;
            float best=float.MaxValue;
            float sign=Vector2.Dot(mate-pos,right)<0?-1:1;
            markA=pos;markB=mate;
            for(int k=0;k<4;k++)for(int j=-3;j<=3;j++)for(int i=-3;i<=3;i++){
                var mid=center+right*(i*.245f)+up*(j*.227f);
                float offset=k==0?.13f:k==1?-.22f:k==2?.31f:0;
                var delta=right*(sign*(k==3?.609f:.787f))+up*offset;
                var a=mid-delta;var b=mid+delta;
                float cost=(a-pos).sqrMagnitude+(b-mate).sqrMagnitude+(k==3?1.13f:0);
                if(cost>=best || !ground.Direct(pos,a)||!ground.Direct(mate,b)||!ground.Direct(a,b))continue;
                best=cost;markA=a;markB=b;
            }
            steppingAside=true;
        }
        public bool Go(Vector2 p,Stop item=null) {
            target=item;
            if(!ground.Route(pos,item==null?p:item.Stand,route)){
                StopMoving();return false;
            }
            tapAge=0;
            return true;
        }
        public Vector2 GroundAt(Vector3 screen) {
            Ray ray=cam.ScreenPointToRay(screen);
            var hit=ray.origin+ray.direction*(-ray.origin.y/ray.direction.y);
            return new Vector2(hit.x,hit.z);
        }
        public Vector2 Pixel(Vector2 p,float y=0) {
            var v=cam.WorldToScreenPoint(P(p.x,Height(p)+y,p.y));
            float s=Min(Screen.width/1600f,Screen.height/900f);
            return new Vector2(800+(v.x-Screen.width*.5f)/s,450-(v.y-Screen.height*.5f)/s);
        }
        public float Height(Vector2 p) {
            if(zone==12 && Abs(p.y)<1.48f)return .434f*Cos(p.y/1.48f*PI*.5f);
            return .026f;
        }
        static Vector2 Follow(Vector2 p,List<Vector2> walk,float distance) {
            while(walk.Count>0 && distance>0) {
                float d=Vector2.Distance(p,walk[0]);
                if(d>distance)return Vector2.MoveTowards(p,walk[0],distance);
                p=walk[0];walk.RemoveAt(0);distance-=d;
            }
            return p;
        }
        float WalkWithMe(float dt,float speed) {
            if(friend==null)return 0;
            var before=mate;
            float apart=(mate-pos).magnitude;
            if(steppingAside&&!Walking) {
                mate=Vector2.MoveTowards(mate,markB,dt*3.62f);
            } else if(Together && Walking) {
                var desired=pos+(mate-pos).normalized*1.013f;
                if(apart<.91f) {
                    var along=(mate-pos).normalized;
                    if(along.sqrMagnitude<.01f)along=Vector2.right;
                    var shift=ground.Slide(mate,along*(1.11f-apart));
                    if((pos-shift).magnitude<.77f)shift=ground.Slide(mate,new Vector2(-along.y,along.x)*.56f);
                    mate=Vector2.MoveTowards(mate,shift,dt*3.5f);
                } else if(apart>1.085f) {
                    if(ground.Direct(mate,pos)) {
                        trail.Clear();
                        var tangent=new Vector2(face.y,-face.x);
                        if(Vector2.Dot(tangent,mate-pos)<0)tangent=-tangent;
                        var together=pos+tangent*.948f-face*.332f;
                        if(ground.Direct(mate,together)&&Walking&&speed>.2f&&apart<2.25f)desired=together;
                        mate=Vector2.MoveTowards(mate,desired,dt*Max(3.23f,speed+.38f));
                    }else {
                        if(trail.Count==0||(trail[trail.Count-1]-pos).magnitude>.76f)ground.Route(mate,pos,trail);
                        mate=Follow(mate,trail,dt*Max(3.61f,speed+.67f));
                    }
                }
            }
            float v=(mate-before).magnitude/Max(.001f,dt);
            if(v>.2f)otherFace=(mate-before).normalized;
            else if(apart<3.4f)otherFace=((pos-mate).normalized+Vector2.down*.6f).normalized;
            else otherFace=new Vector2(-.53f,-1);
            return v;
        }
        public Stop Tick(Vector2 input,bool fast,float dt,bool paused,bool less,string speaker) {
            if(!active)return null;
            lowMotion=less;
            if(paused){CameraStep(0);return null;}
            dt=Min(.09f,dt);clock+=dt;tapAge+=dt;
            Vector2 start=pos;
            if(Walking) {
                float stride=fast?5.46f:3.65f;
                if(input.sqrMagnitude>.01f) {
                    StopMoving();
                    var horizontal=cam.transform.right;
                    Vector2 right=new Vector2(horizontal.x,horizontal.z).normalized;
                    var direction=(right*input.x+new Vector2(-right.y,right.x)*input.y).normalized;
                    var next=ground.Slide(pos,direction*dt*stride);
                    if(Solo||Together||(next-mate).magnitude>=1.07f||(next-mate).sqrMagnitude>(pos-mate).sqrMagnitude)pos=next;
                    face=direction;
                }else if(route.Count>0){
                    pos=Follow(pos,route,dt*stride);
                    if((pos-start).sqrMagnitude>.00001f)face=(pos-start).normalized;
                }
            } else if(steppingAside)pos=Vector2.MoveTowards(pos,markA,dt*3.62f);
            Velocity=Vector2.Distance(start,pos)/Max(dt,.001f);
            progress+=Velocity*dt;
            float other=WalkWithMe(dt,Velocity);
            if(!Walking&&!Solo&&Vector2.Distance(mate,pos)<2.5f)LookAtHer();
            near=Walking && Close(Main);
            Pose(Velocity,other,dt,speaker==Player,speaker=="林一禾"&&!Solo);
            CameraStep(dt);UpdateMotion(dt);
            float stopAt=target!=null&&!Solo&&(target.At-mate).sqrMagnitude<.195f?1.40f:.973f;
            if(target!=null && Walking && (route.Count==0||Vector2.Distance(target.Stand,pos)<Min(target.Range*.965f,stopAt))){
                var s=target;StopMoving();
                if(Close(s))return s;
            }
            return null;
        }
        void Pose(float a,float b,float dt,bool say,bool answer) {
            hero.Pose(pos,Height(pos),face,a,clock,dt,say,lowMotion,false,firstFrame);
            if(friend!=null)friend.Pose(mate,Height(mate),otherFace,b,clock,dt,answer,lowMotion,Walking&&!Together&&zone!=5&&zone!=10&&!near,firstFrame);
            if(caseHandle!=null) {
                var p=mate+new Vector2(.65f,.12f);
                caseHandle.localPosition=P(p.x,Height(p),p.y);
            }
            if(parasol!=null) {
                var p=(pos+mate)*.5f;
                parasol.localPosition=P(p.x+.13f,2.26f,p.y+.405f);
                parasol.localRotation=Quaternion.Euler(24,1.6f*Sin(clock),-5);
            }
        }
        void CameraStep(float dt) {
            bool moving=Walking;
            var center=pos;
            if(!Solo) {
                var to=mate-pos;
                if(!moving && to.magnitude<5.5f)center+=to*.5f;
                else if(moving)center+=Vector2.ClampMagnitude(to*.14f,.65f);
            }
            if(Main!=null && moving)center+=Vector2.ClampMagnitude((Main.Stand-pos)*.322f,2.71f);
            var desired=P(Clamp(center.x,-4.08f,4.08f),moving?1.056f:.39f,Clamp(center.y,-2.54f,2.34f));
            float size=moving?4.79f:3.36f;
            if(zone==0 && moving && line==0) {size=5.116f;desired.z=Max(-.32f,desired.z);desired.y=1.52f;}
            if(moving && Main!=null)size=Max(size,Min(5.34f,4.1f+(Main.Stand-pos).magnitude*.104f));
            if(zone==10 && moving)size=4.94f;
            if(zone==12 && moving)size=4.91f;
            if(!moving && Abs(center.x)>5.7f)desired.x=Clamp(center.x,-5.45f,5.45f);
            float t=firstFrame||lowMotion?1:1-Exp(-dt*5.78f);
            focus=Vector3.Lerp(focus,desired,t);zoom=Lerp(zoom,size,t);
            cam.orthographicSize=zoom*Max(1,1.77778f/cam.aspect);
            cam.transform.rotation=Quaternion.Euler(24+11*Clamp01((zoom-3.36f)/1.2f),zone==10?0:zone==12?-14:-11,0);
            cam.transform.position=focus-cam.transform.forward*41;
        }
    }
}
