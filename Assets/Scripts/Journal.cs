using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace SameWay {
    [Serializable] public class Bookmark {
        public int chapter, line;
        public int[] flags=new int[Script.Keys];
        public bool completed, letter;
        public int pathDone, room, picked;
        public float px,pz,gx,gz;
        public string date;
        public Bookmark Clone() {
            var copy=(Bookmark)MemberwiseClone();
            copy.flags=(int[])flags.Clone();
            return copy;
        }
        public void NewWalk() {room=0;pathDone=0;picked=0;}
        public bool Valid() {
            if(chapter<0 || chapter>=Script.Book.Length || line<0 || line>=Script.Book[chapter].Lines.Count || flags==null || flags.Length!=Script.Keys) return false;
            if(completed && chapter!=Script.Book.Length-1) return false;
            if(letter && (line!=Script.Book[chapter].Lines.Count-1 || completed))return false;
            foreach(var n in flags)if(n<0 || n>2)return false;
            return true;
        }
    }
    [Serializable] public class Diary {
        public bool started, mute, instant, lowMotion, big;
        public int opened, collected, found;
        public float music=.65f, sound=.62f, speed=.58f;
        public Bookmark now=new Bookmark();
        public Bookmark[] slots={new Bookmark(),new Bookmark(),new Bookmark()};
        // A finished chapter keeps its exact set of choices independent of replay.
        public Bookmark[] backs=new Bookmark[Script.Book.Length];
        public int[] town=new int[25];
        public string Read(string s) => Script.Read(s,now.flags);
        public bool Has(int i) => (collected & (1<<i))!=0;
        public void Collect() {
            collected|=1<<now.chapter;
            backs[now.chapter]=now.Clone();
        }
        public void Check() {
            if(now==null || !now.Valid()) {now=new Bookmark(); started=false;}
            if(slots==null || slots.Length!=3)slots=new Bookmark[3];
            if(backs==null || backs.Length!=Script.Book.Length)backs=new Bookmark[Script.Book.Length];
            for(int i=0;i<slots.Length;i++)if(slots[i]==null || !slots[i].Valid())slots[i]=new Bookmark();
            for(int i=0;i<backs.Length;i++)if(backs[i]==null || !backs[i].Valid() || backs[i].chapter!=i)collected&=~(1<<i);
            opened=Mathf.Clamp(opened,now.chapter,Script.Book.Length-1);
            music=Mathf.Clamp01(music); sound=Mathf.Clamp01(sound); speed=Mathf.Clamp01(speed);
            if(town==null || town.Length!=25)town=new int[25];
            for(int i=0;i<town.Length;i++)if(town[i]<0 || town[i]>34 || town[i]%10>4 || town[i]%10==0)town[i]=0;
        }
    }
    public static class Storage {
        const string Key="qinglan.sameway.v1";
#if SAMEWAY_PROOF
        static string scratch="";
#endif
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void CampusReady();
        [DllImport("__Internal")] static extern int CampusSave(string key,string value);
        [DllImport("__Internal")] static extern string CampusRead(string key);
        [DllImport("__Internal")] static extern void CampusFullscreen();
#endif
        public static void Show() {
#if UNITY_WEBGL && !UNITY_EDITOR
            CampusReady();
#endif
        }
        public static void Fullscreen() {
#if UNITY_WEBGL && !UNITY_EDITOR
            CampusFullscreen();
#else
            Screen.fullScreen=!Screen.fullScreen;
#endif
        }
        public static bool Write(Diary d) {
            try {
                string json=JsonUtility.ToJson(d);
#if SAMEWAY_PROOF
                scratch=json; return true;
#elif UNITY_WEBGL && !UNITY_EDITOR
                return CampusSave(Key,json)!=0;
#else
                PlayerPrefs.SetString(Key,json);
                PlayerPrefs.Save(); return true;
#endif
            } catch(Exception) {return false;}
        }
        public static Diary Load() {
            try {
#if SAMEWAY_PROOF
                string saved=scratch;
#elif UNITY_WEBGL && !UNITY_EDITOR
                string saved=CampusRead(Key);
#else
                string saved=PlayerPrefs.GetString(Key,"");
#endif
                if(string.IsNullOrEmpty(saved))return new Diary();
                var d=JsonUtility.FromJson<Diary>(saved);
                d.Check(); return d;
            } catch(Exception) {return new Diary();}
        }
    }
}
