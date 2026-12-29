using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void Pumps(Yard y){
        // Two circuits. The worn ceiling fluorescent is running on one tube.
        PlantLamp(y,P(-17.9f,3.016f,2),Z,1.45f,3.812f,"bdcbb9",true);
        y.Rod(P(-17.9f,3.808f,.647f),P(-17.9f,3.808f,3.689f),.059f,"625c4e",3);
        y.Rod(P(-17.9f,3.829f,.873f),P(-17.9f,3.408f,.873f),.062f,"545542");
        y.Rod(P(-17.9f,3.829f,3.531f),P(-17.9f,3.408f,3.531f),.062f,"545542");
        var pendant=P(-20.427f,2.765f,-6.354f);
        Lamp(y,pendant,"f1b677",.256f);
        y.Wire(pendant+Y*.73f,P(-19.46f,3.462f,-7.346f),.15f,.024f,"4a443d",6);
        y.Hoop(pendant-Y*.086f,X*.109f,Z*.109f,.009f,"595346",9,4);
        for(int j=-1;j<=1;j+=2)y.Rod(pendant+Z*.136f*j+Y*.053f,pendant+Z*.09f*j-Y*.11f,.01f,"665445");
        PlantLamp(y,P(-19.603f,2.79f,-2.697f),Z,1.151f,3.386f,"c8d7cc");
        y.Rod(P(-19.603f,3.377f,-1.91f),P(-19.603f,3.377f,-4.612f),.055f,"655f51",0);
        y.Wire(P(-19.603f,2.918f,-2.159f),P(-19.651f,3.398f,-1.93f),.108f,.023f,"393a33",6);
        // The original tank and down-pipe collision shapes are retained exactly.
        y.Interior(1,1);
        for(int i=0;i<3;i++)PressureTank(y,P(-21.95f,0,-6.62f+i*2.344f),i);
        y.Interior(1,0);
        Headers(y);
        y.Interior(1,2);
        StarterCabinet(y);
        y.Interior(1,0);
        Crate(y,P(-14.08f,0,3.91f),1.64f,.82f,1.37f);
        y.Interior(1,3);
        Washbench(y);
        y.Interior(1,0);
        PumpFloor(y);
    }
    static void PressureTank(Yard y,Vector3 p,int i){
        const string metal="676858",steel="86806a",oxide="8f5635",dull="464739",rust="784934";
        var color=i==2?"799081":i==1?"817d60":"708375";
        string pipe=i==0?"95522f":i==1?"775038":"835139";
        var dark=i==1?"574b3b":"3c4941";
        void StockCollision(Vector3 a,Vector3 b,float r){
            Vector3 axis=b-a;
            y.Barrier((a+b)*.5f,P(r*1.76f,r*1.76f,axis.magnitude),Quaternion.LookRotation(axis.normalized));
        }
        StockCollision(p+Y*.2f,p+Y*2.542f,.908f);
        StockCollision(p+X*1.903f,p+X*1.903f+Y*.84f,.119f);
        Vector3 A(float d,float h,float offset=0)=>p+X*d+Y*h+Z*offset;
        int edges=Quest2?18:24;
        Casting(y,p,Y,color,3,edges,
            .026f,.592f,.068f,.697f,.151f,.812f,.269f,.893f,.366f,.907f,1.235f,.917f,2.407f,.912f,
            2.529f,.889f,2.638f,.791f,2.783f,.499f,2.819f,.326f,2.842f,.164f,2.842f,.103f);
        y.Tube(p+Y*.009f,p+Y*.122f,.796f,.788f,dark,3,edges,false,.561f);
        y.Tube(p+Y*.097f,p+Y*.129f,.804f,.815f,oxide,0,edges,capped:false);
        // Welded bands, skirt, tie rod and a small brass drain on the side.
        for(int j=0;j<3;j++){
            float h=j==0?.351f:j==1?1.344f:2.452f;
            var start=p+Y*(h-.039f);
            y.Tube(start,start+Y*.079f,.931f,.934f,j==2?dark:metal,0,edges,false,.446f,capped:false);
            y.Tube(start+Y*.071f,start+Y*.089f,.938f,.927f,j==1?oxide:steel,-1,edges,false,.356f,capped:false);
        }
        for(int s=-1;s<2;s+=2){
            var seam=A(.734f,.321f,s*.534f);
            y.Tube(seam,seam+Y*2.167f,.019f,.021f,s>0?"6a6051":"756553",0,6);
            for(int k=0;k<3;k++){
                var at=seam+Y*k*1.055f;
                y.Box(at,P(.069f,.079f,.092f),dark,0);
                y.Tube(at+Y*.024f,at+Y*.071f,.031f,.031f,oxide,0,6);
            }
        }
        var glass=A(.878f,.623f,-.344f);
        y.Box(glass-X*.027f+Y*.741f-Z*.048f,P(.087f,1.508f,.167f),"625e4f",0,scale:.778f);
        y.Box(glass+X*.018f+Y*.735f-Z*.079f,P(.019f,1.313f,.061f),"46493b",0);
        y.Tube(glass,glass+Y*1.497f,.042f,.042f,"4d4d39",0,7);
        y.Tube(glass+X*.027f,glass+X*.027f+Y*1.453f,.028f,.028f,"a29574",-1,7,false,.197f);
        y.Tube(glass+X*.027f,glass+X*.027f+Y*(i==2?.163f:1.011f),.029f,.029f,"693f28",-1,7,false,.26f);
        for(int j=0;j<2;j++){
            var k=glass+Y*(j*1.48f);
            y.Tube(k-X*.126f,k+X*.055f,.077f,.062f,"8d7144",0,8);
            y.Tube(k-X*.014f,k+X*.072f,.052f,.051f,"634730",0,6);
        }
        for(int j=0;j<=12;j++)y.Plane(glass+X*.031f+Y*(.127f+.093f*j)-Z*.071f,
            Y*.006f,Z*(j%4==0?.058f:.031f),"9d9479");
        // A rolled label riveted to the barrel. The pointer reads residual
        // line pressure on the isolated tank instead of reading full scale.
        Vector3 label=A(.923f,1.718f);
        y.Box(label,P(.048f,.157f,.472f),dark,0);
        y.Stamp((Print)((int)Print.PumpOne+i),label+X*.026f,Z*.445f,Y*.139f,"ffebcc",.17f);
        Gauge(y,A(.904f,2.066f),Z,Y,.146f,i==0?.624f:i==1?.606f:.034f);
        var tags=A(.91f,1.515f);
        y.Box(tags,P(.046f,.071f,.216f),steel,0);
        for(int j=0;j<4;j++)y.Plane(tags+X*.025f+Y*(.023f-j*.012f),Y*.004f,Z*(j==3?.088f:.155f),dull);
        // The feed elbow turns into the existing low header with two couplings.
        y.Hose(new[]{A(0,2.787f),A(0,2.926f),A(.023f,3.023f),A(.08f,3.084f),A(.157f,3.123f),
            A(.315f,3.127f),A(2.649f,3.127f),A(4.671f,3.127f)},.118f,pipe,9,0,.55f);
        y.Tube(A(0,2.823f),A(0,2.895f),.235f,.231f,metal,0,12);
        for(int k=0;k<3;k++){
            var at=A(.467f+k*1.883f,3.128f);
            y.Tube(at-X*.042f,at+X*.058f,.146f,.151f,k==2?steel:metal,0,9);
        }
        // The discharge elbow sweeps down to a boot cast into the slab.
        y.Hose(new[]{A(.79f,.81f),A(1.234f,.81f),A(1.685f,.81f),A(1.788f,.791f),
            A(1.862f,.755f),A(1.894f,.694f),A(1.903f,.592f),A(1.903f,.006f)},.118f,pipe,10,0,.441f);
        var weir=A(1.903f,.006f);
        y.Tube(weir,weir+Y*.122f,.213f,.19f,dull,0,11);
        y.Tube(weir+Y*.11f,weir+Y*.18f,.155f,.15f,oxide,0,10);
        for(int j=0;j<2;j++){
            var flange=A(1.026f+j*.585f,.81f);
            y.Tube(flange-X*.031f,flange+X*.028f,.191f,.194f,dull,0,12);
            y.Tube(flange+X*.026f,flange+X*.064f,.188f,.18f,oxide,0,12);
            for(int k=0;k<6;k++){
                var bolt=flange+Quaternion.AngleAxis(31+60*k,X)*Y*.157f+X*.063f;
                y.Tube(bolt-X*.003f,bolt+X*.024f,.019f,.019f,steel,-1,5);
            }
        }
        var stem=A(1.389f,.81f);
        Casting(y,stem,Y,i==2?"654b37":"77603b",0,9,
            -.146f,.093f,-.071f,.183f,.097f,.179f,.144f,.141f,.173f,.092f,.255f,.088f,.259f,.036f);
        y.Tube(stem+Y*.269f,stem+Y*.392f,.035f,.033f,steel,0,8);
        y.Tube(stem+Y*.24f,stem+Y*.279f,.112f,.108f,rust,0,8);
        var ring=stem+Y*.395f;
        var wheel=i==2?"732e23":i==0?"933c27":"973d29";
        y.Hoop(ring,X*.216f,Z*.216f,.018f,wheel,Quest2?12:16,5,0);
        for(int k=0;k<4;k++){
            var dir=Quaternion.AngleAxis(90*k+23*i,Y)*Z;
            y.Rod(ring-Y*.014f,ring+dir*.212f,.023f,wheel,0,depth:.037f);
        }
        y.Tube(ring-Y*.043f,ring+Y*.027f,.064f,.061f,wheel,0,9);
        y.Tube(ring+Y*.023f,ring+Y*.044f,.032f,.032f,"74533d",-1,6);
        if(i==2){
            var pin=ring+X*.193f-Z*.068f;
            y.Hose(new[]{ring+X*.192f-Z*.104f,ring+X*.211f+Y*.023f-Z*.074f,
                pin+P(.013f,-.126f,.026f)},.004f,"c7ab6d",4);
            var rotation=Quaternion.AngleAxis(13,X)*Quaternion.AngleAxis(-12,Z);
            var c=pin+P(.031f,-.168f,.01f);
            y.BoxQ(c,P(.009f,.11f,.208f),rotation,"b68e60",3);
            y.Stamp(Print.Lockout,c+rotation*X*.007f,rotation*Z*.203f,rotation*Y*.096f,"e8d0a8",.151f);
            y.Brush(Leaf.Leak,weir+Y*.004f,X*1.663f,Z*1.369f,"785542",0,0,Y);
        }
        var stain=p+X*.919f+Y*.836f;
        if(i!=0)y.Brush(Leaf.Streak,stain+Z*(i==1?-.126f:.051f),Z*(i==1?-.414f:.648f),Y*(i==1?.615f:.953f),"aa8766",0,.001f,X);
    }
}
}
