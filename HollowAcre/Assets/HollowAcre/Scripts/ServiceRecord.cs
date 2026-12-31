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
    public bool routeImproved {get;private set;}
    public int routeSeconds {get;private set;}
    public static bool Clean(Mission w){
        if(w.downMask!=0)return false;
        for(int j=0;j<4;j++)if(w.fills[j]>0||w.saved[j]>0)return false;
        return true;
    }
    public static string Route(Mission w)=>w.deep?(Clean(w)?"CLEAN EVAC":"EVACUATION"):(w.AdultDown?"REMAINS TAGGED":"LIVE CAPTURE");
    static string ResultKey(Mission w,int count)=>Key(w,count)+(w.deep?(Clean(w)?"-clean":"-standard"):(w.AdultDown?"-tag":"-live"));
    public int RouteBest(Mission w,int count)=>Read(ResultKey(w,count));
    public static string Advice(Mission w){
        if(w.phase!=Phase.Success)return w.deep?"Use a running pump to draw the pack off the return route.":"Stop firing at the stagger to buy reload time.";
        if(!w.deep&&w.AdultDown)return "Next run, leave it alive and use the pen after the third nest.";
        if(!w.deep&&w.escapedEggs>0)return "Next run, freeze a tapping egg before it hatches.";
        if(w.deep&&w.kicked!=0)return "Lift your hand at the amber pulse, then finish on green.";
        if(w.deep&&w.balanced==3)return "Both pumps started quietly. No pressure knocks.";
        if(w.deep&&w.vents==0)return "Run the starter again to draw the pack toward the pump.";
        if(w.downMask!=0)return "Next run, bring the whole crew back without a down.";
        if(!Clean(w))return "Next run, bring the crew back without a resupply.";
        return w.blackout?"Clean recovery. No downs or resupplies.":"Clean recovery. Try the same route during a blackout.";
    }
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
        seconds=routeSeconds=0;improved=routeImproved=false;
    }
    public void ChangeCrew(){active=false;}
    public void Finish(Mission w){
        if(!active)return;
        active=false;
        if(w.phase!=Phase.Success||w.run!=run||w.present!=originalCrew||w.time<1||w.time>86400)return;
        string key=Key(w,w.Count);
        int t=(int)w.time;seconds=Read(key);
        if(seconds==0||t<seconds){improved=true;seconds=t;Save(key,t);}
        string route=ResultKey(w,w.Count);
        routeSeconds=Read(route);
        if(routeSeconds==0||t<routeSeconds){routeImproved=true;routeSeconds=t;Save(route,t);}
    }
}
}
