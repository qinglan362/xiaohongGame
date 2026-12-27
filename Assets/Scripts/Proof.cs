#if SAMEWAY_PROOF
using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace SameWay {
    // A separate native player drives the same walking, branching, and save code.
    // No recorded input, test entry point or scratch storage is included in releases.
    public sealed partial class Game {
        string proofFolder;
        bool proofActive;
        void BeginProof() {
            proofActive=ready=true;
            Application.runInBackground=true;
            Application.targetFrameRate=60;
            AudioListener.volume=0;
            proofFolder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../Local/QA/WinProof"));
            Directory.CreateDirectory(proofFolder);
            Application.logMessageReceived+=(s,trace,t)=>{
                if(t==LogType.Error||t==LogType.Exception||t==LogType.Assert)Application.Quit(2);
            };
            StartCoroutine(RunProof());
        }
        void ProofTick() {
            if(artTime<0 && studio.Get(art))artTime=Now;
            if(miniature)town.Tick(Time.unscaledDeltaTime,false,true);
        }
        void RenderProof(int id) {
            // In batch mode draw the world explicitly, independent of the GUI compositor.
            const int w=960,h=540;
            var camera=GetComponent<Camera>();
            var prev=RenderTexture.active;
            var prior=camera.targetTexture;
            var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32);
            var texture=new Texture2D(w,h,TextureFormat.RGB24,false);
            try {
                camera.targetTexture=rt;camera.Render();
                RenderTexture.active=rt;
                texture.ReadPixels(new Rect(0,0,w,h),0,0);texture.Apply();
                var png=texture.EncodeToPNG();
                if(png.Length<17000)throw new Exception("Empty camera in room "+id);
                File.WriteAllBytes(Path.Combine(proofFolder,"world-"+id.ToString("00")+".png"),png);
            } finally {
                camera.targetTexture=prior;RenderTexture.active=prev;
                RenderTexture.ReleaseTemporary(rt);Destroy(texture);
            }
        }
        void FollowPath() {
            for(int n=0;n<400 && walk.Moving;n++) {
                var point=walk.Tick(Vector2.zero,false,.05f,false,true,"");
                if(Gathering)GatherPrints();
                if(point!=null)Visit(point);
            }
        }
        IEnumerator RunProof() {
            yield return null;
            studio.Activate();
            int beats=0,arrivals=0;
            for(int branch=0;branch<2;branch++) {
                StartBook();
                for(int c=0;c<Script.Book.Length;c++){
                    for(int l=0;l<part.Lines.Count;l++){
                        if(!isStory||chapter!=c||bookmark.line!=l)throw new Exception("Incorrect scene "+c+"/"+l);
                        int patience=0;
                        while(!studio.Get(beat.Art)&&patience++<500)yield return null;
                        if(!studio.Get(beat.Art))throw new Exception("Missing art "+beat.Art);
                        if(exploring) {
                            for(int n=0;n<4&&Gathering;n++){SeekPrint();FollowPath();}
                            if(Gathering)throw new Exception("Cannot gather all photos");
                            Aim(walk.Main);FollowPath();
                            if(exploring)throw new Exception("Unreachable goal "+c+"/"+l);
                            arrivals++;
                        }
                        var state=Storage.Load().now;
                        if(state.chapter!=c||state.line!=l||state.pathDone!=bookmark.pathDone||state.picked!=bookmark.picked)
                            throw new Exception("Save mismatch "+c+"/"+l);
                        int select=branch==0||beat.Key<0?0:beat.Options.Length-1;
                        MoveOn(select);beats++;
                        yield return null;
                    }
                    if(screen!=ScreenMode.Letter||!data.Has(c))throw new Exception("Diary "+c);
                    NextPage();
                }
                if(!Storage.Load().now.completed||data.collected!=4095)throw new Exception("Missing ending");
            }
            var previous=JsonUtility.ToJson(data.now);
            for(int i=0;i<TripArt.Length;i++){
                ChooseTrip(i);yield return null;
                if(!visiting||walk.Room!=i||walk.Extras.Count!=2)throw new Exception("Wrong trip "+i);
                RenderProof(i);
                for(int n=0;n<2;n++){
                    FindExtra();FollowPath();
                    if(aside==null||!aside.Side)throw new Exception("Missed discovery "+i+"/"+n);
                    aside=null;
                }
                LeaveTrip();yield return null;
            }
            if(TotalFound()!=28||JsonUtility.ToJson(Storage.Load().now)!=previous)throw new Exception("Trip changed story");
            Debug.Log("PROOF OK "+beats+" beats, "+arrivals+" arrivals, 28 discoveries, 14 rendered locations");
            Application.Quit(0);
        }
    }
}
#endif
