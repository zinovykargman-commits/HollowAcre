using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public static partial class Site {
    const string Wood="b6a183",Iron="847e73",Creosote="8b735e",Tin="989d94",Roof="596967";
    public static Yard Farm() {
        var y=new Yard("02 / Hollow Acre");
        y.Light(P(-.4f,4.1f,13.19f),"f4c587",11.7f,12);
        y.Light(P(-2.771f,1.26f,-19.18f),"d63826",2.3f,4.12f);
        y.Light(P(-1.673f,2.736f,-20.4f),"d7d5c5",3.13f,6.7f);
        y.Light(P(-3.767f,2.459f,-20.42f),"e1c29b",3.086f,3.668f);
        y.Light(P(4.18f,1.92f,2.4f),"ff7437",3,4.35f);
        y.Light(P(-11.94f,3,-2.41f),"e4c085",9.15f,8.5f);
        y.Light(P(12,3,-2.11f),"d2d6be",4.84f,7.5f);
        y.Light(P(-17.9f,2.966f,2),"c0cbbd",6.18f,6.7f);
        y.Light(P(-20.427f,2.708f,-6.354f),"dfa36b",5.85f,6.617f);
        y.Light(P(-19.603f,2.648f,-2.697f),"bcc8bd",4.71f,5.91f);
        y.Light(P(-21.856f,1.422f,4.331f),"dbb985",1.831f,3.063f);
        y.Light(P(17.412f,2.559f,-6.43f),"efad71",5.49f,6.77f);
        y.Light(P(19.3f,2.86f,2.63f),"a4c8b9",4.35f,6.19f);
        y.Light(P(20.528f,2.58f,-1.443f),"b7c3ad",3.96f,4.95f);
        y.Light(P(19.614f,1.544f,-8.163f),"e8bc86",2.461f,2.898f);
        y.Light(P(-3.8f,4.077f,20.41f),"eec595",7.29f,9.04f);
        y.Light(P(-8.043f,2.784f,18.571f),"96acc3",5.45f,6.348f);
        y.Light(P(4.857f,2.529f,22.832f),"da9f65",4.39f,5.16f);
        y.Light(P(-4.057f,1.981f,25.438f),"d69052",2.19f,3.34f);
        y.Light(P(4.539f,4.981f,17.828f),"8a9699",1.63f,4.41f);
        y.Light(P(-7.6f,5.4f,-12.4f),"f3ce96",13.42f,10.2f);
        y.Light(P(10.3f,5.42f,7.9f),"c3cdca",5.1f,9.25f);
        for(int i=0;i<3;i++)y.Light(Plan.Stations[i]+Y*.37f,"ff7241",2.36f,3.85f);
        for(int i=0;i<4;i++)y.Light(Plan.Ammo[i]+Y*.24f,"b3c99c",.73f,2.28f);
        // Service shed. Daylight leaks in past the torn front seal but the
        // mechanic's lamp and the second pool above the lathe are on circuit 4.
        y.Light(P(-16.227f,2.786f,-18.329f),"f0b16d",6.03f,6.26f);
        y.Light(P(-19.693f,2.131f,-14.524f),"afbfbb",3.41f,4.97f);
        y.Light(P(-13.071f,2.93f,-16.531f),"c6bb91",1.59f,4.331f);
        y.GroundWorks();
        y.Barrier(P(0,-.143f,0),P(75,.25f,75));
        // Landmark dressing uses its own sequence, independent of terrain detail.
        y.rng=new System.Random(91798);
        Barn(y); Outbuilding(y,-1); Outbuilding(y,1);
        Power(y); Pen(y); Perimeter(y);
        y.Detail(1);
        Truck(y);
        y.Detail(0);
        Wild(y);
        // Keep the dressing deterministic across mobile foliage densities.
        y.rng=new System.Random(947622);
        FarmTraces(y);
        for(int i=0;i<Plan.Nests.Length;i++){
            y.Interior(i+1,6);
            Nest(y,i);
        }
        y.Interior(0);
        for(int i=0;i<Plan.Ammo.Length;i++){
            var p=Flat(Plan.Ammo[i]);
            FieldCases(y,p,i);
        }
        y.rng=new System.Random(1008357);
        FarmCircuits(y);
        MachineShed(y);
        Sluice(y);
        RestlessStock(y);
        YardReturns(y);
        InterruptedRepair(y);
        WaterWorks(y);
        y.InstallRainwater();
        y.Dump();
        y.SetWeather();
        return y;
    }
    static void Barn(Yard y){
        y.Box(P(0,-.087f,20.25f),P(16.88f,.18f,12.49f),"b2a591",2,false,.236f);
        for(int end=0;end<2;end++){
            float z=end==0?14:26.5f;
            for(int s=-1;s<2;s+=2) {
                y.Box(P(s*5.25f,2.38f,z),P(6.3f,4.76f,.176f),"ae705b",3,true,.273f,turn:1);
                if(end==0)y.Box(P(s*8.4f,2.35f,20.25f),P(.166f,4.7f,12.49f),"a47f72",3,end==0,.3f,turn:1);
                
            }
            if(end==1)y.Box(P(0,2.31f,z),P(4.223f,4.63f,.18f),"a67962",3,true,turn:1);
            y.Box(P(0,4.59f,z),P(4.26f,1.28f,.22f),"ae715d",3,false,.26f,turn:1);
            for(int i=-24;i<=24;i++){
                float x=i*.34f,u=Mathf.Abs(x);
                float top=u<5.37f?9.83f-u*.416f:7.595f-(u-5.37f)*.935f;
                float h=Mathf.Max(.07f,top-4.61f);
                string c=(i*i+13*i+92)%7==2?"8b5544":(i%5==1?"9b604f":"b76e55");
                y.Box(P(x,4.577f+h*.5f,z),P(.344f,h,.162f),c,3,false,.357f,turn:1,step:2.7f);
            }
            for(int i=-5;i<=5;i++){
                float x=i*1.58f;
                if(end==0&&Mathf.Abs(x)<2)continue;
                y.Box(P(x,2.4f,z-.113f),P(.083f,4.8f,.085f),"ae896a",13);
            }
        }
        // Gambrel roof & visible trusses
        for(int s=-1;s<=1;s+=2){
            Vector3[] cross={P(0,9.85f,0),P(5.43f*s,7.65f,0),P(8.85f*s,4.27f,0)};
            for(int j=0;j<2;j++){
                var a=cross[j];var b=cross[j+1];
                float ang=Mathf.Atan2((b-a).y,(b-a).x)*Mathf.Rad2Deg;
                y.BoxQ((a+b)*.5f+Z*20.25f,P((b-a).magnitude+.15f,.173f,14.11f),Quaternion.Euler(0,0,ang),Roof,4);
                for(int u=0;u<5;u++)y.Rod(a+Z*(13.77f+u*3.23f)-Y*.195f,b+Z*(13.77f+u*3.23f)-Y*.195f,.23f,Wood,13);
            }
            y.Box(P(s*8.4f,4.92f,20.25f),P(.16f,.65f,12.65f),Creosote,3);
            for(int j=0;j<5;j++){
                float z=14.1f+j*3.026f;
                y.Box(P(s*7.87f,2.44f,z),P(.211f,4.88f,.262f),Wood,13,true);
                y.Rod(P(s*7.87f,3.3f,z),P(s*5.86f,4.92f,z),.193f,Wood,13);
                y.Rod(P(s*7.87f,4.27f,z),P(s*5.13f,7.21f,z),.156f,Wood,13);
                if(s==1)y.Box(P(0,4.86f,z),P(16.41f,.29f,.242f),Wood,13);
                if(s==1)y.Box(P(0,7.014f,z),P(.196f,4.37f,.242f),Wood,13);
            }
            // Doors are open, sliding out of the entry
            var d=P(s*4.24f,2.031f,13.745f);
            y.Box(d,P(4.05f,4.07f,.18f),s<0?"87644c":"906e53",2,true,.341f,turn:1);
            for(int k=-1;k<2;k+=2){
                y.Box(d+Y*(k*1.93f)-Z*.119f,P(4.08f,.145f,.105f),Wood,13);
                y.Box(d+X*(k*1.946f)-Z*.119f,P(.133f,4.04f,.105f),Wood,13);
            }
            y.Rod(d-P(s*1.877f,1.835f,.122f),d+P(s*1.877f,1.835f,-.122f),.149f,Wood,13);
            y.Box(P(s*2.18f,2.177f,13.602f),P(.195f,4.36f,.23f),"8c8a74",10);
        }
        y.Box(P(0,4.16f,13.62f),P(13.58f,.21f,.22f),Iron,10);
        y.Box(P(0,4.65f,13.8f),P(16.88f,.18f,.19f),Wood,13);
        WeatheredBarn(y);
        Lamp(y,P(0,4.016f,13.128f),"ecc183",.315f);
        BarnSkin(y);
        y.Interior(3);
        BarnStock(y);
        y.Interior(0);
    }
    static void Lamp(Yard y,Vector3 p,string color,float r=.228f) {
        y.Tube(p+Y*.052f,p+Y*.26f,r,.042f,Steel,10,12);
        y.Tube(p+Y*.014f,p+Y*.043f,r*.829f,r*.883f,color,-1,12,false,1.2f);
        y.Tube(p-Y*.104f,p+Y*.021f,r*.224f,r*.236f,color,-1,9,false,1.2f);
        y.Tube(p+Y*.243f,p+Y*.75f,.013f,.013f,Black,-1,6);
        y.Halo(p-Y*.15f,r*6.8f,color,.647f);
    }
    static void Bale(Yard y,Vector3 p,float d) {
        BaleCollider(y,p,d);
        LooseStraw(y,p,d);
    }
    static void Outbuilding(Yard y,int s){
        bool left=s<0;Vector3 o=P(s*18.1f,0,-1.91f);
        string c=left?"afa390":"bdb7a3";int tex=left?8:4;
        y.Box(o-Y*.089f,P(10.61f,.19f,14.06f),left?"d8d2b9":"bfc3bc",1,false,.275f);
        y.Box(o+Y*1.82f+X*s*5.31f,P(.219f,3.67f,14.12f),c,tex,true,left?.485f:.303f);
        for(int k=-1;k<2;k+=2){
            y.Box(o+P(0,1.817f,7.03f*k),P(10.62f,3.65f,.224f),c,tex,true,left?.485f:.314f);
            SashWall(y,o,s,k,c,tex);
            y.Box(o+P(-s*5.3f,1.53f,k*1.44f),P(.45f,3.077f,.178f),Tin,10);
            y.Box(o+P(-s*5.35f,2.235f,k*1.397f),P(.442f,.509f,.021f),"a78c61");
            // Continuous end panels meet the roof underside all the way to
            // the ridge. The exposed runs are trimmed on the outside only.
            for(int d=-1;d<=1;d+=2){
                var seam=o+P(0,3.601f,k*7.032f);
                for(int side=-1;side<=1;side+=2){
                    var a=seam+Z*(side*.094f);
                    var b=a+X*(d*5.479f);
                    y.Facet(a,b,b+Y*.031f,a+Y*1.745f,left?"716752":"768274",4,.494f,.691f,true,Z*side);
                }
                y.Rod(seam+P(0,1.771f,k*.458f),seam+P(d*5.839f,-.058f,k*.458f),.142f,left?"786249":"6b6d59",3,depth:.207f);
                y.Box(seam+P(2.344f*d,.524f,k*.112f),P(.1f,1.031f,.119f),left?"65513a":"4f5a4c",0);
            }
            y.BoxQ(o+P(k*2.863f,4.481f,0),P(6.104f,.197f,14.93f),Quaternion.Euler(0,0,k*-17.6f),left?"6b574a":"78807b",4);
            y.Box(o+P(k*5.698f,3.531f,0),P(.11f,.208f,14.92f),Steel,10);
            y.Box(o+P(k*5.163f,1.824f,-7.135f),P(.18f,3.762f,.18f),Steel,10);
        }
        for(int j=-2;j<=2;j++){
            y.Box(o+P(0,3.433f,j*2.718f),P(10.53f,.19f,.138f),Tin,10);
            for(int k=-1;k<2;k+=2)y.Rod(o+P(k*5.13f,3.31f,j*2.718f),o+P(0,5.13f,j*2.718f),.115f,Steel,10);
        }
        y.Box(o+P(-s*5.3f,3.34f,0),P(.239f,.835f,3.24f),c,tex,true);
        for(int i=-1;i<2;i+=2){
            y.Box(o+P(-s*6.369f,3.256f,i*1.75f),P(.182f,.083f,.123f),Tin,0);
            y.Rod(o+P(-s*5.35f,2.479f,i*1.75f),o+P(-s*6.43f,3.253f,i*1.75f),.067f,Steel);
        }
        y.Box(o+P(-s*5.98f,3.334f,0),P(1.34f,.102f,3.91f),Iron,4);
        EnamelNotice(y,left?Print.Pump:Print.Hatch,o+P(-s*6.67f,3.365f,0),s*90,left?1.838f:1.715f,.362f,left?"604336":"4e5147",left?-.78f:.38f,.232f);
        ServiceFacades(y,o,s);
        ServiceThreshold(y,o,s);
        Lamp(y,o+P(-s*5.892f,3.002f,-.1f),left?"e6ba83":"d3d9bd");
        y.Interior(left?1:2);
        if(left)Pumps(y);else Hatchery(y);
        y.Interior(0);
    }


    static void Nest(Yard y,int i){
        Vector3 p=Plan.Nests[i],console=Flat(Plan.Stations[i]);
        // Keep the original barricade and the live cryo contacts exactly where
        // navigation and hand interactions expect them.
        y.Barrier(p+Y*.131f,P(.872f*1.76f,.872f*1.76f,.262f),Quaternion.LookRotation(Y));
        y.Bedding(p,i);
        y.Box(console+Y*.57f,P(.586f,1.156f,.512f),"435755",10,true);
        y.Box(console+Y*.583f,P(.616f,.76f,.536f),Black,11);
        y.Box(console+Y*1.138f,P(.64f,.259f,.57f),"889685",10);
        y.Box(console+Y*1.286f,P(.498f,.038f,.411f),Black);
        // Steel collar and a recessed, backlit plunger. A milled bezel protects
        // the status display on the outward face of the unit.
        y.Tube(console+Y*1.303f,console+Y*1.321f,.121f,.111f,"71634d",10,24);
        y.Tube(console+Y*1.321f,console+Y*1.327f,.109f,.101f,"393931",10,20);
        y.Tube(console+Y*1.327f,console+Y*1.34f,.087f,.084f,"0e100f",10,20);
        y.Tube(console+Y*1.339f,console+Y*1.37f,.057f,.061f,"633c26",10,18);
        int facing=i==1?-1:1;
        var bezel=console+Y*1.165f+X*.329f*facing;
        y.Box(bezel,P(.024f,.156f,.429f),"302e27",10);
        y.Box(bezel+X*facing*.013f,P(.002f,.119f,.359f),"0e140f",rough:1.1f);
        for(int k=-1;k<=1;k+=2){
            for(int m=-1;m<=1;m+=2){
                var bolt=console+P(k*.137f,1.303f,m*.154f);
                y.Tube(bolt,bolt+Y*.014f,.015f,.014f,"797971",10,6);
            }
            var a=console+X*k*.224f;
            for(int m=-1;m<=1;m+=2)y.Tube(a+Y*1.283f+Z*m*.187f,a+Y*1.419f+Z*m*.187f,.021f,.021f,"8c7545",10,9);
            y.Tube(a+Y*1.413f-Z*.201f,a+Y*1.413f+Z*.201f,.024f,.024f,"af8b50",10,9);
            y.Tube(a+Y*1.413f-Z*.121f,a+Y*1.413f+Z*.121f,.026f,.026f,"483f2c",10,9);
        }
        for(int s=-1;s<=1;s+=2){
            var panel=console+Z*s*.277f+Y*.589f;
            y.Box(panel,P(.429f,.547f,.031f),"687263",10);
            for(int v=0;v<5;v++)y.Plane(panel+P(0,-.194f+v*.052f,s*.017f),X*(s*.298f),Y*.024f,"262b28");
            var indicator=panel+P(0,.132f,s*.018f);
            y.Plane(indicator,X*(s*.352f),Y*.092f,"292e29");
            for(int v=0;v<3;v++)y.Plane(indicator+P(-.117f+.065f*v,0,s*.003f),X*(s*.029f),Y*.029f,v==0?"beba7b":"667158");
            y.Box(console+P(s*.312f,.592f,0),P(.016f,.523f,.394f),"565e50",10);
            y.Box(console+P(s*.315f,.784f,0),P(.022f,.122f,.321f),"292e2c",11);
            y.Tube(console+P(s*.316f,.674f,-.104f),console+P(s*.341f,.674f,-.104f),.044f,.042f,"8b6d42",10,6);
        }

        var dir=(p-console).normalized;
        for(int k=-1;k<2;k+=2){
            Vector3 q=console+Vector3.Cross(dir,Y)*.197f*k;
            y.Tube(q+Y*.682f,q+Y*.334f+dir*.73f,.055f,.055f,Steel,10,8);
        }
    }


    static void Pen(Yard y) {
        var c=Plan.Trap;
        for(int s=-1;s<=1;s+=2) {
            var m=c+X*(s*3.54f);
            y.Barrier(m+Y*1.44f,P(.204f,2.91f,7.823f));
            for(int j=-2;j<=2;j++){
                Vector3 post=m+Z*j*1.901f;
                y.Box(post+Y*1.51f,P(.16f,3.14f,.164f),Steel,10);
                y.Box(post+Y*.274f,P(.257f,.57f,.247f),Tin,10);
                y.Box(post+Y*2.691f,P(.169f,.239f,.177f),"a98545",3);
                y.Rod(post+Y*3.01f,post+Y*3.48f-X*s*.319f,.069f,Iron);
            }
            for(int j=0;j<27;j++)y.Box(m+P(0,1.479f,-3.725f+j*.287f),P(.052f,2.87f,.058f),Iron);
            for(int j=0;j<6;j++)y.Box(m+Y*(.18f+.536f*j),P(.095f,.074f,7.665f),Steel);
            y.Wire(m+P(-s*.319f,3.47f,-3.8f),m+P(-s*.319f,3.47f,3.8f),.047f,.02f,Steel);
            y.Box(m+P(0,1.847f,-3.802f),P(.341f,3.772f,.353f),Steel,10);
            y.Box(m+P(0,.903f,-4.005f),P(.183f,1.499f,.051f),"927141",3);
        }
        Vector3 back=c+Z*3.824f;
        y.Barrier(back+Y*1.56f,P(7.15f,3.16f,.169f));
        for(int i=0;i<=24;i++)y.Box(back+P(i*.29f-3.48f,1.52f,0),P(.051f,3.09f,.059f),Iron);
        for(int i=0;i<7;i++)y.Box(back+Y*(.149f+i*.473f),P(7.1f,.066f,.107f),Steel);
        y.Box(c+P(0,3.59f,-3.804f),P(7.78f,.412f,.38f),"727364",10);
        y.Box(c+P(0,3.379f,-3.809f),P(7.21f,.171f,.44f),Black,11);
        y.Box(c+P(0,3.258f,-3.809f),P(7.17f,.072f,.46f),"a88d56",3);
        Vector3 p=Flat(Plan.Switch);
        y.Box(p+Y*.648f,P(.748f,1.29f,.542f),"8d794c",10,true);
        y.Box(p+Y*1.03f-Z*.299f,P(.612f,.439f,.074f),Black);
        y.Tube(p+Y*1.06f-Z*.333f,p+Y*1.06f-Z*.383f,.105f,.084f,"d65834");
        y.Tube(p+Y*1.24f,p+Y*1.67f,.024f,.024f,Steel);
        y.Box(p+P(0,1.442f,-.128f),P(.624f,.206f,.144f),"686452",10);
        y.Box(p+P(0,1.442f,-.204f),P(.57f,.165f,.01f),"161811",rough:1.1f);
        y.Box(p+P(0,1.566f,-.146f),P(.669f,.03f,.241f),Rail,10);
        for(int j=-1;j<2;j+=2)y.Rod(p+P(.23f*j,1.206f,-.109f),p+P(.232f*j,1.387f,-.107f),.03f,Steel,10);
        y.Tube(p+Y*1.67f,p+Y*1.83f,.073f,.084f,Amber,-1,10,false,1.1f);
        GateHardware(y,p,c);
        for(int k=-1;k<=1;k+=2){
            Vector3 b=back-Z*.26f+Y*2.31f+X*k*.62f;
            y.Tube(b,b-Z*.334f,.073f,.256f,Tin,10,12);
            y.Tube(b-Z*.333f,b-Z*.354f,.226f,.227f,Black);
        }
    }
    static void Power(Yard y){
        var poles=new[]{P(-17,0,-30),P(-8.63f,0,-12.4f),P(-10.33f,0,8.41f),P(-11.79f,0,30.72f),P(11.33f,0,30.61f),P(11.33f,0,7.9f),P(11.21f,0,-14.62f),P(13.6f,0,-31.55f)};
        for(int j=0;j<poles.Length;j++){
            var a=poles[j];
            y.Tube(a,a+Y*7.78f,.204f,.119f,Wood,9,9,true);
            y.Box(a+Y*7.28f,P(2.584f,.135f,.171f),Wood,13);
            for(int k=-1;k<=1;k++){
                Vector3 p=a+P(k*1.059f,k==0?7.766f:7.329f,0);
                y.Tube(p,p+Y*.205f,.067f,.07f,Rim,-1,7);
                if(j>0)y.Wire(p+Y*.16f,p+Y*.16f+poles[j-1]-a,k==0?1.314f:1.83f,.021f,Black,12);
            }
            if(j==1||j==5){
                float s=j==1?1:-1;
                y.Rod(a+Y*5.88f,a+Y*5.98f+X*s*1.166f,.087f,Steel,10);
                y.Rod(a+Y*5.03f,a+Y*5.96f+X*s*1.013f,.053f,Steel);
                Lamp(y,a+P(1.065f*s,5.3f,0),j==1?"f2cb92":"bfcbc1",.298f);
            }
        }
        // Grain silos, cage ladder and elevated water tank on the west access road
        for(int s=0;s<2;s++){
            var a=P(-19.27f+6.281f*s,0,17.004f+2.3f*s);
            float h=11.58f-s*2.03f;
            y.Tube(a,a+Y*h,2.659f,2.656f,s==0?"acb2aa":"918c7f",4,26,true,.793f,.408f,false,true);
            for(int j=0;j<7;j++)y.Tube(a+Y*j*h/7,a+Y*(j*h/7+.073f),2.708f,2.708f,"595f57",0,26,false,.738f,.4f,false);
            y.Tube(a+Y*h,a+Y*(h+2.06f),2.76f,.372f,Tin,4,24,false,.698f,.56f);
            y.Tube(a+Y*(h+2f),a+Y*(h+2.59f),.38f,.32f,Steel,10);
            for(int k=-1;k<2;k+=2)y.Box(a+P(k*.291f,h*.52f,-2.802f),P(.041f,h*1.03f,.049f),Iron);
            for(int j=0;j<Mathf.FloorToInt(h/.318f);j++)y.Box(a+P(0,.39f+j*.318f,-2.801f),P(.578f,.036f,.04f),Iron);
            GrainBin(y,a,h,s);
        }
        GrainTransfer(y);
        Vector3 v=P(19,0,18.66f);
        for(int k=0;k<6;k++){
            var a=v+Quaternion.Euler(0,k*60,0)*X*2.271f;
            var b=v+Quaternion.Euler(0,(k+1)*60,0)*X*2.271f;
            y.Tube(a,a+Y*9.34f,.112f,.097f,Iron,10,8,true);
            for(int j=0;j<3;j++){
                y.Rod(a+Y*j*3,b+Y*(j*3+3),.069f,Iron);
                y.Rod(b+Y*j*3,a+Y*(j*3+3),.065f,Iron);
                y.Rod(a+Y*(j*3+3),b+Y*(j*3+3),.146f,Steel);
            }
        }
        y.Tube(v+Y*7.212f,v+Y*9.251f,.375f,2.755f,Iron,10,20);
        y.Tube(v+Y*9.21f,v+Y*13.11f,2.77f,2.77f,"bfc0b3",4,24);
        y.Tube(v+Y*13.1f,v+Y*14.69f,2.95f,.162f,Tin,10,24);
        y.Tube(v+Y*14.683f,v+Y*14.91f,.086f,.087f,"ff5931",-1,8,false,1.1f);
        y.Halo(v+Y*14.92f,2,"eb3d21",.561f);
        TankDetails(y,v);
        y.Detail(4);
        WindPump(y);
        y.Detail(0);
    }


    static void Perimeter(Yard y){
        Vector3[] sides={P(-27.95f,0,-27),P(27.95f,0,-27),P(27.95f,0,30),P(-27.95f,0,30)};
        for(int i=0;i<4;i++){
            var a=sides[i];var b=sides[(i+1)%4];
            y.Barrier((a+b)*.5f+Y*1.88f,P(.221f,4.1f,Vector3.Distance(a,b)),Quaternion.LookRotation(b-a));
            for(int j=0;j<22;j++){
                var l=Vector3.Lerp(a,b,j/22f);var h=Vector3.Lerp(a,b,(j+1)/22f);
                y.ShadePatch(l,.224f,.233f,.578f);
                FencePanel(y,l,h,i,j);
            }
        }
        for(int i=0;i<5;i++){
            var p=P(i%2==0?-6.89f:7.13f,0,-9.51f+i*4.367f);
            if(i==0){BaleCollider(y,p,1.655f);BaleCollider(y,p-X*1.65f,1.65f);continue;}
            if(i==1){BaleCollider(y,p,1.655f);continue;}
            Bale(y,p,1.655f);
            if(i%2==0)Bale(y,p-X*1.65f,1.65f);
            if(i==3)Bale(y,p+Y*1.025f,1.521f);
        }
    }
    static void Wild(Yard y){
        Timberline(y);
        Windbreak(y);
    }
}
}

