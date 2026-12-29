using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void Hatchery(Yard y){
        y.Interior(2,1);
        Layers(y,0,P(15.85f,0,-6.35f),3,1);
        y.Interior(2,2);
        Layers(y,1,P(15.68f,0,2.39f),3,1);
        y.Interior(2,3);
        Layers(y,2,P(19.1f,0,2.39f),3,1);
        y.Interior(2,4);
        Layers(y,3,P(22.24f,0,-1.95f),10,-1);
        y.Interior(2,5);
        GradingTable(y);
        y.Interior(2);
        HatchServices(y);
        ClothAndFeed(y);
        Litter(y);
    }

    static void HatchServices(Yard y) {
        const string gray="73715c",silk="b2a088",iron="595746",rubber="35352b";
        // Two locations in the line were fitted for brooder bells. Only the
        // southern one is still connected. Its rusting guard surrounds the bulb.
        for(int j=0;j<2;j++){
            y.Interior(2,j==0?7:0);
            var shade=P(j==0?17.412f:17.764f,j==0?2.645f:2.525f,j==0?-6.43f:2.546f);
            Vector3 A(float d,float h,float z)=>shade+P(d,h,z);
            Casting(y,shade,Y,j==0?"846548":"626054",0,15,
                .024f,.324f,.074f,.312f,.147f,.247f,.205f,.157f,.228f,.091f);
            y.Hoop(shade+Y*.022f,X*.325f,Z*.325f,.018f,iron,15,5);
            y.Tube(A(0,.208f,0),A(0,.321f,0),.094f,.076f,rubber,0,10);
            y.Tube(A(0,.198f,0),A(0,.114f,0),.056f,.071f,silk,0,9);
            if(j==0){
                y.Tube(shade+Y*.016f,shade+Y*.096f,.281f,.198f,"f2a86a",-1,12,false,1.05f);
                y.Tube(shade-Y*.069f,shade+Y*.109f,.071f,.054f,"f4bb78",-1,9,false,1.1f);
                y.Halo(shade-Y*.07f,1.212f,"f3a56e",.48f);
            }
            for(int k=0;k<4;k++){
                var r=Quaternion.AngleAxis(45*k,Y)*X;
                y.Hose(new[]{shade-r*.306f+Y*.025f,shade-r*.213f-Y*.069f,shade-r*.119f-Y*.112f,
                    shade+r*.126f-Y*.112f,shade+r*.216f-Y*.069f,shade+r*.306f+Y*.024f},.0067f,iron,4);
            }
            var hanger=P(shade.x,3.376f,shade.z);
            y.Rod(shade+Y*.312f,hanger,.017f,gray);
            y.Wire(hanger+X*.477f,shade+Y*.28f,.073f,.021f,rubber,6);
            y.Rod(hanger-Z*1.021f,hanger+Z*1.311f,.044f,gray,0);
        }
        PlantLamp(y,P(19.3f,2.956f,2.63f),Z,1.622f,3.382f,"aac4ba");
        PlantLamp(y,P(20.528f,2.699f,-1.443f),Z,1.257f,3.372f,"d0d8b8",true);
        for(int k=0;k<3;k++){
            float x=k==0?15.706f:k==1?19.3f:22.224f;
            var run=P(x,3.143f,-8.867f);
            y.Tube(run,run+Z*13.947f,.064f,.064f,gray,0,8);
            y.Wire(run+X*.234f+Y*.113f,run+P(.338f,.08f,7.045f),.218f,.019f,rubber,9);
            y.Wire(run+P(.338f,.079f,7.045f),run+P(.282f,.108f,13.931f),.331f,.017f,rubber,9);
            for(int s=-2;s<=2;s++){
                var p=P(x,3.143f,-1.91f+s*2.718f);
                y.Tube(p-Z*.039f,p+Z*.033f,.093f,.09f,iron,0,8);
                y.Box(p+Y*.146f,P(.072f,.196f,.061f),silk,0);
            }
        }
        y.Rod(P(19.31f,3.372f,-1.438f),P(21.556f,3.372f,-1.438f),.052f,"817764",0);
        y.Rod(P(20.528f,3.377f,-2.196f),P(20.528f,3.377f,-.649f),.049f,iron,0);
        y.Rod(P(19.31f,3.372f,.815f),P(19.31f,3.372f,3.528f),.05f,"817764",0);
        y.Wire(P(19.629f,3.258f,-1.81f),P(20.083f,2.788f,-1.441f),.097f,.02f,rubber,7);
        // The blade, spindle and wire guard share the outside fan aperture.
        y.Interior(2,7);
        Exhaust(y,P(17.482f,2.241f,-8.635f),-X,Y,.818f,-131f);
        y.Interior(2);
        var rear=P(17.416f,2.416f,4.879f);
        y.Box(rear,P(1.711f,1.486f,.212f),"736e5d",0);
        y.Plane(rear-Z*.108f,-X*1.523f,Y*1.313f,"292b25");
        for(int k=0;k<9;k++){
            var a=rear+P(0,.566f-k*.142f,-.121f);
            y.BoxQ(a,P(1.509f,.029f,.183f),Quaternion.Euler(42+k%4,0,0),k==5?"80694f":"77745e",0,step:1.64f);
        }
        y.Box(rear-Z*.181f,P(.054f,1.433f,.129f),iron,0);
        y.Brush(Leaf.Streak,rear-Y*.991f+Z*.112f,X*1.089f,Y*.646f,"a07c54",0,0,-Z);
        var box=P(18.463f,1.141f,4.883f);
        y.Box(box,P(.328f,.456f,.174f),gray,3);
        y.Press(box-Z*.089f,X*.289f,Y*.415f,.009f,.014f,"737a61",iron,0);
        y.Box(box-Z*.104f+Y*.076f,P(.172f,.143f,.012f),iron,0);
        y.Rod(box-Z*.111f+Y*.069f,box-Z*.198f+Y*.024f,.051f,"754530",0);
        y.Hose(new[]{box+Y*.218f,box+Y*.31f,box+P(.079f,.403f,0),
            box+P(.192f,.434f,0),box+P(.391f,.441f,0),box+P(.573f,.534f,0),
            box+P(.613f,.668f,0),box+P(.613f,2.167f,0)},.03f,gray,6,0);
        y.Hose(new[]{box-Y*.224f,box-Y*.641f,box+P(-.034f,-.769f,0),
            box+P(-.179f,-.812f,0),box+P(-.769f,-.813f,0),
            box+P(-.836f,-.873f,0),box+P(-.839f,-1.148f,0)},.028f,rubber,6,0);
        // A pale, damaged wall plate marks the old rear wash bay.
        y.Box(P(17.163f,.369f,4.959f),P(1.711f,.696f,.062f),gray,1);
        y.Box(P(17.171f,.726f,4.918f),P(1.723f,.074f,.083f),iron,0);
        Drain(y,P(17.263f,.01f,4.528f),X,1.731f,.182f,24);
    }

    static void ClothAndFeed(Yard y){
        const string metal="7d715a",gray="858472",rust="87482e";
        // Repairs to the feed line span the row ends. The screw casing
        // reaches a tapered hopper and a small belt motor on the head.
        for(int k=0;k<3;k++){
            var c=P(k==0?15.71f:k==1?19.12f:22.253f,2.424f,k==0?-5.691f:k==1?1.28f:-6.143f);
            Vector3 A(float d,float h,float z)=>c+P(d,h,z);
            Casting(y,c,Y,k==0?"a68c62":"908665",0,10,
                -.031f,.111f,.076f,.132f,.271f,.328f,.461f,.328f,.481f,.358f,.504f,.351f,.502f,.279f);
            y.Tube(A(0,.077f,0),A(0,.114f,0),.141f,.156f,rust,0,10);
            y.Tube(A(0,.431f,0),A(0,.483f,0),.334f,.33f,metal,0,12);
            y.Tube(A(0,.49f,0),A(0,.687f,0),.124f,.119f,gray,0,9);
            y.Tube(A(0,.671f,0),A(0,.768f,0),.102f,.098f,metal,0,9);
            y.Box(A(0,.087f,-.247f),P(.367f,.212f,.202f),gray,3);
            y.Tube(A(.212f,.096f,-.255f),A(.457f,.096f,-.255f),.102f,.086f,"626a59",4,9);
            y.Box(A(.331f,.018f,-.257f),P(.22f,.072f,.22f),metal,0);
            y.Hose(new[]{A(.297f,.173f,-.263f),A(.424f,.34f,-.376f),
                A(.448f,.519f,-.449f),A(.371f,.762f,-.393f)},.012f,"40362a",4);
        }
        // A torn sheet still catches on a bent latch. Smooth folds keep it
        // visibly separate from the metal pan and leave one bay exposed.
        Vector3 Fabric(float u,float t){
            float wave=Mathf.Sin(u*19.32f+.601f*t);
            float tear=Mathf.Max(0,1-12*Mathf.Abs(u-.438f));
            float z=-2.546f+(u-.5f)*1.371f+.057f*Mathf.Sin(5*t);
            float length=.761f+.409f*u+.219f*Mathf.Sin(u*7.579f)-tear*.569f;
            if(t<.25f)return P(22.496f-t*3.654f,2.427f+.014f*wave,z);
            float drop=(t-.25f)/.75f;
            return P(21.581f-.131f*Mathf.Sin(drop*2.61f)-.056f*wave*drop,
                2.417f-length*drop,z+drop*.052f*wave);
        }
        y.Cloth(Fabric,"918972",16,8,1.3f,1.72f,1,true,true);
        var seam=new Vector3[17];
        for(int j=0;j<17;j++)seam[j]=Fabric(j/16f,.952f)-X*.004f;
        y.Hose(seam,.007f,"716347",4);
        for(int j=0;j<14;j++){
            var a=Fabric(.229f+j*.038f,1);
            var b=a-Y*(.041f+.118f*Mathf.Cos(1.604f*j)*Mathf.Cos(1.604f*j))-X*.024f;
            y.Blade(a,a+Z*.016f,b,"9b936d",true,-X);
        }
    }
    static void Litter(Yard y){
        // Empty house. A line of pale down and chaff leads out of the torn
        // trays, through the inspection lane, then stops at the clutch.
        var old=y.rng;y.rng=new System.Random(336752);
        for(int j=0;j<19;j++){
            float t=j/18f;
            var a=P(21.659f-4.857f*t,.012f+j*.0004f,-5.193f+Mathf.Sin(t*4.769f)*.658f+y.R(-.55f,.341f));
            var q=Quaternion.AngleAxis(y.R(-109f,144f),Y);
            y.Brush(j%4==1?Leaf.Chaff:Leaf.Feathers,a,q*X*y.R(.561f,1.161f),q*Z*y.R(.533f,.866f),
                j%4==1?"9a794c":j%3==0?"c6bd9a":"aaa287",0,0,Y);
            if(j%5==2)y.Brush(Leaf.Leak,a+Y*.003f,X*1.057f,Z*.736f,"997355",0,0,Y);
        }
        for(int j=0;j<17;j++){
            float z=y.R(-6.253f,4.614f),x=j%2==0?20.962f:j%3==1?14.847f:18.323f;
            if(j%2!=0)z=y.R(1.112f,3.993f);
            y.Brush(j%3==0?Leaf.Chaff:Leaf.Feathers,P(x+y.R(-.322f,.41f),.0131f+j*.00045f,z),X*1.022f,Z*1.166f,"b8a381",0,0,Y);
        }
        Drain(y,P(20.974f,.009f,-.718f),Z,3.646f,.182f,44);
        Drain(y,P(18.724f,.009f,-7.471f),X,2.718f,.179f,37);
        for(int p=0;p<4;p++){
            float x=14.057f+p*2.648f;
            y.Plane(P(x,.008f,-1.91f),X*.012f,-Z*13.689f,"655c4e",1,1,.55f,3.27f);
        }
        y.rng=old;
    }
}
}
