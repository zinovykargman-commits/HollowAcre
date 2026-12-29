using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class LowWater {
    const string IntakePaint="487771",RelayPaint="55757a",SupplyPipe="875037",Oxide="6c4b39",GaugeGold="c29554";
    int Roundness(int segments){
        if(!Quest2)return segments;
        return Max(5,RoundToInt(segments*.793f));
    }
    void Run(Vector3 a,Vector3 b,float r,string paint,bool solid=false,int sides=12,float gloss=.536f){
        yard.Tube(a,b,r,r,paint,Wall,Roundness(sides),solid,gloss,.698f,capped:false);
    }
    void Ferrule(Vector3 p,Vector3 axis,float length,float r,string ink,int edges=12,float gloss=.464f){
        var d=axis*(length*.5f);
        yard.Tube(p-d,p+d,r,r,ink,Wall,Roundness(edges),false,gloss,.814f);
    }
    void Collar(Vector3 p,Vector3 axis,float r,string ink,int bolts=0){
        float width=r*.317f+.033f;
        Ferrule(p,axis,width,r*1.234f,ink,14);
        Ferrule(p,axis,.018f,r*1.241f,"3b3730",14);
        if(bolts==0)return;
        var t=Vector3.Cross(axis,Abs(axis.y)>.96f?Z:Y).normalized;
        var u=Vector3.Cross(t,axis);
        float radius=r*1.113f;
        for(int k=0;k<bolts;k++){
            float a=2*PI*(k+.5f)/bolts;
            var v=(t*Cos(a)+u*Sin(a))*radius;
            Ferrule(p+v,axis,width+.047f,.085f*r+.004f,k%3==2?"aa956c":Bare,6);
        }
    }
    void Sweep(Vector3 corner,Vector3 approach,Vector3 depart,float bend,float r,string ink,int sides=12){
        // Constant radius elbow. 'corner' is the intersection of the tangents.
        var c=corner-approach*bend+depart*bend;
        int segments=r>.25f?(Quest2?6:8):(Quest2?4:5);
        var arc=new Vector3[segments+1];
        for(int j=0;j<=segments;j++){
            float alpha=j*(PI*.5f/segments);
            arc[j]=c+bend*(approach*Sin(alpha)-depart*Cos(alpha));
        }
        yard.Hose(arc,r,ink,Roundness(sides),Wall,.485f);
    }
    void Wheel(Vector3 center,Vector3 u,Vector3 v,float radius,string ink="a34028",int spokes=5){
        Vector3 f=Vector3.Cross(v,u).normalized;
        yard.Hoop(center,u*radius,v*radius,radius*.096f,ink,Abs(radius)>.23f?19:14,5,Wall);
        var core=center-f*radius*.315f;
        for(int k=0;k<spokes;k++){
            float a=k*2*PI/spokes;
            var d=u*Cos(a)+v*Sin(a);
            yard.Tube(core,center+d*radius,radius*.114f,radius*.064f,ink,0,5,false,.48f,capped:false);
        }
        Ferrule(core,f,radius*.3f,radius*.244f,ink,9);
        Ferrule(core+f*radius*.188f,f,radius*.135f,radius*.153f,Bare,6);
    }
    Vector3 GaugeCase(Vector3 p,Vector3 u,float r,bool amps=false,float needle=-1,int moving=-1){
        var n=Normal(u);
        yard.Tube(p-n*(r*.639f),p-n*(r*.071f),r*.918f,r*1.081f,Midnight,Wall,18,false,.439f);
        yard.Tube(p-n*r*.142f,p,r*1.15f,r*1.134f,"ac9565",Wall,20,false,.228f);
        yard.GaugeStamp(amps?Gauge.Amps:Gauge.Pressure,p+n*.0021f,u*r*2.047f,Y*r*2.047f,.086f);
        var hub=p+n*.0074f;
        if(needle>=0){
            float a=(225-270*needle)*Deg2Rad;
            var d=u*Cos(a)+Y*Sin(a);
            var side=Vector3.Cross(n,d);
            var x=hub+side*r*.082f-d*r*.194f;
            var y=hub-side*r*.082f-d*r*.194f;
            var tip=hub+d*r*.801f;
            if(moving<0)yard.Blade(x,y,tip,"42251b",true,n);
            else RegisterNeedle(moving,x,y,tip,n,hub,needle);
        }
        Ferrule(hub+n*.004f,n,.012f,r*.089f,"453a2b",9);
        return hub;
    }

    partial void Plant(){
        yard.Subgroup(1);
        MainSet(-1,P(-4.38f,1.543f,.837f));
        yard.Subgroup(2);
        MainSet(1,P(4.21f,1.543f,3.546f));
        yard.Subgroup(3);
        Crossfeed();
        yard.Subgroup(28);NorthGlass();
        yard.Subgroup(29);Crane();
        yard.Subgroup(45);Vent(P(8.82f,2.72f,1.3f),-Z,0);
        yard.Subgroup(47);Vent(P(-21.82f,2.48f,-1),Z,1);
        yard.Subgroup(48);Vent(P(21.82f,2.48f,5),-Z,2);
        yard.Subgroup(51);Vent(P(2.5f,2.58f,24.82f),X,3);
        LineService();
    }
    partial void LineService();

    void MainSet(int s,Vector3 head){
        var u=X*s;
        string paint=s<0?IntakePaint:RelayPaint;
        string rim=s<0?"6f8c79":"768e8c";
        Vector3 main=Flat(head);
        // Separate inertia block and anchor beams. The leg spaces beside the
        // suction bend and behind the coupling remain open to low attacks.
        var bed=main+Z*.993f;
        yard.Box(bed+Y*.251f,P(3.02f,.502f,4.023f),"958a6f",Crack,true,.416f,.714f);
        yard.Box(bed+Y*.504f,P(3.11f,.113f,4.129f),"ae9f86",Wall);
        for(int j=-1;j<2;j+=2){
            var rail=bed+X*j*.791f+Y*.633f;
            yard.Box(rail,P(.231f,.147f,3.915f),Oxide,Wall);
            yard.Box(rail+Y*.074f,P(.315f,.032f,3.93f),Bare,Wall);
            var flange=bed+X*j*1.322f+Y*.59f;
            for(int k=0;k<5;k++){
                var anchor=flange+Z*(-1.793f+.9f*k);
                Ferrule(anchor,Y,.083f,.056f,Tar,6);
                yard.Box(anchor-Y*.019f,P(.175f,.042f,.219f),Ferro,Wall);
            }
        }
        var flangeBase=head-Y*.632f;
        yard.Box(flangeBase,P(2.283f,.413f,.897f),paint,Wall);
        yard.Box(flangeBase-Y*.171f,P(2.347f,.141f,1.083f),rim,Wall);
        yard.Barrier(head-Y*.064f,P(2.236f,1.95f,1.196f));
        // Spiral volute with a genuine tangential discharge, cast front cover,
        // bearing shoulder and a gasket seam between the two shell halves.
        const int turns=24;
        var spiral=new Vector3[turns+1];
        for(int k=0;k<=turns;k++){
            float t=k/(float)turns,angle=(t-1)*2*PI;
            spiral[k]=head+(u*Cos(angle)+Y*Sin(angle))*Lerp(.611f,.895f,t);
        }
        yard.Hose(spiral,.183f,paint,13,Wall,.523f,1.563f);
        yard.Tube(head+Z*.368f,head-Z*.326f,.817f,.833f,paint,Wall,28,false,.531f);
        yard.Tube(head-Z*.322f,head-Z*.411f,.849f,.829f,rim,Wall,28,false,.388f);
        yard.Tube(head-Z*.409f,head-Z*.497f,.699f,.58f,paint,Wall,22,false,.436f);
        yard.Tube(head-Z*.485f,head-Z*.858f,.539f,.387f,paint,Wall,18,false,.442f);
        for(int k=0;k<14;k++){
            float a=k*PI/7;
            var v=X*Cos(a)+Y*Sin(a);
            Ferrule(head+v*.772f-Z*.421f,Z,.056f,.044f,k%4==0?Crown:Tar,6);
            if((k&1)==0)yard.Rod(head+v*.618f-Z*.44f,head+v*.395f-Z*.765f,.057f,rim,Wall);
        }
        Collar(head-Z*.86f,Z,.398f,"8b8671",8);
        var suction=head-Z*1.681f;
        Run(head-Z*.871f,suction+Z*.64f,.378f,"757669",false,16);
        Sweep(suction,-Z,-Y,.64f,.378f,"757669",16);
        Run(suction-Y*.639f,Flat(suction),.378f,"757669",true,16);
        Collar(Flat(suction)+Y*.823f,Y,.377f,"966849",6);
        Ferrule(Flat(suction)+Y*.122f,Y,.244f,.604f,"625c4b",18);
        Ferrule(Flat(suction)+Y*.244f,Y,.061f,.52f,"a5855b",18);
        yard.Barrier(suction-Y*.26f,P(.742f,1.206f,1.29f));
        var discharge=head+u*.895f;
        float y=s<0?6.503f:5.618f;
        var end=Flat(discharge)+Y*y;
        Run(discharge,end-Y*.708f,.283f,paint,true,16);
        Sweep(end,Y,u,.71f,.283f,paint,16);
        Run(end+u*.701f,P(8.85f*s,y,end.z),.281f,paint,false,14);
        Collar(discharge+Y*.822f,Y,.291f,rim,8);
        Collar(end-Y*1.101f,Y,.294f,rim);
        Collar(end+u*1.1f,u,.285f,rim,6);
        Ferrule(P(8.763f*s,y,end.z),u,.19f,.474f,"524f40",18);
        // A down-geared isolation wheel. The rod actually seats in the rising spindle.
        var valve=discharge+Y*1.264f;
        yard.Tube(valve-Y*.258f,valve+Y*.096f,.317f,.387f,paint,Wall,13);
        yard.Tube(valve+Y*.094f,valve+Y*.361f,.385f,.296f,paint,Wall,13);
        Ferrule(valve-Z*.356f,Z,.306f,.174f,Crown,12);
        Ferrule(valve-Z*.537f,Z,.221f,.067f,Bare,7);
        Wheel(valve-Z*.688f,X,Y,.343f,s<0?"b24d2b":"b88442");
        var neck=head-u*.265f+Y*.728f;
        Run(neck,neck+Y*.574f,.056f,Crown,false,8);
        GaugeCase(neck+Y*.576f-Z*.092f,X,.221f,false,s<0?.323f:.116f,s<0?0:1);
        // The governor and the long finned motor are separate castings with
        // a bronze coupling guard. The shaft remains level through both.
        var motor=head+Z*2.021f;
        yard.Box(motor-Y*.672f,P(1.456f,.321f,1.709f),Ferro,Wall);
        yard.Barrier(motor-Y*.088f,P(1.823f,1.756f,2.041f));
        Ferrule(head+Z*.739f,Z,.781f,.273f,Bare,12);
        Ferrule(head+Z*.668f,Z,.457f,.428f,Ochre,16);
        yard.Tube(motor-Z*.963f,motor+Z*.859f,.759f,.766f,paint,Wall,20,false,.498f);
        for(int k=0;k<22;k++){
            float a=k*360f/22;
            var q=Quaternion.AngleAxis(a,Z);
            yard.BoxQ(motor+q*(Y*.781f),P(.057f,.149f,1.476f),q,rim,Wall,false,.649f,.494f);
        }
        Ferrule(motor-Z*.831f,Z,.178f,.821f,paint,20);
        Ferrule(motor+Z*.811f,Z,.131f,.842f,rim,20);
        yard.Tube(motor+Z*.854f,motor+Z*1.051f,.814f,.679f,paint,Wall,22);
        Ferrule(motor+Z*1.056f,Z,.055f,.602f,Midnight,20);
        for(int k=-4;k<=4;k++){
            float h=k*.113f;
            float r=Sqrt(.34f-h*h);
            var blade=motor+Z*1.094f+Y*h;
            yard.Box(blade,P(2*r,.038f,.068f),rim,Wall);
        }
        var cap=motor-u*.716f;
        yard.Box(cap,P(.496f,.745f,.812f),paint,Wall,true);
        yard.Box(cap-u*.224f,P(.094f,.831f,.868f),rim,Wall);
        Plaque(Gauge.Motor,cap-u*.297f,Z*(-s),.391f,.231f,.06f);
        for(int i=0;i<2;i++){
            var port=cap+Z*(i==0?-.195f:.199f);
            yard.Bend(port-Y*.304f,port-Y*.73f-u*.424f,Flat(port)-u*.379f,.049f,Tar,6,6,Wall);
            Ferrule(port-Y*.406f,Y,.17f,.081f,Bare,6);
        }
        var serial=main+X*(-s*1.018f)+P(0,.322f,-1.05f);
        Plaque(s<0?Gauge.One:Gauge.Two,serial,X,.334f,.351f,.084f);
    }

    void Crossfeed(){
        // The lower tangent of this exposed line is also the traversable
        // underside of the crab ambush. No brackets over its 3 m crawl.
        Vector3 spine=P(0,3.987f,-5);
        Run(spine-X*7.971f,spine+X*7.971f,.347f,SupplyPipe,false,18,.489f);
        for(int s=-1;s<2;s+=2){
            Vector3 u=X*s,elbow=spine+u*8.531f;
            Sweep(elbow,u,Y,.579f,.347f,SupplyPipe,15);
            Run(elbow+Y*.574f,elbow+Y*1.031f,.348f,SupplyPipe,false,14);
            Ferrule(elbow+Y*1.029f,Y,.145f,.437f,Ferro,15);
            Sweep(elbow+Y*1.527f,Y,-Z,.491f,.347f,SupplyPipe,14);
            Run(elbow+Y*1.527f-Z*.476f,elbow+Y*1.527f-Z*4.843f,.347f,SupplyPipe,false,14);
            Collar(spine+u*7.719f,u,.352f,"a07050",6);
            float x=s<0?-4.77f:4.189f;
            Vector3 clamp=spine+X*x;
            Collar(clamp,X,.347f,"87674e",8);
            yard.Box(clamp+Y*.428f,P(.39f,.131f,.811f),Ferro,Wall);
            for(int k=-1;k<2;k+=2){
                var bracket=clamp+Z*(.319f*k);
                Run(bracket+Y*.39f,bracket+Y*5.619f,.028f,Bare,false,5);
                Ferrule(bracket+Y*.527f,Y,.117f,.059f,Tar,6);
            }
            var stripe=clamp+u*.669f;
            Ferrule(stripe,X,.187f,.351f,Ochre,18);
            Ferrule(stripe+u*.188f,X,.04f,.351f,Crown,18);
        }
        var pit=spine+X*.61f;
        Ferrule(pit,X,.091f,.366f,Crown,18);
        var overflow=pit-Z*.391f;
        Ferrule(overflow,Z,.254f,.104f,Crown,9);
        Wheel(overflow-Z*.153f,X,Y,.198f,Ochre,4);
    }

    void NorthGlass(){
        // A single monumental daylight opening. Fan blades remain in silhouette
        // against the sky; the guards, braces and lower gallery cast real shadows.
        var center=P(-1.115f,6.256f,11.414f);
        const float r=2.338f;
        Ferrule(center+Z*.284f,Z,.253f,r+.357f,"485d5a",36);
        Ferrule(center+Z*.118f,Z,.184f,r+.202f,"758479",36);
        Ferrule(center+Z*.055f,Z,.13f,r+.109f,"343f3d",36);
        yard.Tube(center+Z*.027f,center-Z*.021f,r,r,"85a9ab",-1,36,false,1.05f);
        Fanlight(center,r);
        for(int k=-4;k<=4;k++){
            float x=k*.479f;
            var h=Sqrt(r*r-x*x);
            yard.Box(center+X*x-Z*.043f,P(.044f,2*h,.061f),"434e43",Wall);
        }
        var hub=center-Z*.154f;
        yard.Rotor(hub,-Z,15.674f,43f,(rotor)=>{
            for(int k=0;k<7;k++){
                float theta=k*2*PI/7;
                Vector3 Arc(float angle,float length,float depth=0)=>hub+(X*Cos(angle+theta)+Y*Sin(angle+theta))*length-Z*depth;
                Vector3 a=Arc(0,.336f),b=Arc(.494f,.325f),c=Arc(.01f,1.424f,-.051f),d=Arc(.456f,1.348f,.045f);
                Vector3 e=Arc(.163f,2.123f,-.049f),f=Arc(.332f,2.241f,.017f);
                rotor.Facet(a,b,d,c,"44534a",Wall,.43f,.56f,true,-Z);
                rotor.Facet(c,d,f,e,"343e3a",Wall,.43f,.57f,true,-Z);
                rotor.Blade(e,f,Arc(.174f,2.235f),"47584b",true,-Z);
            }
        });
        spindle=yard.root.GetChild(yard.root.childCount-1);
        yard.Hoop(hub-Z*.091f,X*r,Y*r,.089f,"736e5c",32,6,Wall);
        for(int k=0;k<5;k++){
            float a=k*PI*2/5-.314f;
            var d=X*Cos(a)+Y*Sin(a);
            yard.Rod(hub-Z*.192f,hub-Z*.109f+d*2.517f,.112f,Ferro,Wall);
            Ferrule(hub-Z*.144f+d*2.512f,Z,.171f,.119f,Tar,7);
        }
        Ferrule(hub-Z*.171f,Z,.228f,.425f,"394742",19);
        Ferrule(hub-Z*.314f,Z,.073f,.364f,"a28455",17);
        Ferrule(hub-Z*.369f,Z,.047f,.237f,Tar,11);
        var sign=P(4.793f,5.064f,11.579f);
        foreach(int s in new[]{-1,1}){
            var upright=sign+X*(s*1.89f)+Z*.142f;
            yard.Box(upright,P(.116f,1.741f,.209f),Tar,Wall);
            yard.Rod(upright+Y*.218f-Z*.105f,upright+Y*1.264f+Z*.111f,.08f,Bare);
        }
        Plaque(Gauge.Seal,sign,X,5.02f,1.142f,.116f);
    }

    void Crane(){
        // Riveted overhead bridge. The unused hook hangs away from the line
        // traversed by the crew, to the left of the daylight fan.
        const float z=3.84f;
        for(int k=-1;k<2;k+=2){
            yard.Box(P(7.933f*k,7.562f,.948f),P(.392f,.397f,21.41f),Ferro,Wall);
            yard.Box(P(7.933f*k,7.823f,.948f),P(.089f,.176f,21.439f),Bare,Wall);
            var beam=P(0,7.967f,z+k*.606f);
            yard.Box(beam,P(16.573f,.548f,.124f),"a76f39",Wall);
            for(int s=-1;s<2;s+=2)yard.Box(beam+Y*(.239f*s),P(16.663f,.093f,.341f),"947248",Wall);
            for(int n=-6;n<=6;n++)yard.Box(beam+X*(1.178f*n),P(.07f,.504f,.266f),"5c5039",Wall);
        }
        var carriage=P(-5.643f,7.736f,z);
        yard.Box(carriage,P(1.985f,.453f,1.716f),Ferro,Wall);
        Ferrule(carriage-Y*.291f,X,1.881f,.282f,"615a46",11);
        var tackle=carriage-Y*3.551f;
        for(int s=-1;s<2;s+=2){
            var block=tackle+X*(.237f*s);
            Run(block,carriage-Y*.391f+X*(.704f*s),.031f,Tar,false,5);
            Run(block,carriage-Y*.391f+X*(.128f*s),.029f,Bare,false,5);
            Ferrule(block,Z,.35f,.229f,Tar,10);
        }
        yard.Box(tackle-Y*.066f,P(.879f,.431f,.497f),"bf8b43",Wall);
        Ferrule(tackle-Y*.388f,Y,.289f,.136f,Tar,9);
        yard.Hose(new[]{tackle-Y*.487f,tackle-X*.256f-Y*.738f,tackle-X*.167f-Y*1.028f,tackle+X*.135f-Y*1.058f,
            tackle+X*.281f-Y*.887f,tackle+X*.221f-Y*.704f},.105f,Bare,8,0,.42f,.53f);
    }
    void Vent(Vector3 p,Vector3 u,int variant){
        // The source pose is on the old wall face. Broken blades are folded
        // outward at opposite ends leaving a clean body-width central opening.
        var n=Normal(u);var q=Frame(u);var mid=p+n*.02f;
        yard.BoxQ(mid,P(1.846f,1.266f,.075f),q,"44443c",Wall);
        yard.BoxQ(mid+n*.047f,P(1.641f,1.088f,.029f),q,"121617",Wall);
        for(int s=-1;s<2;s+=2){
            yard.BoxQ(mid+u*(.855f*s)+n*.078f,P(.097f,1.151f,.203f),q,"817b67",Wall);
            yard.BoxQ(mid+Y*(.584f*s)+n*.083f,P(1.795f,.092f,.212f),q,Bare,Wall);
            for(int j=-1;j<2;j+=2)Ferrule(mid+Y*(.59f*j)+u*(.851f*s)+n*.183f,n,.039f,.043f,Tar,6);
            float sign=variant%2==0?1:-1;
            var pivot=mid+Y*(s*.488f)+n*.146f;
            yard.BoxQ(pivot,P(1.626f,.081f,.158f),q*Quaternion.AngleAxis(-23,Vector3.right),Ferro,Wall);
            var at=mid+u*.77f*sign*s+n*.11f+Y*(.25f*s);
            var free=at-u*(.49f*sign*s)-Y*.063f+n*(s>0?.343f:.25f);
            yard.Rod(at,free,.081f,"ac9271",Wall,false,.126f);
        }
        var cord=mid+u*.777f+n*.136f-Y*.238f;
        yard.Wire(cord,cord-u*.144f-Y*.673f+n*.192f,.174f,.024f,Tar,5);
        for(int k=0;k<3;k++){
            var tail=mid-u*(.579f+.057f*k)-Y*.596f+n*.114f;
            yard.Blade(tail-u*.025f,tail+u*.037f,p-u*(.423f+.041f*k)-Y*(.981f+.098f*k)+n*.015f,"523023",true,n);
        }
    }
}
}
