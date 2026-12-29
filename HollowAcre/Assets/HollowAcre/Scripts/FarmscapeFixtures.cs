using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void FieldCases(Yard y,Vector3 ground,int index){
        // Collision, supply coordinates and cover height match the old boxes.
        var top=ground+Y*.618f;
        y.Barrier(ground+Y*.305f,P(1.17f,.61f*.896f,.78f));
        y.Barrier(top+Y*.164f,P(.911f,.328f*.896f,.614f));
        float angle=ground.x<0?-90:90;
        var q=Quaternion.AngleAxis(angle,Y);
        var u=q*X;var f=-(q*Z);
        HardCase(y,ground,q,P(.78f,.61f,1.17f),index==3?"63664f":"5b6551",Print.Medic,false);
        HardCase(y,top,q,P(.614f,.328f,.911f),index==1?"867450":"858465",Print.Cartridges,false);
        var plate=ground+Y*1.046f-f*.209f;
        EnamelNotice(y,Print.Resupply,plate,angle,.71f,.174f,"3e4941",0,.372f);
        for(int s=-1;s<=1;s+=2){
            var leg=plate+u*s*.239f;
            y.Rod(leg-Y*.079f-f*.051f,leg-Y*.012f-f*.051f,.019f,"484b3f");
            y.Rod(leg-Y*.011f-f*.056f,leg-Y*.088f-f*.155f,.021f,"686653");
            y.BoxQ(leg-Y*.094f-f*.047f,P(.07f,.034f,.086f),q,"5c5e53",0);
        }
        y.BoxQ(ground+Y*.966f+f*.147f,P(.249f,.04f,.091f),q,"464b3f",0);
        y.BoxQ(ground+Y*.984f+f*.147f,P(.181f,.027f,.052f),q,"caccab",rough:1.1f);
        y.ShadePatch(ground,.856f,.607f,.859f);
    }

    static void GateHardware(Yard y,Vector3 console,Vector3 c){
        const string dark="373c33",brown="847051",iron="64675b",light="828370";
        Vector3 G(float x,float h,float z)=>c+P(x,h,z);
        // Enclosed shutter drive and opposed roller guides. The moving bars
        // share this centreline. Fasteners and braces remain outside their path.
        var beam=G(0,3.639f,-3.805f);
        y.Box(beam,P(7.658f,.523f,.636f),"5a665d",4,scale:.763f,step:2.5f);
        y.Box(beam+P(0,.282f,-.036f),P(7.782f,.079f,.674f),iron,0,step:2.5f);
        y.Box(beam+P(0,-.246f,-.051f),P(7.615f,.063f,.602f),dark,0,step:2.5f);
        for(int i=0;i<10;i++){
            float x=i*.812f-3.654f;
            var p=G(x,3.638f,-4.135f);
            y.Box(p,P(.062f,.536f,.046f),i%3==0?brown:dark,3);
            for(int j=-1;j<=1;j+=2)
                y.Tube(p+Y*j*.178f-Z*.023f,p+Y*j*.178f-Z*.046f,.019f,.019f,light,-1,6);
        }
        for(int s=-1;s<=1;s+=2){
            var front=G(3.54f*s,0,-3.802f);
            y.Box(front+P(0,.138f,0),P(.474f,.325f,.482f),iron,3);
            y.Box(front+Y*.031f,P(.622f,.061f,.527f),dark,0);
            y.ShadePatch(front,.521f,.672f,.692f);
            var basePoint=front+P(0,.311f,-.232f);
            for(int i=0;i<5;i++){
                var a=basePoint+Y*(i*.272f);
                y.Facet(a-X*.091f,a+Y*.119f-X*.091f,a+Y*.209f+X*.091f,a+X*.091f+Y*.09f,dark,3,1.4f,.776f,true,-Z);
            }
            for(int j=-1;j<=1;j+=2){
                y.Box(front+P(.139f*j,1.887f,-.193f),P(.037f,3.106f,.066f),iron,0);
                var top=front+P(.197f*j,3.231f,-.139f);
                y.Box(top,P(.118f,.441f,.115f),brown,3);
            }
            // Tapered steel knee, diagonal bar, and the lower kick plates.
            y.Rod(front+Y*2.516f,front+P(0,3.363f,.811f),.087f,iron,0);
            y.Rod(front+P(.082f*s,.361f,.091f),front+P(.081f*s,2.743f,1.812f),.073f,iron,3);
            for(int k=0;k<4;k++){
                var panel=front+P(.057f*s,.269f,.956f+1.901f*k);
                y.Box(panel,P(.06f,.372f,1.831f),k==1?"5a5d52":"4b5149",3);
                for(int j=0;j<2;j++)y.Box(panel+P(.041f*s,0,j==0?-.734f:.732f),P(.039f,.373f,.052f),brown,3);
            }
            var drive=front+P(.262f*s,3.61f,0);
            y.Tube(drive-X*s*.086f,drive+X*s*.206f,.26f,.242f,"737764",0,12);
            y.Tube(drive+X*s*.194f,drive+X*s*.321f,.217f,.183f,dark,0,10);
            var b=G(s*.62f,2.31f,3.569f);
            for(int k=0;k<2;k++)y.Rod(b+Y*(k==0?.129f:-.127f),b+Z*.281f,.056f,light,0);
            y.Tube(b-Z*.352f,b-Z*.369f,.251f,.246f,dark,0,14);
            y.Tube(b-Z*.367f,b-Z*.392f,.188f,.173f,"1e231e",3,11);
            y.Tube(b-Z*.391f,b-Z*.415f,.046f,.045f,"665a46",0,8);
        }
        // Sealed motor controller and cable gland feed the existing pedestal.
        var motor=G(3.187f,3.602f,-4.155f);
        y.Box(motor,P(.608f,.478f,.167f),dark,3);
        y.Press(motor-Z*.091f,X*.537f,Y*.376f,.031f,.024f,brown,iron,0);
        for(int j=0;j<4;j++)y.Box(motor+P(-.014f,.113f-.066f*j,-.124f),P(.401f,.024f,.039f),dark,3);
        var start=G(3.575f,3.381f,-3.943f);
        y.Hose(new[]{start,start+P(.227f,-.026f,-.012f),start+P(.289f,-.162f,-.028f),
            console+P(-.251f,1.842f,.301f),console+P(-.123f,1.576f,.4f),console+P(.093f,1.498f,.399f),
            console+P(.184f,1.351f,.363f),console+P(.182f,1.154f,.259f)},.028f,dark,6);
        // Keep the X or fingertip face clear. Access door and vents sit below.
        y.Box(console+Y*.077f,P(.844f,.168f,.621f),"4e5145",0);
        y.Box(console+Y*.173f,P(.781f,.041f,.575f),iron,3);
        y.Press(console+P(0,.481f,-.278f),X*.626f,Y*.519f,.034f,.029f,"5e6151","8a826b",3);
        y.Box(console+P(.227f,.564f,-.339f),P(.067f,.152f,.061f),dark,0);
        for(int j=0;j<5;j++)y.Plane(console+P(-.08f,.347f+.041f*j,-.311f),-X*.338f,Y*.018f,dark);
        for(int j=0;j<4;j++)y.Box(console+P((j%2==0?-.274f:.274f),j>=2?.717f:.274f,-.311f),P(.026f,.026f,.021f),light,0);
        y.Box(console+P(.383f,.838f,.011f),P(.034f,.547f,.458f),"68624d",0);
        y.Stamp(Print.Live,console+P(.404f,.924f,.017f),Z*.38f,Y*.164f,"d3bc92",.179f);
        y.ShadePatch(console,.692f,.514f,.721f);
    }

    static void FencePanel(Yard y,Vector3 a,Vector3 b,int side,int j){
        int id=side*19+j;
        float lean=y.R(-7,7);
        bool entry=side==0&&j>=9&&j<=10;
        if(!(entry&&j==10)){
            y.BoxQ(a+Y*.885f,P(.162f,1.902f,.165f),Quaternion.Euler(Mathf.Sin(id*2.18f)*2.4f,lean,lean*.45f),Creosote,13,scale:.691f);
        }
        if(entry){
            // A chained two-leaf gate is set into the old truck route. Its line
            // of collision is the existing, uninterrupted farm boundary.
            var middle=(a+b)*.5f+Z*.061f;
            var n=(b-a).normalized;
            float width=(b-a).magnitude-.094f;
            for(int k=0;k<5;k++)y.Rod(middle+Y*(.29f+.332f*k)-n*(width*.5f),
                    middle+Y*(.29f+.332f*k)+n*(width*.5f),.079f,"68675c",0);
            for(int k=-1;k<=1;k+=2){
                var foot=middle+n*k*width*.49f;
                y.Rod(foot+Y*.218f,foot+Y*1.651f,.086f,"66543d",0);
            }
            float s=j==9?1:-1;
            y.Rod(middle-n*s*width*.456f+Y*.347f,middle+n*s*width*.436f+Y*1.562f,.065f,"605747",0);
            if(j==9){
                EnamelNotice(y,Print.NoEntry,middle+P(-.113f,1.373f,.106f),180,1.109f,.274f,"5e4737",1.817f,.227f);
                var c=b+Y*1.156f+Z*.064f;
                y.Hoop(c,X*.199f,Z*.124f,.018f,"645331",12,5);
                y.Hoop(c-Y*.057f,X*.181f,Z*.139f,.019f,"4c463b",12,5);
                y.Box(c+P(.067f,-.127f,.117f),P(.091f,.126f,.062f),"826744",0);
            }
            return;
        }
        float wave=Mathf.Sin(id*1.418f)*.053f;
        for(int k=0;k<3;k++){
            float h=.32f+.565f*k;
            var p=a+Y*(h+wave);var q=b+Y*(h+.051f*Mathf.Sin(1.418f*(id+1)));
            if((id+7*k)%29==3){
                var joint=Vector3.Lerp(p,q,.623f)-Y*.27f;
                y.Rod(p,joint,.088f,"856950",2,depth:.146f);
                y.Rod(q,Vector3.Lerp(p,q,.66f)-Y*.326f,.082f,"897251",2,depth:.139f);
            }else y.Rod(p,q,.081f,k==0?"938165":Wood,2,depth:.154f);
        }
        if(j%4==0)y.Rod(a+Y*.389f,b+Y*1.409f,.059f,Wood,2,depth:.129f);
        y.Wire(a+Y*1.781f,b+Y*1.781f,id%9==1?.226f:.063f,.018f,"605c4e",3);
        if(id%5==1){
            var from=Vector3.Lerp(a,b,.42f);
            var sideward=(b-a).normalized;
            y.Brush(Leaf.Vine,from+Y*1.056f,sideward*1.946f,Y*.981f,"a59466",.094f,.189f,Y,.643f);
        }
    }
}
}
