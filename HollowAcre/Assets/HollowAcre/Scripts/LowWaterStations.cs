using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public sealed partial class LowWater {
    sealed class Starter {
        internal Transform stem,needle,legend;
        internal Renderer ring,beacon;
        internal float load,travel,remember=-1;
    }
    readonly Starter[] starters={new Starter(),new Starter()};
    bool wasDark=false;
    static readonly Color amber=Hex("ff9d35"),green=Hex("5be2ac"),unlit=Hex("4c2a1d");
    partial void Terminals(){
        yard.Subgroup(4);StarterCabinet(0);OpenCase(Ammo[1],Z);
        yard.Subgroup(5);StarterCabinet(1);OpenCase(Ammo[2],-Z);
        yard.Subgroup(6);Cage();OpenCase(Ammo[0],X);
        yard.Subgroup(7);OpenCase(Ammo[3],X);
        yard.Subgroup(0);
    }
    partial void LiveParts(Vector3 eye,float clock,float dt,int pumpMask,bool blackout,bool restart){
        if(blackout!=wasDark||restart){
            wasDark=blackout;
            foreach(var glow in yard.halos)glow.gameObject.SetActive(!blackout);
        }
        for(int k=0;k<2;k++){
            var control=starters[k];
            bool active=(pumpMask&(1<<k))!=0;
            var flap=control.legend;
            if(flap.gameObject.activeSelf!=active)flap.gameObject.SetActive(active);
            if(active){
                float arc=1-SmoothStep(0,1,InverseLerp(.27f,.68f,machines[k].age));
                flap.localRotation=Quaternion.AngleAxis(arc*87,X);
            }
            float goal=active?1f:pumpProgress[k], stroke=active?.63f:Clamp01(goal*7);
            float demand=active?(k==0?MainPressure(machines[k].age,k):MainCurrent(machines[k].age,k)):(k==0?.103f:.024f);
            if(active){
                stroke+=.37f*relief[k];
                demand*=k==0?Lerp(.26f,1,recharge[k])*(1-.391f*crossFeed[k]):Lerp(1.15f,1,recharge[k])*(1+.173f*crossFeed[k]);
            }
            int stage=priming[k];
            if(!active){
                if(stage==1)demand=.879f+.084f*Sin(clock*19.4f);
                else if(stage==2){demand=.51f+.63f*(goal-.742f);stroke=Clamp01((goal-.742f)*19);}
                else if(stage==3)demand=.987f;
                else demand+=goal*2.69f;
                if(stage==1)stroke*=1-eased[k];
            }
            control.load=restart?demand:MoveTowards(control.load,demand,dt*(active?(k==0?1.717f:4.213f):1.314f));
            MeterMotion(k,clock,dt,restart);
            control.travel=restart?stroke:MoveTowards(control.travel,stroke,dt*6.88f);
            control.stem.localPosition=Pumps[k]+Z*(.035f+control.travel*.032f);
            var angle=225-270*control.load+(active?1.61f*Sin(24.73f*clock+k)+.87f*Sin(33.35f*clock-2*k):.94f*Sin(clock*1.54f));
            control.needle.localRotation=Quaternion.AngleAxis(angle,Z);
            float pulse=.5f+.5f*Sin(clock*12.96f);
            float strength=active?2+recharge[k]+relief[k]*2:goal+stage*6+(stage==1?pulse:0);
            if(Abs(strength-control.remember)>.009f||restart){
                control.remember=strength;
                if(stage!=0){
                    var cue=stage==1?Color.Lerp(overload,Hex("ffe5a9"),pulse):stage==2?running:overload;
                    Paint(control.ring,cue);Paint(control.beacon,cue);continue;
                }
                Paint(control.ring,active?Color.Lerp(amber,green,Clamp01(recharge[k]-relief[k])):Color.Lerp(amber,Hex("ffe697"),goal));
                Paint(control.beacon,active?green:Color.Lerp(unlit,amber,goal));
            }
        }
        DrapeScrap(eye,restart);
        Atmospheric(eye,clock,dt,pumpMask,blackout,restart);
    }
    partial void Atmospheric(Vector3 eye,float clock,float dt,int pumpMask,bool blackout,bool restart);

    void StarterCabinet(int id){
        var p=Pumps[id];
        var basePt=Flat(p);
        var unit=starters[id];
        string door=id==0?"65857c":"965943",lip=id==0?"8a9582":"ad805f";
        var face=p+Z*.172f;
        // Four ceramic stand-offs keep the high voltage cabinet out of the
        // water. The concrete footing is wide enough to protect the pipes.
        yard.Box(basePt+P(0,.138f,.54f),P(1.724f,.276f,1.013f),"817962",Crack,true,.683f,.764f);
        yard.Box(basePt+P(0,.279f,.54f),P(1.716f,.068f,1.008f),Ferro,Wall);
        for(int k=-1;k<2;k+=2){
            var foot=basePt+X*.523f*k;
            for(int j=0;j<2;j++){
                var port=foot+P(0,.375f,.296f+j*.413f);
                Ferrule(port,Y,.166f,.098f,Crown,8);
                Ferrule(port+Y*.023f,Y,.081f,.123f,Midnight,9);
            }
        }
        yard.Box(p+Z*.516f+Y*.037f,P(1.438f,1.546f,.636f),"54594d",Wall,true,.54f,.519f);
        yard.Box(p+Z*.536f+Y*.814f,P(1.616f,.091f,.856f),Ferro,Wall);
        yard.Box(p+Z*.536f+Y*.859f,P(1.632f,.03f,.871f),lip,Wall);
        yard.Box(face,P(1.372f,1.423f,.052f),Tar,Wall);
        yard.Press(face-Z*.026f,X*1.349f,Y*1.415f,.031f,.026f,door,lip,Wall,.597f,.469f);
        yard.Barrier(p+Z*.135f,P(1.33f,1.377f,.11f));
        var panel=face-Z*.054f;
        for(int s=-1;s<2;s+=2){
            var edge=panel+X*(s*.624f);
            for(int j=0;j<3;j++){
                Ferrule(edge+Y*(.59f*(j-1)),Z,.027f,.022f,"d2bf91",6);
            }
            var side=p+X*(s*.727f)+Z*.514f;
            for(int j=0;j<8;j++){
                var slit=side+Y*(.098f+j*.064f);
                yard.Box(slit,P(.027f,.044f,.421f),Tar,Wall);
                yard.Box(slit+Y*.024f,P(.063f,.031f,.413f),"7c8172",Wall);
            }
            var inlet=side-Y*.367f;
            Ferrule(inlet,X,.147f,.124f,lip,8);
            yard.Bend(inlet+X*(.013f*s),inlet+X*(s*.398f),inlet+X*(s*.389f)-Y*.39f,.052f,Tar,6,6,Wall);
            Run(inlet+X*(s*.389f)-Y*.381f,Flat(inlet)+X*(s*.389f),.052f,Tar,false,6);
        }
        for(int j=-1;j<2;j+=2){
            var hinge=panel-X*.677f+Y*(j*.429f)+Z*.037f;
            Ferrule(hinge,Y,.231f,.034f,Bare,7);
            Ferrule(hinge,Y,.094f,.041f,Tar,7);
        }
        Plaque(id==0?Gauge.Intake:Gauge.Relay,panel+Y*.528f-Z*.027f,X,.925f,.231f,.101f,Bare);
        // The pressure and current needles follow the same starter as the
        // large discharge gauge in the pump hall.
        var hub=GaugeCase(panel+P(-.372f,.169f,-.088f),X,.159f,id!=0);
        // Enamel sectors on the glass. The small brass end stops frame
        // the relief range, and the right edge is overpressure red.
        for(int step=0;step<11;step++){
            float a=(32.5f-step*6.8f)*Deg2Rad;
            var radial=P(Cos(a),Sin(a),0);
            var at=hub+radial*.142f+Z*.0028f;
            string ink=step==0||step==10?"533422":step<9?"ce7726":"8e271a";
            var width=step==0||step==10?.018f:.011f;
            yard.BoxQ(at,P(width,.0178f,.002f),Quaternion.AngleAxis(a*Rad2Deg,Z),ink,Wall,rough:.589f);
        }
        unit.needle=Node("Ammeter / spindle "+id,root,hub);
        Solid(unit.needle,"Counterweight",X*.046f,P(.159f,.011f,.004f),"632718",.61f);
        GaugeCase(panel+P(.392f,.148f,-.065f),X,.112f,id==0,id==0?.074f:.861f,id+2);
        Plaque(Gauge.Start,panel-Y*.237f-Z*.029f,X,.565f,.094f,.095f);
        unit.legend=yard.VentLegend(panel-Y*.19f-Z*.037f);
        yard.Box(panel-Y*.421f,P(.674f,.211f,.019f),Midnight,Wall);
        for(int j=0;j<4;j++)yard.Box(panel+P(0,-.351f-j*.047f,-.031f),P(.692f,.033f,.047f),lip,Wall);
        for(int s=-1;s<2;s+=2){
            var side=p+X*(s*.191f);
            yard.Rod(side+Z*.118f-Y*.114f,side+Z*.118f+Y*.161f,.039f,Ochre);
            yard.Hose(new[]{side+Z*.113f+Y*.134f,side+Z*.016f+Y*.131f,side-Z*.038f+Y*.081f,
                side-Z*.039f-Y*.061f,side+Z*.013f-Y*.115f,side+Z*.11f-Y*.119f},.023f,Ochre,7,Wall,.384f);
        }
        Ferrule(p+Z*.096f,Z,.068f,.168f,Midnight,18);
        Ferrule(p+Z*.071f,Z,.046f,.142f,"b8a064",18);
        var ring=Solid(root,"Pilot lamp / "+id,p+Z*.047f,P(.241f,.006f,.241f),"ffffff",1.08f,PrimitiveType.Cylinder);
        ring.localRotation=Quaternion.AngleAxis(90,X);unit.ring=ring.GetComponent<Renderer>();
        unit.stem=Solid(root,"Spring return / "+id,p+Z*.035f,P(.196f,.036f,.196f),"aea68a",.23f,PrimitiveType.Cylinder,Art.iron);
        unit.stem.localRotation=ring.localRotation;
        Solid(unit.stem,"Cap",-Y*1.034f,P(.872f,.062f,.872f),"812819",.616f,PrimitiveType.Cylinder,Art.iron);
        var cage=p+P(.424f,.914f,.317f);
        Ferrule(cage,Y,.095f,.134f,Midnight,12);
        unit.beacon=Solid(root,"Oil lamp / "+id,cage+Y*.137f,P(.183f,.096f,.183f),"ffffff",1.1f,PrimitiveType.Cylinder).GetComponent<Renderer>();
        Ferrule(cage+Y*.238f,Y,.035f,.107f,Bare,11);
        for(int j=0;j<5;j++){
            var strut=cage+Tooth(.105f,0,j*PI*.4f);
            Run(strut+Y*.025f,strut+Y*.232f,.008f,Ferro,false,4);
        }
        Paint(unit.ring,amber);Paint(unit.beacon,unlit);
        // Armoured feed on the back. No blank control box when the squad
        // loops around from the north return.
        var cover=p+Z*.847f;
        yard.Press(cover,-X*1.142f,Y*1.327f,.026f,.043f,door,lip);
        Plaque(Gauge.Automatic,cover+P(-.113f,.172f,.072f),-X,.477f,.339f,.073f);
        for(int k=0;k<3;k++){
            var cable=cover+P(.35f-.317f*k,-.496f,.056f);
            Ferrule(cable,Z,.12f,.071f,Bare,7);
            yard.Hose(new[]{cable,cable+Z*.15f,cable+Z*.253f-Y*.177f,cable+Z*.262f-Y*.582f},.042f,Tar,6,0);
        }
        var tube=basePt+P(-.522f,0,.692f);
        Run(tube+Y*1.921f,tube+Y*(id==0?4.45f:4.66f),.118f,Oxide,false,10);
        Collar(tube+Y*2.164f,Y,.14f,Bare);
        Run(tube+X*.27f+Y*1.921f,tube+X*.27f+Y*(id==0?4.45f:4.66f),.074f,Tar,false,8);
    }

    void Scissor(Vector3 p,Vector3 u,int count,float w,float h){
        // The cage is parked down with the front gate folded at its stops.
        var n=Normal(u);var q=Frame(u);
        for(int j=0;j<=count;j++){
            var joint=p+u*(w*(j-(float)count*.5f));
            yard.BoxQ(joint+Y*(h*.5f),P(.049f,h,.057f),q,Ferro,Wall);
            if(j==count)continue;
            for(int k=0;k<2;k++){
                var pin=joint+Y*(.124f+k*(h*.5f-.091f))+n*.052f;
                var rise=Y*(h*.5f-.216f);
                yard.Rod(pin,pin+rise+u*w,.037f,"93806a",Wall,false,.026f);
                yard.Rod(pin+u*w+n*.032f,pin+rise+n*.032f,.038f,"736b53",Wall,false,.028f);
                if(j%2==1)Ferrule(pin+(rise+u*w)*.5f+n*.031f,n,.059f,.038f,Bare,6);
            }
        }
        for(int k=0;k<3;k++)yard.BoxQ(p+Y*(.097f+k*(h*.5f-.095f)),P(w*count+.099f,.122f,.078f),q,"524f3f",Wall);
    }
    // The folded gate sits clear of the half-metre navigation row at Z -18.
    const float cageCenter=-20.719f,cageWidth=5.035f,cageDepth=4.064f,cageHeight=.044f;
    public static float Grade(float x,float z)=>Abs(x)<=cageWidth*.5f&&Abs(z-cageCenter)<=cageDepth*.5f?cageHeight:0;
    void Cage(){
        var pivot=Z*cageCenter;
        var middle=pivot+Y*(cageHeight*.5f);
        var slab=P(cageWidth,cageHeight,cageDepth);
        yard.Box(middle,slab,"796d5a",Grate,false,.754f,.486f);
        var deck=yard.Barrier(middle,slab,0,"Cargo deck");
        deck.gameObject.layer=10;
        deck.contactOffset=.0012f;
        var roof=pivot+Y*3.294f;
        yard.Box(roof,P(5.276f,.239f,cageDepth+.157f),"544f40",Sheet,false,.473f,.794f);
        var sill=roof+Z*(cageDepth*.5f+.07f);
        yard.Box(sill,P(5.741f,.453f,.312f),"78654c",Wall);
        yard.Box(sill-Z*.158f-Y*.175f,P(5.523f,.098f,.572f),"a69366",Wall);
        Plaque(Gauge.Lift,sill+Z*.186f,-X,1.313f,.342f,.12f);
        yard.Box(P(0,1.525f,-22.719f),P(5.022f,3.047f,.137f),"302f2a",Sheet,true,.91f,.94f);
        Scissor(P(0,.065f,-22.564f),-X,9,.526f,2.91f);
        var p=Exit;
        for(int s=-1;s<2;s+=2){
            Vector3 u=X*s;
            var side=pivot+u*2.526f;
            yard.Box(side+Y*.528f,P(.122f,1.057f,cageDepth-.155f),"58584c",Sheet,true,.539f,.739f);
            yard.Box(side+Y*.997f,P(.181f,.132f,cageDepth-.103f),"b08847",Wall);
            yard.Box(side+Y*1.526f,P(.071f,1.098f,cageDepth-.344f),"5d6252",Grate);
            yard.Box(side+Y*2.114f,P(.144f,.089f,cageDepth+.03f),"777360",Wall);
            for(int j=-1;j<2;j++){
                var rail=side+Z*(cageDepth*.5f-.083f)*j;
                yard.Box(rail+Y*1.641f,P(.206f,3.229f,.211f),j==0?"8a7254":"826349",Wall,true);
                yard.Box(rail+Y*.196f,P(.274f,.391f,.291f),Tar,Wall);
                yard.Box(rail+Y*2.979f,P(.311f,.264f,.284f),Tar,Wall);
                if(j!=1)continue;
                shutterKey=yard.FoldedLeaves(rail,u,Wall,Bare);
            }
            var shaft=side+u*.214f;
            Ferrule(shaft+Y*2.094f,Y,4.187f,.121f,Midnight,8);
            Ferrule(shaft+Y*3.409f,Z,.393f,.297f,Bare,13);
            Ferrule(shaft+Y*3.409f,Z,.454f,.147f,Oxide,10);
            Run(shaft+u*.269f+Y*3.409f,shaft+u*.269f+Y*4.31f,.049f,Tar,false,6);
            var rim=side+Z*(cageDepth*.5f-.014f);
            yard.Box(rim+Y*1.672f+u*.309f,P(.273f,3.336f,.276f),Ferro,Wall);
            for(int k=0;k<5;k++){
                var anchor=rim+Y*(.439f+.499f*k)+u*.304f+Z*.141f;
                yard.Facet(anchor-X*.138f-Y*.171f,anchor-X*.138f,anchor+X*.138f+Y*.153f,anchor+X*.138f-Y*.022f,
                    "bc8747",Wall,.6f,.615f,true,Z);
            }
        }
        // The elevator call button is on the left, reachable from the cage.
        yard.Box(p-X*.168f+Y*.035f,P(.222f,1.369f,.417f),"8f6b36",Wall,true,.684f,.48f);
        yard.Press(p-X*.054f,Z*.397f,Y*1.359f,.017f,.018f,"a3864e","c69f50");
        Plaque(Gauge.Tare,p+P(-.211f,.336f,.674f),Z,.456f,.321f,.069f);
        for(int k=-1;k<2;k+=2){
            var indicator=p+Z*(k*.063f)+Y*.438f;
            Ferrule(indicator-X*.026f,X,.039f,.051f,"4c432e",8);
            yard.Tube(indicator-X*.014f,indicator+X*.009f,.038f,.034f,
                k<0?"a76a30":"473d32",-1,9,false,k<0?1.021f:.417f);
        }
        Ferrule(p-X*.027f,X,.044f,.158f,Midnight,17);
        Ferrule(p-X*.009f,X,.014f,.129f,"ab9b6b",16);
        yard.Tube(p-X*.009f,p+X*.013f,.109f,.098f,"f29646",-1,16,false,1.05f);
        for(int k=-1;k<=1;k++)yard.Box(p+P(-.028f,-.334f+k*.061f,0),P(.032f,.037f,.191f),Tar,Wall);
        Plaque(Gauge.Works,P(2.375f,1.341f,-20.4f),-Z,.542f,.396f,.066f);
        var lo=P(0,3.146f,-20.441f);
        yard.Box(lo,P(1.494f,.153f,.406f),Ferro,Wall);
        yard.Box(lo-Y*.071f,P(1.365f,.048f,.369f),Ivory,-1,false,.4f,1.06f);
        for(int j=-3;j<=3;j++)yard.Box(lo-Y*.099f+X*(j*.184f),P(.02f,.018f,.414f),Tar,Wall);
        for(int s=-1;s<2;s+=2){
            var upright=P(s*2.697f,3.326f,sill.z+.017f);
            yard.Wire(upright,upright+X*s*2.867f+Y*.747f,.506f,.058f,Tar,9);
            yard.Bend(upright+X*s*2.867f+Y*.747f,upright+X*s*3.331f+Y*.87f,upright+X*s*3.483f+Y*.456f,.052f,Tar,6,5);
        }
    }
    void OpenCase(Vector3 top,Vector3 u){
        Vector3 n=Normal(u);Quaternion q=Frame(u);
        void Bit(float x,float y,float z,float w,float h,float d,string tone,int surface=Wall,bool solid=false,float polish=.626f){
            yard.BoxQ(top+u*x+Y*y+n*z,P(w,h,d),q,tone,surface,solid,.891f,polish);
        }
        // Sealed caddies sitting on a stainless cart. The open case contains
        // loose patrol magazines, paper sleeves and a sealed pistol carton.
        Bit(0,-.665f,0,1.107f,.63f,.699f,"534f3d",Sheet,true);
        Bit(0,-.348f,0,1.179f,.117f,.766f,"85866b");
        Bit(0,-.785f,0,1.141f,.063f,.721f,Midnight);
        Bit(0,-.196f,0,.912f,.206f,.563f,"4b5043",0,true);
        Bit(0,-.063f,0,.961f,.058f,.593f,"8e8d65");
        Bit(0,-.035f,0,.829f,.051f,.47f,Tar,Wall);
        Bit(0,-.136f,.288f,.893f,.049f,.036f,"b0894c");
        for(int s=-1;s<2;s+=2){
            Bit(.431f*s,-.049f,0,.061f,.142f,.579f,Reed);
            Bit(.316f*s,-.153f,.307f,.097f,.14f,.031f,Midnight);
            Bit(.316f*s,-.113f,.324f,.058f,.109f,.022f,Bare);
            Bit(.493f*s,-.658f,.353f,.067f,.628f,.04f,Bare);
            Bit(.513f*s,-.916f,0,.123f,.119f,.749f,Tar);
        }
        var lid=top-n*.274f-Y*.037f;
        var up=Y*.975f-n*.221f;
        var face=Vector3.Cross(up,u).normalized;
        yard.BoxQ(lid+up*.269f,P(.943f,.541f,.089f),Quaternion.LookRotation(-face,up),"75826b",Wall);
        yard.Press(lid+up*.265f+face*.044f,u*.825f,up*.45f,.027f,.018f,"373b34","8e916a");
        yard.Stamp(Print.Resupply,lid+up*.289f+face*.064f,u*.717f,up*.192f,"ececd2",.141f);
        yard.Stamp(Print.Cartridges,top+n*.357f-Y*.566f,u*.339f,Y*.163f,"e0d9b5",.069f);
        for(int j=0;j<4;j++){
            float x=-.334f+.094f*j;
            Bit(x,.036f,0,.068f,.118f,.211f,"424844");
            Bit(x,.104f,0,.079f,.019f,.234f,"262f2f");
            Bit(x,.116f,.015f,.052f,.008f,.043f,"b09d6e");
        }
        Bit(.197f,.034f,-.087f,.342f,.114f,.187f,"9c855b");
        Bit(.212f,.047f,.126f,.288f,.128f,.197f,"80734e");
        yard.Stamp(Print.Cartridges,top+u*.197f+Y*.093f-n*.087f,u*.281f,-n*.139f,"bfa887");
        yard.Stamp(Print.Cartridges,top+u*.212f+Y*.114f+n*.126f,u*.256f,-n*.119f,"d1bd8d");
    }
}
}
