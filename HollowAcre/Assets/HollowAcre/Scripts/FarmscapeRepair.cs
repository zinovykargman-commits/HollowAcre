using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // The blacksmith had the broken drain grille in for repair. The bar still
    // in the jaws carries the same heat stain and outward bend as the outlet.
    static void InterruptedRepair(Yard y){
        y.Interior(6,1);
        var bench=P(-18.857f,1.146f,-14.48f);
        var vice=bench+P(-1.541f,.002f,-.271f);
        const string iron="5c594a",nickel="948d78",oxide="815037";
        Vector3 A(float a,float b,float c)=>vice+P(a,b,c);
        // Cast cheeks, anvil lip and the retaining bolts on a swivelling foot.
        for(int k=-1;k<=1;k+=2){
            var lug=A(k*.136f,.061f,.022f);
            y.Tube(lug,lug+Y*.022f,.023f,.021f,iron,0,6);
            y.Tube(lug+Y*.019f,lug+Y*.028f,.012f,.012f,nickel,0,6);
            var jaw=A(.004f,.285f,.035f*k);
            y.Box(jaw,P(.108f,.071f,.007f),"6b6354",0);
            for(int j=0;j<5;j++){
                var p=A(j*.04f-.079f,.326f,k*.058f);
                y.Rod(p-Z*.009f-X*.006f,p+Z*.009f+X*.006f,.003f,"544d40",0,depth:.002f);
            }
            var shoe=A(.081f*k,.239f,.096f);
            y.Tube(shoe-X*.01f*k,shoe+X*.023f*k,.029f,.023f,iron,0,7);
        }
        y.Box(A(.004f,.248f,.189f),P(.163f,.039f,.136f),"556054",0);
        y.Box(A(.003f,.269f,.188f),P(.156f,.009f,.131f),"8d8874",0,rough:.355f);
        y.Hoop(A(0,.078f,0),X*.133f,Z*.133f,.008f,"555348",12,4,0);
        // A cut square bar rather than a pristine bright tool. One leg has
        // been pulled forward and a section of old weld clings to its side.
        var post=A(.006f,.236f,0);
        y.Rod(post,post+Y*.214f,.054f,oxide,3,false,.052f);
        y.Rod(A(.006f,.391f,.002f),A(.019f,.462f,-.021f),.054f,"79472d",3);
        y.Rod(A(.016f,.452f,-.015f),A(.058f,.496f,-.046f),.053f,"7e5035",3);
        var bend=A(.054f,.491f,-.045f);
        var cut=A(.241f,.506f,-.062f);
        y.Rod(bend,cut,.05f,"795239",3);
        y.Rod(cut-X*.003f,cut+X*.004f,.048f,"978467",0);
        y.Rod(cut+P(.001f,.013f,0),cut+P(.026f,.026f,-.012f),.012f,"bb9774",0);
        y.Rod(A(.013f,.369f,.004f),A(-.117f,.369f,.011f),.031f,"855033",3);
        for(int j=0;j<6;j++){
            var p=A(-.029f+.0013f*Mathf.Cos(1.611f*j),.351f+j*.0063f,-.013f);
            y.BoxQ(p,P(.016f,.0083f,.014f),Quaternion.Euler(0,32,17),"67543f",0);
        }
        for(int j=0;j<16;j++){
            float u=j*2.985f;
            var chip=A(.182f+.141f*Mathf.Cos(u),.0013f,.061f+.119f*Mathf.Sin(u));
            if((chip-vice).sqrMagnitude<.035f)continue;
            y.Rod(chip,chip+P(.017f*Mathf.Sin(u*.9f),.001f,.019f*Mathf.Cos(u)),.003f,j%4==0?"987a5a":"5b4937",0,depth:.002f);
        }
        SawAtRest(y,bench+P(-.971f,.012f,.109f));
        SmithsMask(y,bench+P(1.181f,.004f,-.044f));
        Gauntlet(y,bench+P(1.626f,.001f,-.296f));
        // Short stroke marks end at the front of the work area. Broken
        // fibers and several polished points expose the wood below the oil.
        for(int k=0;k<19;k++){
            float x=-1.477f+.103f*k+.022f*Mathf.Cos(k*4.596f);
            var t=bench+P(x,-.011f-.022f*(k%3),-.5253f);
            var q=t+X*(.012f+.031f*Mathf.Cos(7.116f*k))+Y*.008f;
            y.Facet(t-Y*.002f,t+Y*.002f,q+Y*.0008f,q,"b39165",0,1,.611f,true,-Z);
        }
        y.Brush(Leaf.Leak,bench+P(1.194f,.0016f,-.056f),X*.624f,Z*.413f,"4d3c29",0,0,Y);
        y.Brush(Leaf.Leak,bench+P(1.611f,.0016f,-.171f),X*.329f,Z*.401f,"5d4028",0,0,Y);
        y.Interior(0);
    }
    static void SlipPliers(Yard y,Vector3 p){
        // Battered side-cutters hang over the peg by their jaws. The left
        // dipped grip has split far enough to show a short section of steel.
        var q=Quaternion.Euler(0,0,-4.2f);
        Vector3 A(float x,float down,float face=0)=>p+q*P(x,-down,-face);
        for(int k=-1;k<=1;k+=2){
            var nose=A(.014f*k,-.023f,k*.005f);
            var joint=A(0,.066f,k*.005f);
            y.Rod(nose,A(.022f*k,.029f,k*.005f),.017f,"6c6553",0,depth:.016f);
            y.Rod(A(.022f*k,.023f,k*.005f),joint,.022f,"736d5c",0,depth:.014f);
            y.Hose(new[]{joint,A(-.029f*k,.101f,k*.005f),A(-.035f*k,.137f),A(-.041f*k,.209f)},
                .0097f,"787362",6,0);
            y.Hose(new[]{A(-.032f*k,k>0?.113f:.129f),A(-.036f*k,.147f),A(-.041f*k,.207f),
                A(-.046f*k,.222f)},.013f,k>0?"783b27":"8f482a",6,7,.87f,.835f);
            y.Tube(A(-.043f*k,.215f),A(-.047f*k,.224f),.012f,.009f,"683827",7,5);
        }
        var centre=A(0,.064f);
        y.Tube(centre+Z*.011f,centre-Z*.014f,.021f,.019f,"635e4c",0,8);
        y.Tube(centre-Z*.014f,centre-Z*.017f,.008f,.008f,"918975",0,7);
    }
    static void Adjustable(Yard y,Vector3 p){
        var q=Quaternion.Euler(0,0,2.83f);
        Vector3 A(float x,float down,float face=0)=>p+q*P(x,-down,-face);
        y.Hoop(A(0,.005f),q*X*.021f,q*Y*.023f,.008f,"847966",9,4);
        y.Rod(A(0,.024f),A(0,.209f),.034f,"786a52",0,depth:.015f);
        y.Rod(A(0,.034f,.008f),A(0,.173f,.008f),.021f,"554e3d",3,depth:.0019f);
        y.Rod(A(-.016f,.184f),A(.031f,.236f),.049f,"786d57",0,depth:.022f);
        y.Rod(A(.029f,.229f),A(.013f,.284f),.029f,"816f53",0,depth:.023f);
        y.Rod(A(.014f,.216f),A(-.037f,.239f),.032f,"816a4b",0,depth:.021f);
        y.Rod(A(-.04f,.229f),A(-.033f,.267f),.023f,"82745e",0,depth:.018f);
        y.BoxQ(A(.004f,.212f,.012f),P(.049f,.023f,.003f),q,"3c3b2f",0);
        y.Tube(A(-.016f,.212f,.012f),A(.021f,.212f,.012f),.012f,.011f,"958666",0,6);
        for(int i=0;i<4;i++)y.Rod(A(-.011f+i*.008f,.204f,.022f),A(-.013f+i*.008f,.219f,.022f),.0028f,"504d40",0);
    }
    static void SawAtRest(Yard y,Vector3 p){
        var q=Quaternion.Euler(0,16,0);
        Vector3 A(float x,float z,float h=0)=>p+q*P(x,h,z);
        const string paint="735640",iron="77796a",wood="874728";
        // Cast grip sits slightly higher than the blade. A radius at the
        // back of the frame clears the fingers of the forward hand.
        var edge=A(-.186f,-.047f);var knob=A(.158f,-.047f);
        y.Rod(edge,knob,.018f,"89887b",0,depth:.0031f);
        y.Hose(new[]{edge,A(-.19f,.063f),A(-.184f,.081f),A(-.173f,.087f),
            A(.109f,.087f),A(.13f,.076f),A(.14f,.041f),knob},.0107f,paint,6,3,.572f);
        y.Rod(A(-.172f,.069f),A(.117f,.069f),.009f,iron,0,depth:.018f);
        y.Hose(new[]{A(.124f,.044f),A(.165f,.067f),A(.211f,.061f),A(.217f,.047f),
            A(.194f,-.054f),A(.178f,-.062f),A(.157f,-.048f)},.016f,wood,7,2);
        y.Tube(A(-.214f,-.049f),A(-.166f,-.049f),.0065f,.0065f,"857559",0,6);
        y.BoxQ(A(-.212f,-.048f),P(.009f,.009f,.039f),q,iron,0);
        y.Tube(A(.175f,.058f,.013f),A(.175f,.058f,.019f),.0062f,.0061f,"9c8a57",0,6);
        for(int i=0;i<8;i++){
            var at=A(-.161f+i*.017f,-.055f,.0002f);
            y.Facet(at,at+q*X*.011f,at+q*P(.008f,0,-.004f),at+q*P(.004f,0,-.005f),"686451",0,1,.697f,true,Y);
        }
    }
    static void SmithsMask(Yard y,Vector3 origin){
        var turn=Quaternion.Euler(0,-17,0);
        var right=turn*X;var back=turn*Z;
        Vector3 A(float x,float h,float z)=>origin+turn*P(x,h,z);
        Vector3 Shell(float u,float t){
            float a=(u-.5f)*4.663f;
            float width=.126f+.017f*Mathf.Sin(t*3.14f)-.023f*Mathf.Max(0,t-.772f)*4;
            float z=-.136f*Mathf.Cos(a)+.01f;
            float lip=Mathf.Max(.0f,1-4.43f*t);
            z+=.034f*lip+.052f*Mathf.Max(0,(t-.773f)*4.42f);
            // A flattened heel on either side carries the weight of the
            // visor together with the chin. All three points meet the bench.
            float s=Mathf.Sin(a);
            float heel=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.982f,2.03f,Mathf.Abs(a)));
            float h=.29f*t+(.038f-.021f*t)*s*s*(1-heel)+.015f*t*heel;
            return A(width*Mathf.Sin(a),h,z);
        }
        const string shell="494a3f",rim="6d6752",inner="302f26",brass="937655";
        int n=Quest2?12:16;
        y.Cloth(Shell,shell,n,6,.484f,.367f,3,true,true);
        Vector3[] Arc(float t){
            var a=new Vector3[n+1];for(int i=0;i<=n;i++)a[i]=Shell(i/(float)n,t);
            return a;
        }
        y.Hose(Arc(0),.0056f,rim,4,0);
        y.Hose(Arc(1),.0057f,"78745c",4,0);
        // Forehead strap and screw hinges are visible from above the mask.
        y.Hoop(A(0,.235f,.014f),right*.115f,back*.124f,.011f,inner,13,4,7,-33,247);
        y.Hose(new[]{A(0,.23f,-.098f),A(0,.287f,-.071f),A(0,.303f,-.026f),
            A(0,.311f,.047f),A(0,.283f,.104f),A(0,.236f,.136f)},.0092f,rim,4,7);
        for(int s=-1;s<=1;s+=2){
            var pin=A(.13f*s,.19f,.028f);
            y.Tube(pin-right*(.031f*s),pin+right*(.022f*s),.027f,.024f,"535141",0,9);
            y.Tube(pin+right*(.018f*s),pin+right*(.031f*s),.014f,.012f,brass,0,7);
            y.Rod(A(.138f*s,.128f,.019f),A(.134f*s,.204f,.022f),.018f,rim,0);
        }
        // Stepped metal return, raised glass retainer and one fractured lens.
        var f=A(0,.174f,-.125f);
        y.BoxQ(f+back*.024f,P(.174f,.102f,.059f),turn,inner,0);
        y.Press(f-back*.006f,right*.188f,Y*.124f,.009f,.012f,shell,rim,0);
        y.Press(f-back*.019f,right*.161f,Y*.084f,.006f,.008f,inner,"827761",0);
        y.Press(f-back*.028f,right*.141f,Y*.063f,.004f,.004f,"273733","68654f",-1,1,.122f);
        for(int s=-1;s<=1;s+=2){
            var b=f+right*(.078f*s)-back*.029f;
            y.Tube(b,b-back*.006f,.0061f,.0059f,brass,0,6);
        }
        var star=f-right*.014f-back*.0334f;
        for(int i=0;i<5;i++){
            var d=right*Mathf.Cos(i*1.31f)+Y*Mathf.Sin(i*1.31f);
            var w=Vector3.Cross(back,d)*.00069f;
            var bend=star+d*.012f+right*.003f;
            y.Facet(star-w,star+w,bend+w*.51f,bend-w*.51f,"a6ae90",-1,1,.28f,true,-back);
            y.Facet(bend-w*.51f,bend+w*.51f,star+d*.027f+Y*.0032f,star+d*.026f+Y*.0032f,"7a8b73",-1,1,.307f,true,-back);
        }
        for(int j=0;j<5;j++){
            float u=.401f+.032f*Mathf.Sin(5.621f*j);
            float t=.087f+j*.023f;
            var a=Shell(u,t)-back*.003f;
            var b=Shell(u+.026f+.018f*Mathf.Sin(j*1.693f),t+.024f)-back*.003f;
            y.Facet(a-Y*.0013f,a+Y*.0013f,b+Y*.0004f,b-Y*.0004f,j%2==0?"846747":"7a4d3a",3,1,.763f,true,-back);
        }
    }
    // An empty work glove with a broad, torn cuff. Finger lengths, angular
    // spread and rolled tips follow the way leather lies over the planks.
    static void Gauntlet(Yard y,Vector3 p){
        var q=Quaternion.Euler(0,13,0);
        Vector3 A(float x,float h,float z)=>p+q*P(x,h,z);
        string back="816043",suede="a98459",dark="634a34";
        Quaternion flat=q*Quaternion.Euler(-90,0,0);
        y.Loft(p,flat,new[]{
            new Vector4(-.177f,.096f,.031f,.036f),new Vector4(-.158f,.093f,.032f,.035f),
            new Vector4(-.079f,.065f,.022f,.023f),new Vector4(-.055f,.059f,.019f,.021f),
            new Vector4(.004f,.071f,.022f,.024f),new Vector4(.059f,.064f,.021f,.023f),
            new Vector4(.086f,.052f,.014f,.021f)},back,7,9,.72f,.0013f,.91f);
        y.Hoop(A(0,.035f,.171f),q*X*.096f,Y*.032f,.0051f,suede,11,4,7);
        y.Hoop(A(0,.024f,.062f),q*X*.066f,Y*.02f,.0039f,dark,10,4,7);
        // The lining closes the dark inside of the opening several cm back.
        y.Loft(A(0,.001f,0),flat,new[]{new Vector4(-.171f,.089f,.028f,.035f),
            new Vector4(-.132f,.071f,.021f,.031f),new Vector4(-.109f,.046f,.014f,.025f),
            new Vector4(-.097f,.001f,.001f,.024f)},"463729",7,8,.8f,.0007f,.949f);
        for(int i=0;i<4;i++){
            float x=i*.0295f-.044f;
            float length=i==0?.078f:i==1?.099f:i==2?.091f:.066f;
            var tip=A(x*1.318f,.016f,-.076f-length);
            var cast=A(x,.025f,-.051f);
            y.Hose(new[]{cast,A(x*1.072f,.022f,-.081f),A(x*1.182f,.025f,-.083f-.52f*length),
                tip+q*Z*.009f,tip},.0169f,i%2==0?"916c47":"876442",6,7,.87f,.419f);
            var side=q*X*.013f;
            y.Hose(new[]{cast+side+Y*.01f,A(x*1.136f,.034f,-.083f)+side*.787f,
                tip+side*.55f+Y*.008f+q*Z*.009f},.0017f,suede,3,7);
            y.Tube(tip+q*Z*.007f,tip,.011f,.009f,suede,7,5);
        }
        y.Hose(new[]{A(.051f,.021f,.013f),A(.082f,.024f,-.028f),A(.103f,.023f,-.069f),
            A(.105f,.018f,-.093f)},.0211f,suede,6,7,.841f,.624f);
        y.BoxQ(A(.024f,.059f,.119f),P(.057f,.005f,.038f),q,"bcaa75",1);
        y.BoxQ(A(.024f,.062f,.118f),P(.047f,.003f,.009f),q,"6d4631",0);
        y.Hose(new[]{A(-.077f,.049f,.14f),A(-.055f,.049f,.072f),A(-.018f,.049f,.026f),
            A(.048f,.049f,-.022f)},.0024f,"c39153",4,7);
    }
}
}
