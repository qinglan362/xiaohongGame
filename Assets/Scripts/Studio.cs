using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace SameWay {
    // Staged downloads keep the first frame independent of later chapters.
    public sealed class Studio : MonoBehaviour {
        readonly Dictionary<string,Texture2D> photos=new Dictionary<string,Texture2D>();
        readonly HashSet<string> pending=new HashSet<string>();
        readonly Dictionary<string,float> retry=new Dictionary<string,float>();
        readonly List<string> recent=new List<string>();
        readonly Dictionary<string,AudioClip> fx=new Dictionary<string,AudioClip>();
        readonly string[] tracks={"september","latebus","sunday","footsteps"};
        readonly AudioSource[] music=new AudioSource[3];
        AudioSource one, weather, tape;
        Diary diary;
        int wanted=-1;
        bool raining, listening, activated;
        public void Init(Diary data) {
            diary=data;
            for(int i=0;i<music.Length;i++){music[i]=NewSource(true);music[i].volume=0;}
            one=NewSource(false);
            weather=NewSource(true); weather.clip=Resources.Load<AudioClip>("Audio/rain"); weather.volume=0;
            tape=NewSource(false);
            foreach(string n in new[]{"page","shutter","tap","wood","walk"})fx.Add(n,Resources.Load<AudioClip>("Audio/"+n));
            Request("cover"); Request("gate");
        }
        AudioSource NewSource(bool loop) {
            var s=gameObject.AddComponent<AudioSource>();
            s.playOnAwake=false; s.loop=loop; s.spatialBlend=0;return s;
        }
        string Url(string file) {
            string basePath=Application.streamingAssetsPath;
            if(!basePath.Contains("://"))basePath=new Uri(basePath).AbsoluteUri;
            return basePath.TrimEnd('/')+"/"+file;
        }
        public Texture2D Get(string name) {
            Texture2D t;
            if(!photos.TryGetValue(name,out t)){Request(name);return null;}
            if(!name.StartsWith("t/") && recent.Count>0 && recent[recent.Count-1]!=name) {
                recent.Remove(name);recent.Add(name);
            }
            return t;
        }
        public Texture2D Thumb(string name) {
            Texture2D t; return photos.TryGetValue(name,out t)?t:Get("t/"+name);
        }
        public bool Failed(string name) => retry.ContainsKey(name);
        public void Request(string name) {
            if(photos.ContainsKey(name) || pending.Contains(name))return;
            if(retry.TryGetValue(name,out var t) && Time.unscaledTime<t) return;
            pending.Add(name); StartCoroutine(Painting(name));
        }
        IEnumerator Painting(string name) {
            using(var req=UnityWebRequestTexture.GetTexture(Url("art/"+name+".jpg"),true)) {
                req.timeout=18;
                yield return req.SendWebRequest();
                pending.Remove(name);
                if(req.result!=UnityWebRequest.Result.Success) {
                    retry[name]=Time.unscaledTime+2.5f;
                    Debug.LogWarning("Picture unavailable: "+name+" "+req.error);yield break;
                }
                var tex=DownloadHandlerTexture.GetContent(req);
                tex.wrapMode=TextureWrapMode.Clamp; tex.filterMode=FilterMode.Bilinear;
                photos[name]=tex; retry.Remove(name);
                if(!name.StartsWith("t/")) {
                    recent.Add(name);
                    if(recent.Count>6) {
                        string oldest=recent[0];recent.RemoveAt(0);
                        Destroy(photos[oldest]);photos.Remove(oldest);
                    }
                }
            }
        }
        void FetchSound(int i) {
            string name=tracks[i];
            if(pending.Contains(name) || (i==3?tape.clip:music[i].clip)!=null)return;
            if(retry.TryGetValue(name,out var t)&&Time.unscaledTime<t)return;
            pending.Add(name);StartCoroutine(Recording(i));
        }
        IEnumerator Recording(int index) {
            string name=tracks[index];
            using(var req=UnityWebRequestMultimedia.GetAudioClip(Url("music/"+name+".mp3"),AudioType.MPEG)) {
                req.timeout=32;
                yield return req.SendWebRequest();
                pending.Remove(name);
                if(req.result!=UnityWebRequest.Result.Success) {
                    retry[name]=Time.unscaledTime+6;Debug.LogWarning("Music unavailable: "+name+" "+req.error);yield break;
                }
                var clip=DownloadHandlerAudioClip.GetContent(req);
                if(!clip){retry[name]=Time.unscaledTime+8;yield break;}
                (index==3?tape:music[index]).clip=clip;
                retry.Remove(name);
            }
        }
        public void Activate() {activated=true;}
        public void Cue(int track,bool rain,bool recorder) {
            wanted=track; raining=rain; listening=recorder;
            if(track>=0)FetchSound(track);
            if(recorder)FetchSound(3);
            if(!recorder && tape.isPlaying)tape.Stop();
        }
        public void Play(string name,float volume=1f) {
            if(diary.mute || diary.sound<=0 || !activated)return;
            if(name=="steps") {if(tape.clip){tape.volume=diary.sound;tape.Play();}return;}
            if(fx.TryGetValue(name,out var clip) && clip!=null)one.PlayOneShot(clip,diary.sound*volume);
        }
        void Update() {
            if(!activated || diary==null)return;
            if(wanted>=0 && music[wanted].clip==null)FetchSound(wanted);
            if(listening && !tape.clip)FetchSound(3);
            float scale=diary.mute ? 0 : diary.music*(listening?.19f:.82f);
            for(int i=0;i<music.Length;i++) {
                float level=i==wanted?scale:0;
                Fade(music[i],level,.7f);
            }
            Fade(weather,diary.mute||!raining?0:diary.sound*.82f,.55f);
            tape.volume=diary.mute?0:diary.sound;
            one.mute=diary.mute;
        }
        void Fade(AudioSource s,float level,float rate) {
            if(!s.clip)return;
            s.volume=Mathf.MoveTowards(s.volume,level,Time.unscaledDeltaTime*rate);
            if(level>0 && !s.isPlaying)s.Play();
            if(level<=0 && s.volume<=0 && s.isPlaying)s.Stop();
        }
    }
}
