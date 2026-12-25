using System.Collections.Generic;
using UnityEngine;

namespace SameWay {
    public sealed partial class Game {
        enum Glyph { Play,Book,Settings,Next,Back,Close,Volume,Mute,Full,Menu,History,Home,Hide,Pause,Check,Bookmark,Lock,Heart,Camera,Mail,Music,Map,Plus,Minus,House,Undo,Page,Wave,Info,Pencil,Right,Left }
        static Color C(uint rgb,float opacity=1f) => new Color((rgb>>16&255)/255f,(rgb>>8&255)/255f,(rgb&255)/255f,opacity);
        static Color Fade(Color c,float a) {c.a*=a;return c;}
        static readonly Color teal=C(0x2B7873), ink=C(0x264F51), charcoal=C(0x293F43), rust=C(0xAA502F), paper=C(0xFFF9E9), snow=C(0xFFFDF5), honey=C(0xF5BE5F), mint=C(0xDCEDE2), faint=C(0x587878), plum=C(0x553E42);
        static Rect R(float x,float y,float w,float h)=>new Rect(x,y,w,h);
        static Rect At(float x,float y,float w,float h)=>new Rect(x-w/2,y-h/2,w,h);
        static Vector2 V(float x,float y)=>new Vector2(x,y);
        static Rect Pad(Rect r,float p)=>R(r.x-p,r.y-p,r.width+p*2,r.height+p*2);
        static Rect Shift(Rect r,float x,float y)=>R(r.x+x,r.y+y,r.width,r.height);
        static float Ease(float n)=>Mathf.SmoothStep(0,1,Mathf.Clamp01(n));
        Dictionary<string,Texture2D> paints=new Dictionary<string,Texture2D>();
        Font pen,brush;
        GUIStyle label;
        readonly GUIContent content=new GUIContent();
        float scale,x0,y0,opacity=1;
        Rect viewport;
        Vector2 mouse,pressAt;
        bool click,held,down,pressed,used,enableInput,dragging;
        int key;
        float spin => data.lowMotion?0:Time.unscaledTime;
        float Pulse(float hz=2.5f) => Mathf.Sin(spin*hz);
        void Dimensions() {
            scale=Mathf.Max(.01f,Mathf.Min(Screen.width/1600f,Screen.height/900f));
            x0=(Screen.width-1600*scale)*.5f; y0=(Screen.height-900*scale)*.5f;
            viewport=R(-x0/scale,-y0/scale,Screen.width/scale,Screen.height/scale);
        }
        Rect Px(Rect r)=>R(x0+scale*r.x,y0+scale*r.y,r.width*scale,r.height*scale);
        Vector2 Px(Vector2 v)=>V(x0+scale*v.x,y0+scale*v.y);
        void Pens() {
            pen=Resources.Load<Font>("Fonts/RiverPen");
            brush=Resources.Load<Font>("Fonts/RiverBrush");
            foreach(var t in Resources.LoadAll<Texture2D>("Ink"))paints[t.name]=t;
        }
        void Label(Rect r,string text,int size,Color col,TextAnchor align=TextAnchor.MiddleCenter,bool title=false,bool wrap=false) {
            if(string.IsNullOrEmpty(text) || opacity<.002f)return;
            if(label==null)label=new GUIStyle{richText=false,clipping=TextClipping.Clip,padding=new RectOffset(0,0,0,0)};
            label.font=title?brush:pen;label.fontSize=Mathf.Max(8,Mathf.RoundToInt(size*scale));
            label.alignment=align;label.wordWrap=wrap;
            label.normal.textColor=Fade(col,opacity);
            content.text=text;
            var px=Px(r);px.x=Mathf.Round(px.x);px.y=Mathf.Round(px.y);
            if(wrap) {
                int minimum=Mathf.Max(8,Mathf.CeilToInt(size*scale*.8f));
                while(label.fontSize>minimum && label.CalcHeight(content,px.width)>px.height+1)label.fontSize--;
            }
            label.Draw(px,content,false,false,false,false);
        }
        void SendText(float x,float y,float w,float h,string s,int size,Color c,bool callig=false) => Label(R(x,y,w,h),s,size,c,TextAnchor.MiddleLeft,callig);
        void Mid(float x,float y,float w,float h,string s,int size,Color c,bool callig=false) => Label(At(x,y,w,h),s,size,c,TextAnchor.MiddleCenter,callig);
        void Shape(Rect r,Color c,float radius=0) {
            if(r.width<=0||r.height<=0||opacity<.002f)return;
            GUI.DrawTexture(Px(r),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Fade(c,opacity),0,radius*scale);
        }
        void Card(Rect r,Color c,float radius=22,float shadow=.16f) {
            Shape(Shift(Pad(r,3),0,7),C(0x233F48,shadow*.32f),radius+2);
            Shape(Shift(r,0,5),C(0x233F48,shadow),radius);
            Shape(r,c,radius);
        }
        void Picture(Texture2D t,Rect r,Color c,float radius=0) {
            if(t && r.width>0 && r.height>0 && opacity>.002f)GUI.DrawTexture(Px(r),t,ScaleMode.StretchToFill,true,0,Fade(c,opacity),0,radius*scale);
        }
        void Art(Texture2D t,Rect r,float a=1,float fy=.32f) {
            if(!t)return;
            float ar=r.width/r.height,real=(float)t.width/t.height;
            float w=Mathf.Min(1,ar/real),h=Mathf.Min(1,real/ar);
            if(ar>2.13f) { // keep heads in frame on ultrawide displays
                Shape(r,C(0x193e44));
                r=At(r.center.x,r.center.y,r.height*2.13f,r.height);
                h=real/2.13f;
            }
            GUI.color=Fade(Color.white,opacity*a);
            GUI.DrawTextureWithTexCoords(Px(r),t,R((1-w)*.5f,(1-h)*(1-fy),w,h));
            GUI.color=Color.white;
        }
        void Mark(string name,Rect r,Color tint,float degrees=0) {
            var m=GUI.matrix;
            if(Mathf.Abs(degrees)>.01f)GUIUtility.RotateAroundPivot(degrees,Px(r.center));
            Picture(paints[name],r,tint);
            GUI.matrix=m;
        }
        void Dot(float x,float y,float radius,Color c)=>Mark("dot",At(x,y,radius*2,radius*2),c);
        void Rule(float x1,float y1,float x2,float y2,float thick,Color c) {
            Vector2 d=V(x2-x1,y2-y1);
            if(d.sqrMagnitude<.01f)return;
            var m=GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,Px(V(x1,y1)));
            Shape(R(x1,y1-thick*.5f,d.magnitude,thick),c);
            GUI.matrix=m;
        }
        void Icon(Glyph id,float x,float y,float size,Color c) {
            int index=(int)id;
            GUI.color=Fade(c,opacity);
            GUI.DrawTextureWithTexCoords(Px(At(x,y,size,size)),paints["icons"],R(index%8/8f,(3-index/8)/4f,1/8f,1/4f));
            GUI.color=Color.white;
        }
        bool Over(Rect r)=>enableInput && !used && r.Contains(mouse);
        bool Hit(Rect r) {
            if(!click||!Over(r)||!r.Contains(pressAt))return false;
            used=true;return true;
        }
        bool Key(int n) {if(!enableInput||key!=n||used)return false;used=true;return true;}
        bool Round(float x,float y,Glyph icon,string tip,bool on=false,float diameter=54) {
            var r=At(x,y,diameter,diameter);
            bool hover=Over(r);
            float yy=y+(hover?(held?1:-2):0);
            Dot(x,yy+3,diameter/2,C(0x163d46,.17f));
            Dot(x,yy,diameter/2,hover||on?teal:Fade(snow,.95f));
            Icon(icon,x,yy,diameter*.54f,hover||on?snow:ink);
            if(hover)tooltip=tip;
            return Hit(r);
        }
        void ShowTip() {
            if(string.IsNullOrEmpty(tooltip))return;
            float w=tooltip.Length*20+36;
            var r=At(Mathf.Clamp(mouse.x,w*.5f+8,1600-w*.5f-8),mouse.y>800?mouse.y-46:mouse.y+52,w,42);
            Shape(r,Fade(ink,.97f),14);
            Label(r,tooltip,20,snow);
        }
        bool Button(Rect r,string s,bool primary=false,Glyph? icon=null,int size=27,bool focus=false,bool enabled=true) {
            bool over=enabled&&Over(r);
            Rect a=Shift(r,0,over?(held?2:-2):0);
            Color back=!enabled?C(0xe0e1d6):over?(primary?C(0x205E60):C(0xffe5b2)):primary?teal:focus?C(0xffe5b2):snow;
            Color front=!enabled?C(0x83958b):primary?snow:ink;
            Card(a,back,Mathf.Min(r.height*.46f,30),.115f);
            if(focus && !primary)Shape(R(a.x+6,a.center.y-8,4,16),rust,2);
            if(icon.HasValue) {
                Icon(icon.Value,a.center.x-(s.Length*size*.47f)-12,a.center.y,size+3,front);
                a.x+=size*.62f;
                a.width-=2;
            }
            Label(a,s,size,front);
            return enabled && Hit(r);
        }
        bool TextButton(Rect r,Glyph icon,string s,bool on=false) {
            bool hover=Over(r);
            Color fg=hover||on?rust:ink;
            if(hover)Shape(r,C(0xfae8bd,.66f),18);
            Icon(icon,r.x+18,r.center.y,24,fg);
            Label(R(r.x+32,r.y,r.width-34,r.height),s,21,fg,TextAnchor.MiddleLeft);
            return Hit(r);
        }
        bool Slider(Rect r,ref float f) {
            bool active=enableInput&&held&&Pad(r,10).Contains(pressAt);
            bool over=Over(Pad(r,8));
            Shape(R(r.x,r.center.y-4,r.width,8),C(0xcddcd4),4);
            Shape(R(r.x,r.center.y-4,r.width*f,8),teal,4);
            float x=r.x+r.width*f;
            Dot(x,r.center.y+2,14,Fade(ink,.24f));
            Dot(x,r.center.y,14,over||active?teal:snow);
            Dot(x,r.center.y,8,over||active?paper:teal);
            if(active || (over && click && Pad(r,10).Contains(pressAt))) {
                used=true;float next=Mathf.Clamp01((mouse.x-r.x)/r.width);
                if(Mathf.Abs(next-f)>.0005f){f=next;return true;}
            }
            return false;
        }
        void TabHeading(string title,string subtitle,Rect r) {
            Card(r,paper,32,.25f);
            Mark("tape",At(r.center.x,r.y+2,158,43),C(0xecc572,.9f),-3);
            Mark("flower",R(r.x+44,r.y+43,46,46),Color.white,-12);
            SendText(r.x+98,r.y+30,r.width-184,68,title,42,ink,true);
            if(!string.IsNullOrEmpty(subtitle))SendText(r.x+98,r.y+93,r.width-165,32,subtitle,21,faint);
        }
        void Atmosphere(string name) {
            if(data.lowMotion || !enableEffects)return;
            float t=spin;
            bool rain=name=="rain",cold=name=="snow",petals=name=="vows", lamp=name=="market"||name=="home"||name=="library"||name=="track"||name=="plans";
            int count=rain?95:cold?63:petals?30:lamp?18:16;
            for(int i=0;i<count;i++) {
                float k=(i*37%113)/113f;
                float x=viewport.x+Mathf.Repeat(i*371+(rain?-127:cold?14:lamp?5:-26)*(k+.68f)*t,viewport.width+100)-50;
                float y=viewport.y+Mathf.Repeat(i*213+(rain?913:cold?61:lamp?-11:45)*(k+.7f)*t,viewport.height+120)-60;
                if(y>125 && y<550 && x>410 && x<1270 && !rain && !cold)continue;
                if(rain) {if(Mathf.Abs(x-803)>370 || y<102)Rule(x,y,x-3,y+19+k*21,k+1,C(0xebfcff,.45f));}
                else if(cold) {Dot(x+18*Mathf.Sin(t*1.4f+i),y,1.2f+4.5f*k,C(0xfff6ec,.73f));}
                else if(lamp){
                    float d=15+18*k;
                    Mark("blush",At(x,y,d,d),C(0xffdda6,.36f+.16f*Pulse(2+k)));
                    Dot(x,y,1.8f,C(0xfff2be,.78f));
                } else {
                    float u=11+k*18;
                    Color col=petals?C(0xfff9e8,.86f):i%3==0?C(0xfbd36b,.86f):C(0x9ab659,.78f);
                    Mark("leaf",At(x+38*Mathf.Sin(t+i),y,u,u*(.33f+.23f*Mathf.Sin(t*2.6f+i))),col,30+45*Mathf.Sin(t*.92f+i));
                }
            }
            if(name!="cover"&&name!="bridge"&&name!="post"&&name!="vows")return;
            for(int i=0;i<21;i++) {
                float u=7+9*Mathf.Sin(t*2.5f+i*11);
                if(u<2)continue;
                Mark("gleam",At((i*149+93)%1580,596+(i*79)%305,u,u),C(0xfffdeb,.9f));
            }
        }
    }
}
