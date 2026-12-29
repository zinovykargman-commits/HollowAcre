using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace HollowAcre {
// All fixed ink is printed once into a shared page. These are lit, scuffed surfaces
// with real depth. Live readouts and other changing text are left to gameplay.
public enum Print {
    Controls, A9, C4, Dial, Filters, Cold, Pump, Hatch, Barn, Pen, Extraction,
    Resupply, Recovery, Mortality, Return, Clean, Gauge, Tool, Spring, Cartridges,
    Spares, Plugs, Seals, NoEntry, Medic, Fuel, Air, Live,
    Flock, Service, HighVoltage, Layer, Lockout, Psi, Temp, Selector, Separator,
    PumpOne, PumpTwo, PumpThree, Guard, EggCase, Lime
}
public sealed partial class Yard {
    readonly Dictionary<int,Batch> stamps=new Dictionary<int,Batch>();
    static Texture2D fieldKit,workshop;
    static readonly RectInt[] regions={
        new RectInt(4,4,1400,888),new RectInt(1412,4,632,172),new RectInt(1412,184,632,172),
        new RectInt(1412,364,632,128),new RectInt(1412,500,632,194),new RectInt(1412,704,632,188),
        new RectInt(4,900,504,134),new RectInt(516,900,504,134),new RectInt(4,1042,504,134),
        new RectInt(516,1042,504,134),new RectInt(4,1184,504,134),new RectInt(516,1184,504,134),
        new RectInt(4,1326,504,134),new RectInt(516,1326,504,134),
        new RectInt(1028,900,504,680),new RectInt(1540,900,504,380),new RectInt(1540,1288,504,292),
        new RectInt(4,1468,328,156),new RectInt(340,1468,328,156),new RectInt(676,1468,328,156),
        new RectInt(4,1632,328,156),new RectInt(340,1632,328,156),new RectInt(676,1632,328,156),
        new RectInt(4,1808,1008,232),new RectInt(1028,1588,504,217),new RectInt(1540,1588,504,217),
        new RectInt(1028,1816,504,217),new RectInt(1540,1816,504,217),
        new RectInt(4,4,360,464),new RectInt(372,4,342,464),
        new RectInt(722,4,298,132),new RectInt(722,144,298,184),new RectInt(722,336,298,132),
        new RectInt(4,476,244,244),new RectInt(256,476,244,244),new RectInt(508,476,248,244),
        new RectInt(764,476,256,244),new RectInt(4,728,332,104),new RectInt(344,728,332,104),
        new RectInt(684,728,332,104),new RectInt(4,840,332,180),new RectInt(344,840,332,180),
        new RectInt(684,840,332,180)
    };
    internal static Texture2D Page(string name) {
        #if ACRE_QA
        var folder=System.Environment.GetEnvironmentVariable("ACRE_ART");
        if(string.IsNullOrEmpty(folder))folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../HollowAcre/Assets/HollowAcre/Resources/Art"));
        string file=Path.Combine(folder,name+".png");
        if(File.Exists(file)){
            var test=new Texture2D(2,2,TextureFormat.RGBA32,true,false){name=name+" proof",filterMode=FilterMode.Trilinear,anisoLevel=3};
            if(test.LoadImage(File.ReadAllBytes(file),true))return test;
            Object.Destroy(test);
        }
        #endif
        return Resources.Load<Texture2D>("Art/"+name);
    }
    Batch PressBatch(Print plate,Vector3 center){
        int group=Plan.Building(center);
        if(group==0)group=center.z<-12?8:center.x<-6?5:center.x>6?6:7;
        if(roomPass>0)group=8+roomPass;
        if(plate>=Print.Flock)group+=16;
        if(!stamps.TryGetValue(group,out var batch))stamps.Add(group,batch=new Batch());
        return batch;
    }
    public void Stamp(Print plate,Vector3 center,Vector3 right,Vector3 top,string tint="ffffff",float fill=.075f,bool backlit=false) {
        // Use the same handed local axes as Transfer. Four guard pixels separate ink
        // from the neighboring image before the texture is compressed for Quest.
        Batch batch=PressBatch(plate,center);
        float pixels=plate>=Print.Flock?1024:2048;
        var uv=regions[(int)plate];
        int across=Mathf.Max(1,Mathf.CeilToInt(right.magnitude/.27f));
        int down=Mathf.Max(1,Mathf.CeilToInt(top.magnitude/.22f));
        var n=Vector3.Cross(top,right).normalized;
        var ink=Pigment(tint,backlit?1.1f:.79f);
        int start=batch.p.Count;
        for(int j=0;j<=down;j++)for(int i=0;i<=across;i++){
            float x=i/(float)across,y=j/(float)down;
            var p=center+right*(x-.5f)+top*(y-.5f);
            var q=new Vector3((uv.x+1.5f+(uv.width-3)*x)/pixels,1-(uv.y+1.5f+(uv.height-3)*(1-y))/pixels,-2);
            Point(batch,p,n,ink,q);
            int k=batch.b.Count-1;
            batch.b[k]+=new Vector4(fill,fill*.975f,fill*.94f,0);
            if(i>=across||j>=down)continue;
            int a=start+j*(across+1)+i;
            batch.tri.Add(a);batch.tri.Add(a+across+1);batch.tri.Add(a+1);
            batch.tri.Add(a+1);batch.tri.Add(a+across+1);batch.tri.Add(a+across+2);
        }
    }
    public void ScaleFace(Print plate,Vector3 center,Vector3 right,Vector3 top,int sides){
        Batch b=PressBatch(plate,center);
        var uv=regions[(int)plate];
        var normal=Vector3.Cross(top,right).normalized;
        // The head torch can approach within a few centimetres of a dial.
        // Keep aged dial paper below white while retaining the fine tick marks.
        var ink=Pigment(farmPlot?"bcb29b":"f1e9d8",farmPlot?.802f:.611f);
        int initial=b.p.Count;
        for(int j=-1;j<sides;j++){
            float a=j*Mathf.PI*2f/sides;
            float x=j<0?0:Mathf.Cos(a),y=j<0?0:Mathf.Sin(a);
            Vector3 p=center+right*x+top*y;
            var q=new Vector3((uv.x+122+120*x)/1024f,1-(uv.y+122-120*y)/1024f,-2);
            Point(b,p,normal,ink,q);
            b.b[b.b.Count-1]+=new Vector4(.145f,.134f,.123f,0);
            if(j<0)continue;
            b.tri.Add(initial);b.tri.Add(initial+1+(j+1)%sides);b.tri.Add(initial+1+j);
        }
    }
    partial void FinishStamps(){
        if(stamps.Count==0)return;
        if(!fieldKit)fieldKit=Page("FieldKit");
        if(!fieldKit){Debug.LogError("Missing field print atlas");return;}
        var m=new Material(Art.world){name="Field kit / presswork"};
        m.SetTexture("_Print",fieldKit);
        Material devices=null;
        foreach(var kv in stamps){
            if(kv.Key>=16&&!devices){
                if(!workshop)workshop=Page("Workshop");
                if(!workshop){Debug.LogError("Missing workshop print atlas");continue;}
                devices=new Material(Art.world){name="Mill Creek / instruments"};
                devices.SetTexture("_Print",workshop);
            }
            var batch=kv.Value;
            var mesh=batch.Bake(root,"Print "+kv.Key,kv.Key>=16?devices:m);
            RegisterStatic((kv.Key&15)>8?(kv.Key&15)-8:0,mesh);
            triangles+=batch.tri.Count/3;batches++;
        }
        stamps.Clear();
    }
}
}
