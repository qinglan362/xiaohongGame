using System.Collections.Generic;
using UnityEngine;

namespace SameWay {
    public sealed partial class Game {
        readonly Stack<int[]> undo=new Stack<int[]>();
        int houseColor;
        bool gardener;
        void MapUI() {
            if(!sealedBeat){
                var l=At(622,761,302,66);var r=At(978,761,302,66);
                int highlight=Over(l)?0:Over(r)?1:-1;
                for(int i=0;i<2;i++) {
                    var v=Campus.Route[i];
                    var c=i==0?C(0xcd5637):C(0x286861);
                    for(int j=1;j<v.Length;j++) {
                        var a=town.Project(v[j-1]+Vector3.up*.09f);var b=town.Project(v[j]+Vector3.up*.09f);
                        if(j==1||j==v.Length-1)continue;
                        int steps=Mathf.CeilToInt((a-b).magnitude/16);
                        for(int k=0;k<steps;k++) {
                            Vector2 p=Vector2.Lerp(a,b,Mathf.Repeat(k+spin*1.8f,steps)/steps);
                            Dot(p.x,p.y,highlight==i?6:4.2f,Fade(c,highlight<0||highlight==i?.92f:.39f));
                        }
                    }
                    var stop=town.Project(v[4]+Vector3.up*.07f);
                    Dot(stop.x,stop.y,23,paper);Dot(stop.x,stop.y,18,c);
                    Mid(stop.x,stop.y,46,44,(i+1).ToString(),24,snow);
                    if(Hit(At(stop.x,stop.y,67,66))) {Commit(i,3.36f,"wood");return;}
                }
                if(Button(l,"1   沿河过桥",highlight==0,Glyph.Map)||Key(1))Commit(0,3.36f,"wood");
                else if(Button(r,"2   穿过香樟林",highlight==1,Glyph.Map)||Key(2))Commit(1,3.77f,"wood");
                Mid(800,835,817,44,"按住空白处拖动，或按左右键转动校园",23,ink);
            }else Reward(done==0?"桥上好像有只猫。":"树下凉快多了。",801);
        }
        void BuildUI() {
            if(stage<3){
                if(Button(At(800,767,357,67),new[]{"搭起一楼","添一间书房","盖上红瓦屋顶"}[stage],true,Glyph.Plus)||Key(1)||(pressed&&enableInput)) {
                    stage++;Sound("wood");town.Build(stage,-1);Lock(.28f);return;
                }
                Mid(800,841,730,44,"按住空白处拖动，看看房子另一边",23,ink);
            } else if(!sealedBeat) {
                int n=SelectRow(beat.Options,766,212);
                if(n>=0) {selection=n;town.Build(3,n);Commit(n,1.35f,"wood");}
            } else Reward("今晚，我们住这里。",801);
        }
        void StartSandbox() {
            panel=Panel.None;noUI=auto=false;screen=ScreenMode.Sandbox;town.Show(Campus.View.Play,data.town);
            studio.Cue(0,false,false);undo.Clear();Sound("wood");Lock();
        }
        void Plant(int index,bool erase) {
            int current=data.town[index];int n=current%10;
            int target;
            if(erase)target=n==1||n==4?0:current-1;
            else if(gardener)target=houseColor*10+4;
            else target=houseColor*10+(n==4?1:Mathf.Min(3,n+1));
            if(target==current){if(!erase)Say(gardener?"试试别的颜色吧":"屋顶已经够高了");return;}
            undo.Push((int[])data.town.Clone());data.town[index]=target;town.Change(index,true);Save();Sound("wood");
        }
        void SandboxUI() {
            Card(R(39,36,249,65),paper,32,.11f);
            Icon(Glyph.House,80,69,34,ink);
            Mid(185,66,160,62,"河畔小筑",32,ink,true);
            if(Round(1465,66,Glyph.Settings,"设置")) {Open(Panel.Options);return;}
            if(Round(1533,66,Glyph.Home,"回到封面")){Save();GoCover();return;}
            if(panel!=Panel.None)return;
            RotateTown((Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.LeftArrow)?1:0));
            Card(At(800,787,857,89),paper,42);
            for(int i=0;i<4;i++) {
                float x=426+i*68;
                var r=At(x,787,63,64);
                Dot(x,787,31,houseColor==i?ink:paper);
                Dot(x,787,Over(r)?27:24,CampusColor(i));
                if(i==houseColor)Icon(Glyph.Check,x,787,31,snow);
                if(Hit(r)||Key(i+1)){houseColor=i;Sound();}
            }
            if(Button(At(763,787,158,55),"小屋",!gardener,Glyph.House,23)){gardener=false;Sound();}
            if(Button(At(940,787,158,55),"植树",gardener,Glyph.Plus,23)){gardener=true;Sound();}
            if(Button(At(1116,787,151,55),"撤销",false,Glyph.Undo,23,false,undo.Count>0)) {
                int[] last=undo.Pop();for(int i=0;i<25;i++)if(last[i]!=data.town[i]){data.town[i]=last[i];town.Change(i,false);}
                Save();Sound();
            }
            Mid(800,866,1200,40,"左键搭建，右键拆一层，拖动旋转视角。离开时会记住这片小镇。",22,ink);
            if(enableInput && mouse.y>107 && mouse.y<741) {
                int n=town.Hover();
                if(n>=0) {
                    if(click&&!used)Plant(n,false);
                    else if(Input.GetMouseButtonDown(1))Plant(n,true);
                }
            }
        }
        Color CampusColor(int i)=>Model.Hue(gardener?new[]{0x709d50,0xe8a74d,0x51936c,0xe6a8a2}[i]:Campus.Tiles[i]);
    }
}
