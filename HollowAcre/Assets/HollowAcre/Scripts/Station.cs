using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public static partial class Site {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
    const string Steel="576566",Black="202927",Dry="c4a875",Painted="8b9380",Acid="e5aa47",Rim="b8c2ad";
    public static Yard Station(){
        var y=new Yard("01 / Forward station");
        Transform r=y.root;
        for(int i=-1;i<=1;i++){
            float z=-78+i*3.68f;
            y.Light(P(0,3.05f,z),i==1?"ffd699":"dfefe5",4.6f,6.1f);
            y.Light(P(-4.3f,2.75f,z),"89d8ec",3,4.65f);
            y.Light(P(4.3f,2.75f,z),i==1?"ff773b":"a4e1db",3,4.65f);
        }
        y.Light(P(0,1.6f,-77.8f),"e2edcf",1.5f,3.8f);
        y.Light(P(4.0f,1.3f,-75),"fbae5e",1.35f,3.4f);
        y.Light(P(-3.4f,1.3f,-75),"50c4d5",1.85f,3.4f);
        y.Box(P(0,-.155f,-78),P(12.6f,.3f,12.7f),"e0dfd4",1,true,.29f,.52f,step:.8f);
        y.Box(P(0,3.86f,-78),P(12.5f,.22f,12.65f),"77807c",4,false,.43f);
        for(int i=0;i<4;i++){
            Quaternion q=Quaternion.Euler(0,i*90,0);
            Vector3 mid=P(0,0,-78)+q*P(0,0,6.08f);
            y.BoxQ(mid+Y*1.9f,P(12.3f,3.8f,.24f),q,"e5e0cf",0,true,.38f);
            y.BoxQ(mid+Y*.59f-q*Z*.145f,P(12,1.18f,.055f),q,"567674",0);
            y.BoxQ(mid+Y*1.2f-q*Z*.16f,P(12,.042f,.035f),q,Acid);
            y.BoxQ(mid+Y*.096f-q*Z*.175f,P(12,.18f,.065f),q,Black);
            for(int j=-2;j<3;j++) {
                Vector3 col=mid+q*(X*(2.6f*j)-Z*.22f);
                y.BoxQ(col+Y*1.87f,P(.18f,3.74f,.18f),q,Steel,10);
                y.BoxQ(col+Y*.42f-q*Z*.06f,P(.23f,.84f,.14f),q,"936d36",10);
                y.BoxQ(col+Y*2.95f-q*Z*.037f,P(.28f,.13f,.20f),q,Rim);
            }
        }
        for(int i=-1;i<=1;i++){
            float z=-78+i*3.68f;
            y.Box(P(0,3.57f,z+.88f),P(11.95f,.33f,.12f),Steel,10);
            for(int s=-1;s<=1;s+=2){
                y.Rod(P(s*4.93f,3.41f,z+.88f),P(s*5.85f,2.48f,z+.88f),.157f,Steel,10);
                Fixture(y,P(s*4.1f,3.05f,z),1.42f,"bcd9d2");
            }
            Fixture(y,P(0,3.305f,z),2.44f,i==1?"ffdc9d":"d5f1ec");
        }
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<4;i++){
                Vector3 a=P(s*(2.93f+.215f*i),3.35f,-83.94f);
                y.Tube(a,a+Z*11.94f,.078f,.078f,i==0?"915136":Steel,10);
                for(int u=0;u<6;u++)y.Tube(a+Z*(.53f+u*2.12f),a+Z*(.615f+u*2.12f),.096f,.096f,Rim);
            }
            y.Box(P(s*1.78f,-.001f,-80f),P(.062f,.006f,7.75f),Acid);
            for(int j=0;j<14;j++)y.Box(P(s*1.93f,0,-83.5f+j*.51f),P(.145f,.007f,.05f),Acid,yaw:s*32);
            y.Box(P(s*2.6f,.001f,-78),P(.25f,.01f,11.9f),"888a83",11,false,1.2f);
            for(int j=0;j<10;j++){
                float z=-83.32f+j*.901f;
                if(s<0&&j>3&&j<8)continue;
                float x=s*5.45f;
                y.Box(P(x,1.181f,z),P(.75f,2.36f,.88f),"707d71",10,true);
                y.Box(P(x-s*.39f,1.21f,z),P(.046f,2.16f,.795f),"81948b",10);
                y.Box(P(x-s*.422f,1.14f,z-.297f),P(.035f,.23f,.04f),Rim);
                for(int l=0;l<5;l++)y.Box(P(x-s*.415f,1.86f+l*.05f,z),P(.02f,.018f,.494f),Black);
                y.Box(P(x-s*.421f,1.56f,z),P(.018f,.176f,.32f),"232f30");
                Label(r,(s==1?"B":"A")+(j+1).ToString("00"),P(x-s*.435f,1.568f,z),.082f,Grey,true,yaw:s*90);
                if(j%3==0)Crate(y,P(x,2.36f,z),.84f,.43f,.63f,"8f8463");
            }
        }
        // Reinforced operations window and a recessed map of the farm
        y.Box(P(0,1.96f,-72.38f),P(6.8f,3.6f,.36f),Black,10,true);
        y.Box(P(0,2.12f,-72.605f),P(6.51f,2.85f,.195f),"0d2126",rough:1.1f);
        y.Box(P(0,3.32f,-72.716f),P(5.9f,.015f,.015f),Grey,rough:1.1f);
        Label(r,"FIELD OPERATIONS     /     UNIT 09",P(-2.91f,3.16f,-72.75f),.073f,Mint,false,TextAnchor.MiddleLeft);
        Label(r,"HOLLOW ACRE",P(-2.93f,2.67f,-72.75f),.485f,White,true,TextAnchor.MiddleLeft);
        Label(r,"SCP-3199     /     HUMANS, REFUTED",P(-2.87f,2.14f,-72.76f),.122f,Amber,false,TextAnchor.MiddleLeft);
        Label(r,"KETER     +     NIGHT DEPLOYMENT",P(-2.87f,1.68f,-72.76f),.1f,Grey,false,TextAnchor.MiddleLeft);
        Map(y,P(1.91f,2.18f,-72.75f));
        for(int j=0;j<5;j++)y.Box(P(2.49f+.1f*j,.98f,-72.73f),P(.048f,.1f,.008f),j==4?Amber:Mint,rough:1.1f);
        // Physical issue bench
        var b=P(0,0,-76.55f);
        y.Box(b+Y*.455f,P(4.82f,.88f,1.13f),"66726a",10,true);
        y.Box(b+Y*.878f,P(4.95f,.128f,1.22f),"9c916e",13,true);
        y.Box(b+Y*.943f,P(4.7f,.022f,1.099f),"313938",12,false,1.65f);
        for(int s=-1;s<=1;s+=2){
            Vector3 pos=b+X*(s*1.21f);
            y.Box(pos+Y*.45f-Z*.583f,P(2.245f,.63f,.04f),"263034",11);
            for(int i=0;i<3;i++)y.Box(pos+Y*(.27f+.177f*i)-Z*.615f,P(1.983f,.135f,.038f),"45534f",10);
            y.Box(pos+Y*.892f-Z*.63f,P(2.24f,.054f,.03f),Acid);
            Sign(r,pos+Y*.712f-Z*.648f,0,1.63f,.25f,s<0?"01   /   SERVICE PISTOL":"02   /   PATROL CARBINE",s<0?Mint:Amber);
        }
        y.Box(b+Y*.032f-Z*.576f,P(4.74f,.057f,.12f),Black);
        y.Box(b+Y*.12f-Z*.61f,P(4.56f,.018f,.042f),Mint,rough:1.1f);
        y.Wire(P(-5.86f,2.66f,-74),P(-2,3.64f,-73.75f),.57f,.026f,Black);

        // Exit blast door
        Vector3 d=P(4.08f,0,-73.52f);
        y.Box(d+Y*1.59f,P(2.53f,3.18f,.31f),Steel,10,true);
        y.Box(d+Y*1.48f-Z*.164f,P(2.07f,2.91f,.076f),"252d2a",11);
        for(int s=-1;s<=1;s+=2){
            y.Box(d+Y*1.455f+X*s*.502f-Z*.214f,P(.961f,2.86f,.066f),"626d61",10);
            y.Box(d+Y*1.455f+X*s*.107f-Z*.247f,P(.057f,2.86f,.028f),Acid);
        }
        y.Box(d+Y*2.97f-Z*.24f,P(1.21f,.072f,.085f),Amber,rough:1.1f);
        y.Halo(d+Y*2.97f-Z*.324f,1.012f,"ff8e3d",.5f);
        Sign(r,d+Y*2.36f-Z*.295f,0,1.81f,.34f,"FIELD   /   09",Amber);
        // Quarters
        Crate(y,P(-4.89f,0,-74.3f),1.42f,.97f,1.09f);
        Crate(y,P(-4.74f,.97f,-74.37f),1.1f,.57f,.89f);
        Crate(y,P(-3.97f,0,-75.4f),1.24f,.71f,.96f,"807662");
        Crate(y,P(4.43f,0,-82.24f),1.03f,.63f,1.55f);
        y.Box(P(-5.69f,1.8f,-78.34f),P(.32f,2.99f,3.96f),"152529",10,true);
        Sign(r,P(-5.47f,2.635f,-78.34f),-90,3.47f,.31f,"FIELD MANUAL    /    TOUCH",Mint);
        Label(r,"LEFT STICK     Move  /  Click to run\nRIGHT STICK    Snap turn\nRIGHT GRIP     Take weapon from rack\nRIGHT TRIGGER  Fire  /  Select on panel\nA              Release magazine\nLEFT GRIP      Pull a mag from your vest\n               Seat it, then rack the action\nX              Use  /  Hold for cryo or aid\nB              Headlamp\nY              Mission panel  /  Return",
            P(-5.5f,1.611f,-78.33f),.09f,White,false,TextAnchor.MiddleCenter,-90);
        Range.Backstop(y);
        y.Dump();return y;
    }
    static void Map(Yard y,Vector3 o) {
        for(int i=-5;i<=5;i++){
            y.Box(o+X*i*.189f,P(.0038f,1.91f,.004f),"255055",rough:1.1f);
            y.Box(o+Y*i*.189f,P(1.91f,.0038f,.004f),"255055",rough:1.1f);
        }
        for(int s=-1;s<2;s+=2)y.Box(o+X*s*.941f,P(.016f,1.92f,.014f),Mint,rough:1.1f);
        float a=.034f;
        for(int i=0;i<3;i++){
            var mid=o+(i==2?Y*.674f:X*(i==1?.615f:-.615f)-Y*.07f)-Z*.023f;
            y.Box(mid,P(i==2?.57f:.36f,i==2?.39f:.51f,.012f),"456465",rough:1.1f);
            Label(y.root,"0"+(i+1),mid-Z*.021f,.135f,White,true);
        }
        y.Box(o+Y*.185f-Z*.02f,P(.247f,.28f,.01f),"945d2b",rough:1.1f);
        Label(y.root,"PEN",o+Y*.184f-Z*.043f,.073f,Amber,true);
        Label(y.root,"ENTRY",o-Y*.78f-Z*.021f,.077f,Mint,true);
        for(int i=0;i<6;i++)y.Box(o+Y*(-.618f+i*.098f)-Z*.024f,P(.014f,a*1.92f,.01f),Mint,rough:1.1f);
    }
    static void Fixture(Yard y,Vector3 p,float w,string color){
        y.Box(p+Y*.074f,P(w+.16f,.102f,.412f),Steel,10);
        for(int i=-1;i<=1;i+=2){
            y.Box(p+Z*i*.085f,P(w,.051f,.094f),color,rough:1.1f);
            y.Rod(p+X*i*w*.37f+Y*.13f,p+X*i*w*.37f+Y*.7f,.023f,Black);
        }
        y.Halo(p-Y*.054f,w*.68f,color,.195f);
    }
    public static void Crate(Yard y,Vector3 ground,float w,float h,float l,string ink="616b4c",bool coll=true) {
        var m=ground+Y*h*.5f;
        y.Box(m,P(w,h*.896f,l),ink,10,coll,.71f);
        y.Box(ground+Y*h*.922f,P(w+.038f,h*.105f,l+.036f),ink,10);
        y.Box(ground+Y*h*.869f,P(w+.022f,.02f,l+.02f),Black);
        for(int s=-1;s<2;s+=2){
            y.Box(m+X*(s*w*.36f),P(.052f,h,l+.06f),Black);
            y.Box(m+Z*(s*l*.51f)+Y*.045f,P(w*.32f,h*.162f,.023f),Black);
            y.Box(m+Z*(s*l*.526f)+Y*.045f,P(w*.22f,h*.052f,.028f),Rim);
        }
    }
}
}

