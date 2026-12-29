using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Yard {
    LampBank markerLights,headlights,hazards;
    MeshRenderer allLamps;
    Material lampGlass;
    static readonly int CircuitId=Shader.PropertyToID("_Circuit");
    Vector4 lastWattage;
    float lastRecovery,hazardClock;
    // One draw while any circuit is powered. The older QA fallback uses
    // three independent draws of the flare material for the same geometry.
    // Both keep the illumination local to each lens, the deck and the road.
    sealed class LampBank {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Vector4> uv=new List<Vector4>();
        readonly List<int> indices=new List<int>();
        Material lens;
        MeshRenderer lamps;
        float oldPower;
        static readonly int Power=Shader.PropertyToID("_Power");

        int Point(Vector3 p,float brightness,bool road=false){
            // The existing additive flare material has a radial fade. Invert
            // it at construction so vertex values can express linear light.
            float a=0,b=1;
            for(int i=0;i<12;i++){
                float d=(a+b)*.5f;
                float v=1-d*d;
                float q=.55f*v*v*v/(.35f+7*d*d);
                if(q>brightness)a=d;else b=d;
            }
            uv.Add(new Vector4(.5f+.25f*(a+b),.5f,road?1:0,road?Towpath(p.x,p.z):0));
            vertices.Add(p);
            return vertices.Count-1;
        }
        void Tri(int a,int b,int c){
            indices.Add(a);indices.Add(b);indices.Add(c);
        }
        public void Plate(Vector3 p,Vector3 u,Vector3 v,float power){
            int start=Point(p-(u+v)*.5f,power);
            Point(p+(u-v)*.5f,power);Point(p+(u+v)*.5f,power);Point(p+(v-u)*.5f,power);
            Tri(start,start+1,start+2);Tri(start,start+2,start+3);
        }
        public void Disk(Vector3 p,Vector3 u,Vector3 v,float peak,float skirt=0,int sides=12){
            int center=Point(p,peak),first=center+1;
            for(int i=0;i<sides;i++){
                float a=i*(6.2831853f/sides);
                Point(p+u*Mathf.Cos(a)+v*Mathf.Sin(a),skirt);
                if(i>0)Tri(center,first+i-1,first+i);
            }
            Tri(center,first+sides-1,first);
        }
        public void Screen(Vector3 p,Vector3 u,Vector3 v,float power){
            // Molded prisms are brightest along their central narrow ridges.
            Plate(p,u,v,power*.345f);
            float f=.063f;
            for(int j=-3;j<=3;j++)Plate(p+u*(.134f*j),u*f,v*.909f,power*(.651f-.041f*Mathf.Abs(j)));
        }
        public void Carpet(Vector3 origin,Vector3 forward,Vector3 side,float far,float start,float end,
                           float peak,int rows,int columns){
            for(int i=0;i<=rows;i++){
                float t=i/(float)rows;
                float extent=Mathf.Lerp(start,end,t);
                float cut=Mathf.SmoothStep(0,1,Mathf.Clamp01(t*4.15f))*
                    Mathf.SmoothStep(1,0,Mathf.InverseLerp(.412f,1,t));
                for(int j=0;j<=columns;j++){
                    float u=j*2f/columns-1;
                    var p=origin+forward*(far*t)+side*(extent*u);
                    p.y=Grade(p.x,p.z)+.0078f;
                    float penumbra=1-u*u;
                    float breakup=.966f+.047f*Mathf.Cos(6.58f*i+3.172f*j);
                    float level=peak*breakup*penumbra*penumbra*cut;
                    int a=Point(p,level,true);
                    if(i==0||j==0)continue;
                    Tri(a-columns-2,a-columns-1,a);
                    Tri(a,a-1,a-columns-2);
                }
            }
        }
        public static void Wire(Yard site,LampBank tail,LampBank head,LampBank flashers){
            var shader=Resources.Load<Shader>("Shaders/Recovery");
            if(!shader||!shader.isSupported){
                tail.Finish(site,"Recovery running lamps","f54828");
                head.Finish(site,"Recovery headlamps","ffedc2");
                flashers.Finish(site,"Recovery flashers","ffac39");
                return;
            }
            const string label="Recovery vehicle electrical";
            var merged=new LampBank();
            void Combine(LampBank source,int select){
                int offset=merged.vertices.Count;
                merged.vertices.AddRange(source.vertices);
                for(int i=0;i<source.uv.Count;i++){
                    var p=source.uv[i];p.y=select;
                    merged.uv.Add(p);
                }
                foreach(int ix in source.indices)merged.indices.Add(ix+offset);
            }
            Combine(tail,0);Combine(head,1);Combine(flashers,2);
            site.lampGlass=new Material(shader){enableInstancing=true,name=label};
            site.allLamps=Draw(Node(label,site.root),merged.Bake(label),site.lampGlass);
            site.allLamps.enabled=false;
            site.markerLights=null;site.headlights=null;site.hazards=null;
            site.batches++;site.triangles+=merged.indices.Count/3;
        }
        Mesh Bake(string name){
            var geometry=new Mesh{name=name};
            geometry.SetVertices(vertices);geometry.SetUVs(0,uv);geometry.SetTriangles(indices,0);
            geometry.RecalculateBounds();geometry.UploadMeshData(true);
            return geometry;
        }
        void Finish(Yard yard,string name,string color){
            var geometry=Bake(name);
            lens=Material("Flare");lens.name=name;
            lens.SetColor(ColorID,Hex(color));
            lamps=Draw(Node(name,yard.root),geometry,lens);
            lamps.enabled=false;
            yard.batches++;yard.triangles+=indices.Count/3;
            vertices.Clear();uv.Clear();indices.Clear();
            vertices.TrimExcess();uv.TrimExcess();indices.TrimExcess();
        }
        public void Set(float amount){
            amount=amount<.0008f?0:amount;
            if(Mathf.Abs(amount-oldPower)<.0002f)return;
            if((oldPower>0)!=(amount>0))lamps.enabled=amount>0;
            if(amount>0)lens.SetFloat(Power,amount);
            oldPower=amount;
        }
    }
    void TruckWattage(float tail,float beam,float flash){
        if(!allLamps){
            markerLights.Set(tail);headlights.Set(beam);hazards.Set(flash);
            return;
        }
        var output=new Vector4(tail,beam,flash,0);
        if(output==lastWattage)return;
        lastWattage=output;
        bool active=tail+beam+flash>.0008f;
        if(active!=allLamps.enabled)allLamps.enabled=active;
        if(active)lampGlass.SetVector(CircuitId,output);
    }
    partial void SetTruckCircuits(float progress,float dt){
        if(progress==0&&lastRecovery==0||headlights==null&&!allLamps)return;
        if(progress<=0){
            TruckWattage(0,0,0);
            hazardClock=lastRecovery=0;
            return;
        }
        // The starter momentarily draws the running lights down. Hazards
        // are tied to the replicated handle during the start, then continue
        // at their own flasher period while the success screen is present.
        float time=progress*1.692f;
        if(progress<.9999f)hazardClock=time;
        else if(lastRecovery<.9999f)hazardClock=1.692f;
        else hazardClock=Mathf.Repeat(hazardClock+dt,.724f);
        float phase=Mathf.Repeat(hazardClock-.131f,.724f);
        float signal=Ramp(0,.074f,phase)*Ramp(.414f,.293f,phase);
        float key=Ramp(0,.179f,time);
        float battery=1-.344f*Ramp(.246f,.315f,time)*Ramp(.671f,.482f,time);
        TruckWattage(key*battery*.793f,Ramp(.286f,.923f,time)*battery*.862f,key*signal*.931f);
        lastRecovery=progress;
    }

    internal void WireRecovery(Vector3 origin){
        Vector3 A(float x,float h,float z)=>origin+new Vector3(x,h,z);
        var X=Vector3.right;var Y=Vector3.up;var Z=Vector3.forward;
        markerLights=new LampBank();
        headlights=new LampBank();
        hazards=new LampBank();
        for(int s=-1;s<=1;s+=2){
            // The active part of each glass lens is immediately proud of the
            // pre-existing dark casing. Narrow ribs break up the lamp face.
            var front=A(-3.915f,1.062f,s*.934f);
            headlights.Disk(front,Z*.116f,Y*.116f,.928f,.384f,14);
            headlights.Disk(front-X*.004f,Z*.402f,Y*.402f,.473f);
            for(int i=-3;i<=3;i++){
                float depth=.201f*Mathf.Sqrt(1-.079f*i*i);
                headlights.Plate(front+Z*(.03f*i),Z*.008f,Y*depth,.137f);
            }
            // The apron ends at the workshop. Preserve the wet ground behind
            // both skid tracks with a depth-tested additive projection.
            headlights.Carpet(front-X*.299f,-X,s*Z,2.989f,.283f,1.641f,.106f,Quest2?9:12,Quest2?6:8);
            var blinker=A(-3.874f,1.309f,s*.934f);
            hazards.Screen(blinker,Z*.178f,Y*.076f,.833f);
            hazards.Disk(blinker-X*.005f,Z*.284f,Y*.228f,.19f);
            var dome=A(-2.554f,2.558f,s*.966f);
            headlights.Plate(dome,Z*.105f,Y*.047f,.421f);
            var outer=A(-1.576f,1.326f,s*1.282f);
            hazards.Screen(outer,X*.173f,Y*.066f,.533f);
            hazards.Disk(outer+Z*(s*.003f),X*.246f,Y*.164f,.204f);
            var end=A(3.156f,1.143f,s*.951f);
            markerLights.Screen(end,Z*.132f,Y*.144f,.883f);
            markerLights.Disk(end+X*.005f,Z*.379f,Y*.349f,.467f);
            var flash=A(3.157f,1.257f,s*.951f);
            hazards.Screen(flash,Z*.127f,Y*.038f,.886f);
            hazards.Disk(flash+X*.004f,Z*.235f,Y*.141f,.296f);
            var sky=A(3.173f,2.761f,s*.992f);
            hazards.Screen(sky,Z*.179f,Y*.068f,.819f);
            hazards.Disk(sky+X*.004f,Z*.319f,Y*.208f,.231f);
            var corner=A(2.641f,2.691f,s*1.338f);
            markerLights.Plate(corner,X*.154f,Y*.049f,.683f);
            markerLights.Disk(corner+Z*(s*.003f),X*.232f,Y*.146f,.306f);
            var trail=A(2.635f,1.218f,s*1.372f);
            hazards.Screen(trail,X*.162f,Y*.073f,.751f);
            // Oblique red light catches the door lining and falls across the
            // edge of the deck. Each patch stays flush with its own surface.
            var r=Quaternion.Euler(0,-s*21,0);
            var d=A(3.61f,1.766f,s*1.403f)+r*new Vector3(-.364f,-.546f,-.053f*s);
            markerLights.Disk(d,r*X*.276f,Y*.223f,.114f);
            var tread=A(3.399f,.921f,s*.901f);
            markerLights.Disk(tread,X*.398f,Z*.346f,.112f);
            hazards.Disk(tread+Y*.001f,X*.336f,Z*.261f,.033f);
            var ground=A(3.648f,0,s*1.035f);
            markerLights.Carpet(ground,X,s*Z,1.643f,.391f,.977f,.036f,5,6);
            hazards.Carpet(ground,X,s*Z,1.798f,.281f,.836f,.023f,5,6);
        }
        // A small panel on the engine doghouse is visible through the open
        // passenger-side window. Driver's gauges come up on the first relay.
        for(int j=0;j<3;j++){
            var p=A(-2.165f,1.926f,-.677f+j*.155f);
            markerLights.Disk(p,Z*.048f,Y*.048f,.279f,.123f,10);
            headlights.Plate(p+X*.002f,(Y-Z*.583f)*.034f,Z*.003f,.575f);
        }
        var radio=A(-2.264f,1.966f,.246f);
        headlights.Plate(radio,Z*.176f,Y*.036f,.428f);
        for(int j=0;j<4;j++)markerLights.Plate(A(-2.319f+.032f*j,1.945f,.477f),X*.015f,Y*.009f,.551f);
        // Worn indicator lamp above the driver. It throws a muted red pool
        // over the empty seat and doghouse rather than washing out the glass.
        markerLights.Plate(A(-1.701f,2.373f,-.421f),X*.089f,Z*.231f,.393f);
        markerLights.Plate(A(-1.701f,2.382f,-.303f),X*.088f,Y*.017f,.261f);
        markerLights.Disk(A(-1.701f,2.37f,-.421f),X*.257f,Z*.318f,.129f);
        markerLights.Disk(A(-1.612f,1.852f,-.551f),X*.199f,Z*.314f,.04f);
        markerLights.Disk(A(-1.606f,1.852f,.448f),X*.211f,Z*.209f,.018f);
        markerLights.Disk(A(-2.371f,1.883f,.662f),X*.149f,Z*.442f,.046f);
        markerLights.Disk(A(-2.427f,1.884f,-.431f),X*.109f,Z*.572f,.032f);
        markerLights.Disk(A(-2.192f,1.791f,.422f),Z*.651f,Y*.077f,.024f);
        markerLights.Disk(A(-1.403f,2.017f,-.544f),(Y+X*.123f)*.205f,Z*.319f,.041f);
        headlights.Disk(A(-2.223f,1.952f,.238f),Y*.052f,Z*.141f,.051f);
        LampBank.Wire(this,markerLights,headlights,hazards);
    }
}
}
namespace HollowAcre {
public static partial class Site {
    static void RecoveryLampholders(Yard y,Vector3 origin){
        Vector3 A(float x,float h,float z)=>origin+P(x,h,z);
        const string body="42483c",amber="916135",iron="726955",rubber="313730";
        for(int s=-1;s<=1;s+=2){
            // Paired clearance lights locate the rear roofline when both
            // rear doors are latched open. The small side lens repeats it.
            y.Box(A(3.141f,2.761f,s*.992f),P(.043f,.102f,.227f),rubber,0);
            y.Box(A(3.163f,2.761f,s*.992f),P(.014f,.072f,.183f),amber,0);
            y.Box(A(2.641f,2.691f,s*1.303f),P(.196f,.086f,.048f),body,0);
            y.Box(A(2.641f,2.691f,s*1.329f),P(.162f,.053f,.012f),"75372a",0);
            y.Box(A(2.635f,1.218f,s*1.327f),P(.194f,.112f,.058f),body,0);
            y.Box(A(2.635f,1.218f,s*1.36f),P(.166f,.078f,.018f),amber,0);
            y.Box(A(-1.576f,1.326f,s*1.25f),P(.207f,.094f,.039f),body,0);
            y.Box(A(-1.576f,1.326f,s*1.271f),P(.178f,.069f,.015f),amber,0);
            // Cleats tie the lower step into the tail deck. The small
            // angle holds both vertical light units clear of the door hinge.
            y.Box(A(2.988f,1.158f,s*1.007f),P(.067f,.266f,.213f),body,0);
            var support=A(3.59f,.754f,s*.976f);
            y.Box(support,P(.248f,.196f,.064f),body,0);
            y.Box(support-X*.193f-Y*.082f,P(.392f,.048f,.098f),iron,0);
            y.Tube(support+X*.104f,support+X*.138f,.026f,.023f,"8c7558",0,6);
        }
        // The control box overhangs the rear platform. Its pedestal bolts
        // onto the tread and reaches the underside of the housing at 1.017 m.
        var foot=A(3.663f,.924f,0);
        for(int s=-1;s<=1;s+=2){
            y.Box(foot+Z*(s*.101f),P(.284f,.019f,.199f),body,0);
            y.Box(foot+P(.014f,.045f,s*.109f),P(.212f,.108f,.051f),iron,0);
            var bolt=foot+P(.096f,.007f,s*.161f);
            y.Tube(bolt,bolt+Y*.022f,.019f,.017f,"817459",0,6);
        }
        y.Box(foot+P(-.054f,.049f,0),P(.06f,.104f,.238f),body,0);
        y.Hose(new[]{foot+P(.113f,.005f,-.017f),foot+P(.144f,.039f,-.011f),
            foot+P(.129f,.087f,.011f),foot+P(.087f,.105f,.017f)},.019f,"373730",6,7);
        var dome=A(-1.701f,2.396f,-.421f);
        y.Box(dome+Y*.003f,P(.136f,.019f,.282f),body,0);
        y.Box(dome-Y*.013f,P(.091f,.017f,.234f),"663127",0);
        // Cast metal instrument brow, a shortwave set with a scratched
        // frequency window, volume knobs and a wrapped microphone lead.
        var dash=A(-2.257f,1.922f,-.519f);
        for(int k=-1;k<=1;k+=2){
            y.Box(dash+Z*(k*.132f),P(.128f,.135f,.263f),body,0);
            y.Box(dash+P(.006f,.073f,k*.138f),P(.172f,.019f,.275f),iron,0);
        }
        for(int j=0;j<3;j++){
            var p=A(-2.202f,1.926f,-.677f+j*.155f);
            y.Tube(p,p+X*.022f,.065f,.063f,"716f5c",0,10);
            y.Tube(p+X*.018f,p+X*.034f,.052f,.051f,"2d322b",0,10);
        }
        var radio=A(-2.363f,1.949f,.241f);
        for(int k=-1;k<=1;k+=2){
            y.Box(radio+Z*(k*.106f),P(.167f,.154f,.211f),body,0);
        }
        y.Box(radio+P(.086f,.017f,.005f),P(.021f,.056f,.227f),"26332e",0);
        for(int s=-1;s<=1;s+=2){
            var knob=radio+P(.072f,.01f,s*.166f);
            y.Tube(knob,knob+X*.038f,.033f,.029f,"2b2f29",0,8);
            y.Box(knob+X*.041f,P(.006f,.023f,.006f),"a3916d",0);
        }
        y.Box(radio+P(.031f,-.004f,.217f),P(.122f,.064f,.034f),rubber,0);
        y.Hose(new[]{radio+P(.032f,.019f,.203f),radio+P(.108f,.008f,.282f),
            radio+P(.226f,-.106f,.311f),radio+P(.274f,-.154f,.31f),
            radio+P(.305f,-.098f,.298f),radio+P(.308f,-.069f,.283f)},.012f,"423f32",5,0);
        y.BoxQ(radio+P(.31f,-.042f,.277f),P(.09f,.078f,.139f),Quaternion.Euler(0,22,14),rubber,0);
        y.Wire(radio+P(-.066f,.027f,.192f),A(-2.276f,1.871f,.935f),.021f,.008f,rubber,6);
    }
}
}
