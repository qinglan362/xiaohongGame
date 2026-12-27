using System;
using UnityEngine;

namespace SameWay {
    [RequireComponent(typeof(Camera))]
    public sealed partial class Game : MonoBehaviour {
        enum ScreenMode { Cover, Story, Letter, End, Sandbox }
        enum Panel { None, Options, Album, Detail, Saves, History, Confirm, Credits, Trips }
        ScreenMode screen;
        Panel panel, parent;
        Diary data;
        Studio studio;
        Campus town;
        Stroll walk;
        Bookmark excursion;
        bool visiting=>excursion!=null;
        Bookmark bookmark => excursion??data.now;
        int chapter => bookmark.chapter;
        Chapter part => Script.Book[chapter];
        Beat beat => part.Lines[bookmark.line];
        bool isStory => screen==ScreenMode.Story;
        bool exploring=>isStory&&walk.Walking;
        bool onFoot=>isStory&&walk.Active;
        bool reading => isStory && !exploring && beat.Kind==Turn.Line;
        bool hand => isStory && !exploring && beat.Kind!=Turn.Line && beat.Kind!=Turn.Choose;
        bool miniature => screen==ScreenMode.Sandbox || (hand&&(beat.Kind==Turn.Build||beat.Kind==Turn.Map));
        bool enableEffects => panel==Panel.None && !noUI;
        bool ready,noUI,auto,saved=true,dirty;
        float entered,lineAt,artTime,uncover,freeze,autoAt,toastTo,swapAt;
        string caption="",art="",oldArt="",toast="",tooltip="";
        int frame=-1,detail,historyEnd;
        bool showWhole,photoView;
        float Now => Time.unscaledTime;
        float since => Now-lineAt;
        bool textDone => data.instant || showWhole || since>=caption.Length/Speed;
        float Speed => 12+data.speed*44;
        bool blocked => Now<freeze;
        void Awake() {
            Application.targetFrameRate=60;
            QualitySettings.vSyncCount=0;
            useGUILayout=false;
            Script.Verify();
            data=Storage.Load();
            Pens();Dimensions();
            studio=gameObject.AddComponent<Studio>();
            studio.Init(data);
            town=new Campus(GetComponent<Camera>());
            walk=new Stroll(GetComponent<Camera>());
            GoCover();
#if SAMEWAY_PROOF
            BeginProof();
#endif
        }
        void OnDestroy() {if(town!=null)town.Dispose();if(walk!=null)walk.Dispose();}
        void OnApplicationPause(bool paused) {if(paused && data!=null)Save();}
        void OnApplicationFocus(bool active) {
            if(!active){auto=false;dragging=false;if(data!=null && (dirty||onFoot))Save();}
        }
        void OnApplicationQuit() {if(data!=null)Save();}
        void Save() {if(walk!=null&&onFoot)walk.Position(bookmark);dirty=false;saved=Storage.Write(data);}
        void Lock(float duration=.15f) {freeze=Now+duration;used=true;enableInput=false;dragging=false;key=0;}
        void Say(string s) {toast=s;toastTo=Now+2.5f;}
        void Sound(string what="tap",float vol=.9f) => studio.Play(what,vol);
        void Paint(string name) {
            if(name!=art) {oldArt=art;art=name;artTime=-1;}
            studio.Request(name);
        }
        void GoCover() {
            excursion=null;
            noUI=auto=false;screen=ScreenMode.Cover;panel=Panel.None;
            walk.Hide();aside=null;
            town.Hide(); Paint("cover"); studio.Cue(0,false,false);entered=Now; Lock(.22f);
        }
        void StartBook(int which=0) {
            excursion=null;
            var before=which>0 && data.Has(which-1)?data.backs[which-1]:null;
            data.now=before!=null?before.Clone():new Bookmark();
            data.started=true;
            bookmark.completed=false;
            Jump(which,0);
        }
        void Continue(Bookmark slot) {
            excursion=null;
            walk.Hide();aside=null;
            data.now=slot.Clone();data.started=true;
            if(bookmark.completed) {Finish();return;}
            if(bookmark.letter) {
                panel=Panel.None;noUI=auto=false;town.Hide();
                Paint(beat.Art);studio.Cue(part.Music,beat.Art=="rain",false);
                ShowLetter();return;
            }
            Jump(chapter,bookmark.line,true);
        }
        void Jump(int index,int line,bool restoring=false) {
            panel=Panel.None;noUI=false;auto=false;
            if(!restoring)bookmark.NewWalk();
            bookmark.chapter=index;
            bookmark.line=line;
            bookmark.letter=false;
            data.opened=Mathf.Max(data.opened,index);
            entered=Now;screen=ScreenMode.Story;
            Prepare(true);
            studio.Request(part.Art);
            Sound("page");Lock(.26f);
        }
        void Prepare(bool reset=false) {
            Paint(beat.Art);
            caption=data.Read(beat.Text);
            lineAt=Now;showWhole=false;
            autoAt=Now+2.12f+caption.Length/(data.instant?14:Speed)+caption.Length*.034f;
            if(beat.Kind!=Turn.Line)auto=false;
            if(bookmark.line<part.Lines.Count-1 && part.Lines[bookmark.line+1].Art!=beat.Art)studio.Request(part.Lines[bookmark.line+1].Art);
            if(chapter+1<Script.Book.Length && bookmark.line>=part.Lines.Count-6)studio.Request(Script.Book[chapter+1].Art);
            if(chapter==0 && bookmark.line>2 && beat.Art=="gate")studio.Request("bridge");
            if(chapter==8 && bookmark.line<=7)foreach(string n in TimelineNames)studio.Request("t/"+n);
            bool recorder=beat.Kind==Turn.Radio;
            studio.Cue(part.Music,beat.Art=="rain",recorder);
            BeginActivity();
            bool seek=Stroll.Task(chapter,bookmark.line,bookmark.flags)!=null&&(bookmark.pathDone&(1<<bookmark.line))==0;
            if(seek)auto=false;
            bool threeD=seek||((beat.Kind==Turn.Line||beat.Kind==Turn.Choose)&&!Stroll.CloseUp(chapter,bookmark.line));
            aside=null;wasMoving=false;
            town.Hide();
            if(threeD){
                walk.Begin(bookmark,seek,reset||!walk.Active);
                if(seek)walkSince=Now;
            }else{
                walk.Hide();
                if(beat.Kind==Turn.Map)town.Show(Campus.View.Map,data.town);
                else if(beat.Kind==Turn.Build)town.Show(Campus.View.House,data.town);
            }
            Save();
        }
        void Advance() {
            if(!textDone){showWhole=true;autoAt=Now+2.3f+caption.Length*.045f;return;}
            MoveOn();
        }
        void MoveOn(int result=0) {
            if(beat.Key>=0)bookmark.flags[beat.Key]=Mathf.Clamp(result,0,beat.Options.Length-1);
            if(bookmark.line<part.Lines.Count-1) {
                bookmark.line++;Prepare();Lock(.065f);
            } else {
                data.Collect();town.Hide();auto=false;
                Sound("page");
                ShowLetter();
            }
        }
        void ShowLetter() {
            walk.Hide();
            screen=ScreenMode.Letter;bookmark.letter=true;
            if(chapter+1<Script.Book.Length)studio.Request(Script.Book[chapter+1].Art);
            studio.Request(part.Art);
            Save();Lock(.32f);
        }
        void NextPage() {
            if(chapter+1<Script.Book.Length)Jump(chapter+1,0);
            else Finish();
        }
        void Finish() {
            walk.Hide();
            bookmark.letter=false;
            screen=ScreenMode.End;panel=Panel.None;noUI=auto=false;
            bookmark.completed=true;town.Hide();Paint("after");studio.Cue(2,false,false);entered=Now;Save();Lock(.4f);
        }
        void BackLine() {
            if(bookmark.line<=0){Say("已经是这一章的开头了");return;}
            auto=false;bookmark.line--;Prepare();showWhole=true;Lock(.10f);
        }
        void Open(Panel next) {
            if(onFoot) {walk.StopMoving();Save();}
            if(panel==Panel.None)uncover=Now;
            if(next==Panel.History)historyEnd=bookmark.line;
            panel=next;auto=false;noUI=false;photoView=false;Lock(.10f);
            if(next==Panel.Album)for(int i=0;i<=data.opened;i++)studio.Request("t/"+Script.Book[i].Art);
            if(next==Panel.Trips)foreach(var name in TripArt)studio.Request("t/"+name);
            Sound();
        }
        void ClosePanel() {
            if(panel==Panel.Detail && photoView) {photoView=false;Lock();return;}
            if(panel==Panel.Confirm){panel=parent;}
            else if(panel==Panel.Detail){panel=Panel.Album;}
            else if(panel==Panel.Credits){panel=Panel.Options;}
            else {panel=Panel.None; float pause=Now-uncover;lineAt+=pause;autoAt+=pause;swapAt+=pause;}
            if(dirty)Save();
            Sound();Lock(.12f);
        }
        void ToggleAuto() {
            auto=!auto;
            autoAt=Now+1.8f+caption.Length*.049f;
            if(!textDone)autoAt+=Mathf.Max(0,caption.Length/Speed-since);
            Sound();
        }
        void ToggleMute() {data.mute=!data.mute; Save();if(!data.mute)Sound();Say(data.mute?"已静音":"声音已开启");}
        void Update() {
            Dimensions();
#if SAMEWAY_PROOF
            if(proofActive) {ProofTick();return;}
#endif
            mouse=V((Input.mousePosition.x-x0)/scale,(Screen.height-Input.mousePosition.y-y0)/scale);
            down=Input.GetMouseButtonDown(0); held=Input.GetMouseButton(0);
            if(down)pressAt=mouse;
            click=Input.GetMouseButtonUp(0) && (pressAt-mouse).sqrMagnitude<40*40;
            pressed=Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter);
            if(Input.anyKeyDown)studio.Activate();
            key=0;
            for(int i=1;i<=4;i++)if(Input.GetKeyDown(KeyCode.Alpha0+i)||Input.GetKeyDown(KeyCode.Keypad0+i))key=i;
            if(!held)dragging=false;
            if(dirty && !held)Save();
            if(artTime<0 && studio.Get(art))artTime=Now;
            if(!ready && (artTime>=0 || studio.Failed(art))) {ready=true;Storage.Show();entered=Now;}
#if !UNITY_WEBGL || UNITY_EDITOR
            if(Input.GetKeyDown(KeyCode.F))Storage.Fullscreen();
#endif
            if(miniature)town.Tick(Time.unscaledDeltaTime,panel!=Panel.None,data.lowMotion);
            if(onFoot && TravelTick())return;
            if(blocked || !ready)return;
            if(Input.GetKeyDown(KeyCode.M))ToggleMute();
            bool escape=Input.GetKeyDown(KeyCode.Escape) || (Input.GetMouseButtonDown(1)&&screen!=ScreenMode.Sandbox);
            if(panel!=Panel.None) {
                if(escape){ClosePanel();return;}
                if(panel==Panel.History) {
                    float scroll=Input.mouseScrollDelta.y;
                    if(scroll>0 || Input.GetKeyDown(KeyCode.UpArrow))historyEnd=Mathf.Max(0,historyEnd-1);
                    if(scroll<0 || Input.GetKeyDown(KeyCode.DownArrow))historyEnd=Mathf.Min(bookmark.line,historyEnd+1);
                }
                return;
            }
            if(noUI) {
                if(escape||pressed||click||Input.GetKeyDown(KeyCode.H)) {noUI=false;Lock(.10f);}
                return;
            }
            if(aside!=null&&exploring) {
                if(escape||pressed||click||Input.GetKeyDown(KeyCode.E)){aside=null;Lock(.14f);}
                return;
            }
            if(escape) {
                if(visiting) {LeaveTrip();}
                else if(screen==ScreenMode.Sandbox) {Save();GoCover();}
                else Open(Panel.Options);
                return;
            }
            if(screen==ScreenMode.Cover && pressed) {if(data.started)Continue(bookmark);else StartBook();return;}
            if(screen==ScreenMode.Letter && pressed) {NextPage();return;}
            if(screen==ScreenMode.End && pressed){Open(Panel.Album);return;}
            if(visiting) {
                if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.B)){LeaveTrip();return;}
                WalkControls();return;
            }
            if(screen!=ScreenMode.Sandbox && Input.GetKeyDown(KeyCode.B)){Open(Panel.Album);return;}
            if(!isStory)return;
            if(Input.GetKeyDown(KeyCode.L)||Input.mouseScrollDelta.y>0){Open(Panel.History);return;}
            if(Input.GetKeyDown(KeyCode.Tab)&&!hand){ToggleWalk();return;}
            if(reading && onFoot && (Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.S)||Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.W))){ToggleWalk();return;}
            if(Input.GetKeyDown(KeyCode.K)||(!onFoot&&Input.GetKeyDown(KeyCode.S))){Open(Panel.Saves);return;}
            if(exploring){WalkControls();return;}
            if(reading && (Input.GetKeyDown(KeyCode.T)||!onFoot&&Input.GetKeyDown(KeyCode.A)))ToggleAuto();
            if(reading && Input.GetKeyDown(KeyCode.H)){auto=false;noUI=true;Lock();return;}
            if(!hand&&(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.Backspace))) {BackLine();return;}
            if(reading && (onFoot || artTime>=0 || studio.Failed(art))) {
                if(pressed||Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.RightArrow)||Input.mouseScrollDelta.y<0) {auto=false;Advance();return;}
                if(auto&&Now>=autoAt&&textDone)MoveOn();
            }
            if(hand)TickActivity();
        }
        void OnGUI() {
            if(Event.current.type!=EventType.Repaint || Time.frameCount==frame)return;
            frame=Time.frameCount;
            used=false;opacity=1;tooltip="";enableInput=ready&&!blocked&&panel==Panel.None&&!noUI;
            if(onFoot) {
                if(noUI)return;
                Atmosphere(beat.Art);
                Landmark();
            } else if(!miniature) {
                Shape(viewport,C(0xe8f1dd));
                var texture=studio.Get(art);
                float alpha=data.lowMotion?1:Ease((Now-artTime)/.48f);
                if((!texture||alpha<1)&&oldArt!="")Art(studio.Get(oldArt),viewport);
                if(texture)Art(texture,viewport,alpha);
                if(!texture && studio.Failed(art)) {
                    Card(At(800,100,586,54),paper);
                    Mid(800,100,570,46,"插画正在重新加载，请检查网络连接",23,rust);
                }
                if(!texture && !studio.Failed(art)) {
                    Card(At(800,450,338,76),paper);Mid(800,450,312,60,"正在翻开下一页……",27,ink);
                    if(panel==Panel.None)return;
                }
                if(noUI)return;
                Atmosphere(art);
            }
            switch(screen) {
                case ScreenMode.Cover: CoverScreen();break;
                case ScreenMode.Story: StoryScreen();break;
                case ScreenMode.Letter: LetterScreen();break;
                case ScreenMode.End: EndScreen();break;
                case ScreenMode.Sandbox: SandboxUI();break;
            }
            if(panel!=Panel.None) {
                enableInput=!blocked;opacity=1;tooltip="";
                Shape(viewport,C(0x102f37,.52f));
                switch(panel) {
                    case Panel.Album: Album();break;
                    case Panel.Detail: Detail();break;
                    case Panel.History: History();break;
                    case Panel.Options: Options();break;
                    case Panel.Saves: Slots();break;
                    case Panel.Confirm: Confirm();break;
                    case Panel.Credits: Credits();break;
                    case Panel.Trips: Trips();break;
                }
            }
            if(Now<toastTo || !saved) {
                string s=!saved?"进度未能写入本机，请允许网站保存数据":toast;
                float w=s.Length*23+80;
                Shape(At(800,112,w,51),Fade(ink,.96f),25); Mid(800,112,w-16,45,s,22,snow);
            }
            ShowTip();
        }
    }
}
