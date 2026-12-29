using UnityEngine;
#if ACRE_QA
using System.Collections.Generic;
#endif

namespace HollowAcre {
// A record belongs to this device and this crew size. A late join, a
// disconnect or a handover must not register a shorter run for the new team.
public sealed class ServiceRecord {
    int originalCrew,run;
    bool active;
    public int seconds {get;private set;}
    public bool improved {get;private set;}
    static string Key(Mission w,int count) => "ha-time-"+(w.deep?"098":"3199")+(w.blackout?"-b-":"-s-")+count;
#if ACRE_QA
    readonly Dictionary<string,int> sandbox=new Dictionary<string,int>();
    int Read(string key)=>sandbox.TryGetValue(key,out int t)?t:0;
    void Save(string key,int t){sandbox[key]=t;}
#else
    int Read(string key)=>PlayerPrefs.GetInt(key,0);
    void Save(string key,int t){PlayerPrefs.SetInt(key,t);PlayerPrefs.Save();}
#endif
    public int Best(Mission w,int count)=>Read(Key(w,count));
    public void Begin(Mission w){
        originalCrew=w.present;run=w.run;active=w.phase==Phase.Field&&w.time<=2&&w.Count>0;
        seconds=0;improved=false;
    }
    public void ChangeCrew(){active=false;}
    public void Finish(Mission w){
        if(!active)return;
        active=false;
        if(w.phase!=Phase.Success||w.run!=run||w.present!=originalCrew||w.time<1||w.time>86400)return;
        string key=Key(w,w.Count);
        int t=(int)w.time;seconds=Read(key);
        if(seconds==0||t<seconds){improved=true;seconds=t;Save(key,t);}
    }
}
}
