using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public static partial class Site {
    const string Wood="b6a183",Iron="847e73",Creosote="8b735e",Tin="989d94",Roof="596967";
    public static Yard Farm() {
        var y=new Yard("02 / Hollow Acre");
        y.Light(P(-.4f,4.1f,13.19f),"f4c587",11.7f,12);
        y.Light(P(-1.7f,2.8f,-18.88f),"ef4428",5.5f,6);
        y.Light(P(0,2.4f,-19.5f),"d2d5c9",2.53f,5.9f);
        y.Light(P(4.18f,1.92f,2.4f),"ff7437",3,4.35f);
        y.Light(P(-11.94f,3,-2.41f),"e4c085",9.15f,8.5f);
        y.Light(P(12,3,-2.11f),"d2d6be",4.84f,7.5f);
        y.Light(P(-17.9f,3.05f,2),"c0cbbd",6.83f,6.7f);
        y.Light(P(-20.6f,3,-6.33f),"ddb488",5.9f,7.1f);
        y.Light(P(17.4f,2.74f,-6.38f),"edc293",7.44f,7.1f);
        y.Light(P(19.3f,2.7f,2.63f),"aec9b6",4.25f,6.1f);
        y.Light(P(-3.8f,4.2f,20.41f),"efcc9a",7.7f,9.1f);
        y.Light(P(4.15f,3.4f,23.97f),"c48b6a",4.86f,6.8f);
        y.Light(P(-7.6f,5.4f,-12.4f),"f3ce96",13.42f,10.2f);
        y.Light(P(10.3f,5.42f,7.9f),"c3cdca",5.1f,9.25f);
        for(int i=0;i<3;i++)y.Light(Plan.Stations[i]+Y*.37f,"ff7241",2.36f,3.85f);
        for(int i=0;i<4;i++)y.Light(Plan.Ammo[i]+Y*.24f,"b3c99c",.73f,2.28f);
        // Small, independently culled ground patches
        for(int i=-4;i<=4;i++)for(int j=-4;j<=4;j++){
            int t=Mathf.Abs(i)+Mathf.Abs(j)>3?14:5;
            y.Plane(P(i*10,-.051f,j*10),X*10.001f,-Z*10.001f,"c7c4ab",t,.239f,.59f,1);
        }
        y.Barrier(P(0,-.143f,0),P(75,.25f,75));
        y.Plane(P(0,-.024f,-4.67f),X*5.6f,-Z*38.46f,"bbbeb3",7,.267f,.69f,.67f);
        for(int s=-1;s<=1;s+=2){
            y.Plane(P(s*8f,-.028f,-1.96f),X*10.4f,-Z*3.73f,"a9a393",7,.254f,.61f);
            for(int i=0;i<49;i++){
                var v=P(s*y.R(2.28f,3.02f),-.018f,-23.06f+.77f*i);
                if(i%7==1)y.Tube(v,v+Y*y.R(.016f,.049f),.066f,.031f,"564c3d",5,6);
            }
        }
        Barn(y); Outbuilding(y,-1); Outbuilding(y,1);
        Power(y); Pen(y); Perimeter(y); Truck(y); Wild(y);
        // Keep the dressing deterministic across mobile foliage densities.
        y.rng=new System.Random(947622);
        FarmTraces(y);
        for(int i=0;i<Plan.Nests.Length;i++)Nest(y,i);
        for(int i=0;i<Plan.Ammo.Length;i++){
            var p=Flat(Plan.Ammo[i]);
            Crate(y,p,1.17f,.61f,.78f,"565f4d");
            Crate(y,p+.618f*Y,.911f,.328f,.614f,"707354");
            y.Box(p+Y*.961f,P(.29f,.026f,.043f),"acc4a0",rough:1.1f);
            float yaw=Quaternion.LookRotation((p-(i==2?P(0,0,18):Vector3.zero)).normalized).eulerAngles.y;
            if(i==3)yaw=-90;
            FarmPlate(y,p+Y*1.032f,yaw,.78f,.166f,"+  RESUPPLY","b7c9a8","3e4941");
        }
        y.Dump();return y;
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
        Lamp(y,P(-3.8f,4.17f,20.41f),"ffd595");
        Lamp(y,P(4.15f,3.41f,23.97f),"d9a373");

        // Three stalls and a hay loft, leaving two loops around the nest
        for(int i=0;i<3;i++){
            float z=17.9f+i*3.15f;
            var p=P(4.21f,0,z);
            y.Barrier(p+P(1.77f,.69f,0),P(3.58f,1.38f,.135f));
            for(int j=0;j<6;j++)y.Box(p+P(1.77f,.157f+j*.205f,0),P(3.58f,.173f,.086f),"93816d",2);
            for(int j=0;j<8;j++)y.Tube(p+P(.082f+j*.48f,1.229f,0),p+P(.082f+j*.48f,2.05f,0),.024f,.024f,Iron,-1,7);
            y.Rod(p+Y*2.06f,p+P(3.65f,2.06f,0),.072f,Steel);
            y.Box(p+Y*1.09f,P(.205f,2.18f,.206f),Wood,13);
        }
        y.Box(P(5.92f,3.166f,21.93f),P(4.33f,.27f,8.723f),Wood,2);
        for(int i=0;i<7;i++)Bale(y,P(5.0f+(i%3)*1.12f,3.32f+(i/3)*.714f,18.74f),1.125f);
        for(int i=0;i<4;i++)Bale(y,P(-6.62f+i%2*1.32f,i/2*.827f,17.19f),1.32f);
        Bale(y,P(-6.41f,0,23.61f),1.43f);
        y.Wire(P(-7.8f,4.27f,17),P(3.15f,4.78f,17.71f),1.74f,.024f,Black);
        y.Wire(P(-7.8f,4.37f,17.34f),P(3.15f,4.78f,17.92f),1.47f,.019f,Black);
        for(int i=0;i<4;i++) {
            var a=P(3.17f+i*.61f,4.75f,21.32f+i*.124f);
            var b=a-Y*y.R(1.91f,2.72f);
            y.Tube(a,b,.013f,.013f,Steel,-1,6);
            y.Rod(b,b+P(.05f,-.1f,0),.028f,Iron);
            y.Rod(b+P(.05f,-.1f,0),b+P(.119f,-.035f,0),.028f,Iron);
        }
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
        y.Box(o+Y*1.82f+X*s*5.31f,P(.219f,3.67f,14.12f),c,tex,true,.303f);
        for(int k=-1;k<2;k+=2){
            y.Box(o+P(0,1.817f,7.03f*k),P(10.62f,3.65f,.224f),c,tex,true,.314f);
            y.Box(o+P(-s*5.3f,1.82f,k*4.248f),P(.187f,3.66f,5.582f),c,tex,true,.321f);
            var win=o+P(-s*5.422f,2.04f,k*4.62f);
            y.Box(win,P(.082f,1.34f,2.413f),"232928",10);
            for(int i=0;i<4;i++)for(int j=0;j<2;j++) {
                var g=win+P(-s*.047f,-.303f+j*.602f,-.885f+i*.589f);
                int pane=(i*7+j*3+7+k*2+(left?1:0))%6;
                string tone=left?(pane==1?"85735a":pane==2?"574836":"302e2a"):
                    (pane==1?"555b53":pane==5?"4c524d":"1e2424");
                y.Box(g,P(.026f,.553f,.528f),tone,rough:pane==1||left&&pane==2?1.1f:.42f);
            }
            y.Box(win+P(-s*.139f,-.724f,0),P(.302f,.19f,2.72f),Steel,10);
            y.Box(o+P(-s*5.3f,1.53f,k*1.44f),P(.45f,3.077f,.178f),Tin,10);
            y.Box(o+P(-s*5.35f,2.235f,k*1.397f),P(.442f,.509f,.021f),"a78c61");
            for(int i=0;i<9;i++){
                float x=i*.615f;
                float h=(5.52f-x)*.318f;
                y.Box(o+P(s*(x+.153f),3.567f+h*.5f,7.031f*k),P(.622f,h,.154f),Iron,4);
                y.Box(o+P(-s*(x+.153f),3.567f+h*.5f,7.031f*k),P(.622f,h,.154f),Iron,4);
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
            y.Box(o+P(-s*5.93f,3.144f,i*1.75f),P(.115f,.089f,.061f),Tin);
            y.Rod(o+P(-s*5.35f,2.479f,i*1.75f),o+P(-s*6.43f,3.253f,i*1.75f),.067f,Steel);
        }
        y.Box(o+P(-s*5.98f,3.334f,0),P(1.34f,.102f,3.91f),Iron,4);
        FarmPlate(y,o+P(-s*6.68f,3.345f,0),s*90,left?2.87f:2.47f,.402f,left?"PUMP HOUSE":"HATCHERY","bfb49b",left?"624438":"4e534c");
        ServiceFacades(y,o,s);
        Lamp(y,o+P(-s*5.892f,3.002f,-.1f),left?"e6ba83":"d3d9bd");
        if(left)Pumps(y);else Hatchery(y);
    }


    static void Pumps(Yard y){
        Lamp(y,P(-17.9f,3.05f,2),"bbc4b5");
        Lamp(y,P(-20.6f,2.94f,-6.31f),"ffbe7d");
        for(int i=0;i<3;i++){
            var p=P(-21.95f,0,-6.62f+i*2.344f);
            y.Tube(p+Y*.2f,p+Y*2.542f,.908f,.911f,"77928b",10,20,true);
            y.Tube(p+Y*2.542f,p+Y*2.854f,.912f,.334f,"849589",10,20);
            y.Tube(p,p+Y*.22f,.633f,.91f,Steel,10,20);
            for(int j=0;j<3;j++)y.Tube(p+Y*(.32f+j*.992f),p+Y*(.396f+j*.992f),.95f,.95f,Iron,10,20);
            y.Tube(p+Y*2.835f,p+Y*3.127f,.142f,.142f,"864a36",10,10);
            y.Tube(p+Y*3.128f,p+Y*3.128f+X*4.6f,.136f,.136f,"a05232",10,9);
            y.Tube(p+X*.82f+Y*.81f,p+X*1.941f+Y*.81f,.119f,.119f,"814636",10,9);
            y.Tube(p+X*1.903f,p+X*1.903f+Y*.84f,.119f,.119f,"844835",10,9,true);
            y.Tube(p+X*1.41f+Y*.81f,p+X*1.41f+Y*1.17f,.032f,.048f,Steel);
            var h=p+X*1.41f+Y*1.17f;
            for(int j=0;j<12;j++){
                Vector3 Ring(int k)=>h+Quaternion.Euler(0,k*30,0)*Z*.203f;
                y.Rod(Ring(j),Ring(j+1),.032f,"9e3721");
                if(j%3==0)y.Rod(h,Ring(j),.021f,"9e3721");
            }
            FarmPlate(y,p+X*.934f+Y*1.728f,-90,.41f,.173f,"P-0"+(i+1),"999783","4c5448");
        }
        for(int k=0;k<5;k++) {
            Vector3 a=P(-17.28f+k*.259f,3.127f,-8.96f);
            y.Tube(a,a+Z*13.25f,.114f,.113f,k==0?"884430":Iron,10,9);
            for(int j=0;j<6;j++)y.Tube(a+Z*(.4f+2.39f*j),a+Z*(.54f+2.39f*j),.138f,.138f,Steel,-1,9);
            y.Tube(a+Z*13.2f,a+Z*13.2f-Y*3.16f,.111f,.111f,Iron,10,9);
        }
        y.Box(P(-16.88f,1.258f,-5.699f),P(1.24f,2.526f,2.457f),"728078",10,true);
        y.Box(P(-16.88f,1.451f,-4.45f),P(1.058f,1.624f,.133f),Black,11);
        for(int i=0;i<4;i++)y.Box(P(-17.24f+i*.24f,1.854f,-4.376f),P(.062f,.083f,.042f),i==2?Red:Amber,rough:1.1f);
        Crate(y,P(-14.08f,0,3.91f),1.64f,.82f,1.37f);
        y.Box(P(-21.94f,.43f,4.63f),P(2.487f,.88f,.741f),Iron,10,true);
        y.Box(P(-21.94f,.934f,4.63f),P(2.518f,.122f,.769f),Steel,10);
    }
    static void Hatchery(Yard y){
        Lamp(y,P(17.4f,2.8f,-6.43f),"ffc390");
        Lamp(y,P(19.3f,2.706f,2.633f),"c9f9e0");
        // stacked wire cages over cupped feed troughs
        for(int i=0;i<4;i++){
            float x=i==0?15.85f:i==1?15.68f:i==2?19.1f:22.24f;
            float z=i==0?-6.35f:i==1||i==2?2.39f:-1.95f;
            int n=i==3?10:3;
            Vector3 m=P(x,0,z);
            y.Barrier(m+Y*1.214f,P(1.19f,2.4f,n*1.267f));
            for(int k=0;k<3;k++){
                var p=m+Y*(.24f+k*.69f);float len=n*1.267f;
                y.Box(p,P(1.22f,.079f,len),Tin,10);
                y.Box(p+P(.092f,.387f,0),P(.818f,.599f,len-.094f),k==1?"454443":"363837",11,false,.61f,step:2.7f);
                y.Box(p+Y*.729f,P(1.17f,.059f,len),Steel,10);
                y.Box(p-X*.633f+Y*.12f,P(.178f,.13f,len),Steel,10);
                for(int j=0;j<n;j++){
                    Vector3 a=p-Z*(len*.5f-j*1.267f)-X*.566f;
                    y.Box(a+Y*.335f,P(.048f,.677f,.056f),Tin);
                    int id=i*37+j*11+k*17;
                    bool bent=id%7==3,open=id%11==6;
                    var reach=open?P(-.438f,-.093f,1.084f):P(0,0,1.267f);
                    for(int u=1;u<=6;u++){
                        if(bent&&(u==3 || u==4))continue;
                        var bar=a+reach*(u/7f)+Y*.35f;
                        var rise=bent && (u==2||u==5)?P(-.063f,.659f,u==2?-.159f:.145f):Y*.677f;
                        // A pair of folded iron edges gives the front slats depth at a grazing angle.
                        y.Plane(bar,Z*.019f,rise,Iron);
                        y.Plane(bar,-Z*.019f,rise,"827e72");
                        y.Plane(bar+Z*.0095f,X*.017f,rise,"695f52");
                    }
                    if(open||bent){
                        y.Rod(a+Y*.054f,a+reach+Y*.054f,.043f,Iron);
                        y.Rod(a+Y*.658f,a+reach+Y*.658f,.039f,Iron);
                        y.Rod(a+reach+Y*.054f,a+reach+Y*.655f,.041f,Iron);
                    }
                    if(id%5!=1){
                        var card=a+Y*(.481f+(id%4)*.011f)+reach*(id%3==1?.711f:.213f)-X*.026f;
                        y.Plane(card,Z*.203f,Y*.123f,id%4==0?"917549":"a9aa8e",2);
                        y.Plane(card+Y*.021f-X*.006f,Z*.133f,Y*.021f,"615b47");
                    }
                    if(id%3!=0)y.Box(a+Y*.421f+reach*.652f,P(.068f,.105f,.071f),i==3?"733823":"756044");
                }
            }
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                y.Box(m+P(a*.552f,1.21f,b*.633f*n),P(.056f,2.41f,.052f),Iron,10);
        }
        for(int u=0;u<3;u++){
            Vector3 a=P(16.3f+u*2.307f,3.32f,-8.232f);
            y.Wire(a,a+Z*12.5f,.57f,.031f,Black);
            y.Tube(a-Y*.12f,a-Y*.12f+Z*12.643f,.055f,.054f,Steel,10,8);
        }
        y.Box(P(18.855f,.424f,-8.283f),P(3.172f,.852f,.762f),"8c8b79",10,true);
        y.Box(P(18.855f,.875f,-8.283f),P(3.25f,.072f,.817f),Rim);
        FarmPlate(y,P(18.855f,2.176f,-8.764f),180,1.38f,.242f,"DO NOT FEED","afa38b","843f30");
    }
    static void Nest(Yard y,int i){
        Vector3 p=Plan.Nests[i],console=Flat(Plan.Stations[i]);
        y.Tube(p,p+Y*.262f,.872f,.822f,"695138",6,18,true);
        y.Tube(p+Y*.245f,p+Y*.297f,.834f,.713f,"754b38",6,17);
        for(int k=0;k<189;k++){
            float a=y.R(-3.14f,3.14f),d=y.R(.571f,1.242f);
            Vector3 v=P(Mathf.Sin(a),0,Mathf.Cos(a)),h=Vector3.Cross(Y,v);
            float rise=Mathf.Clamp((.991f-d)*1.677f,.017f,.297f);
            Vector3 q=p+v*d+Y*(rise+y.R(-.009f,.048f));
            var end=q+h*y.R(.112f,.408f)+Y*y.R(-.033f,.091f)+v*y.R(-.169f,.061f);
            var side=v*y.R(.016f,.047f)+Y*y.R(.008f,.027f);
            string ink=k%5==0?"68452d":k%7==0?"854636":k%3==0?"a3874e":"81643e";
            y.Blade(q-side,q+side,end,ink,true,(v+Y).normalized);
            if(k%5==0)y.Blade(q-h*.013f,q+h*.018f,q+Y*y.R(.071f,.191f)+v*.123f,"aa8e5c",true,Y);
        }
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
                y.Box(post+Y*2.691f,P(.166f,.327f,.177f),Acid);
                y.Rod(post+Y*3.01f,post+Y*3.48f-X*s*.319f,.069f,Iron);
            }
            for(int j=0;j<27;j++)y.Box(m+P(0,1.479f,-3.725f+j*.287f),P(.052f,2.87f,.058f),Iron);
            for(int j=0;j<6;j++)y.Box(m+Y*(.18f+.536f*j),P(.095f,.074f,7.665f),Steel);
            y.Wire(m+P(-s*.319f,3.47f,-3.8f),m+P(-s*.319f,3.47f,3.8f),.047f,.02f,Steel);
            y.Box(m+P(0,1.847f,-3.802f),P(.341f,3.772f,.353f),Steel,10);
            y.Box(m+P(0,1.298f,-4.005f),P(.198f,2.561f,.051f),Acid);
            for(int j=0;j<6;j++)y.Box(m+P(0,.246f+.419f*j,-4.031f),P(.2f,.216f,.015f),Black);
        }
        Vector3 back=c+Z*3.824f;
        y.Barrier(back+Y*1.56f,P(7.15f,3.16f,.169f));
        for(int i=0;i<=24;i++)y.Box(back+P(i*.29f-3.48f,1.52f,0),P(.051f,3.09f,.059f),Iron);
        for(int i=0;i<7;i++)y.Box(back+Y*(.149f+i*.473f),P(7.1f,.066f,.107f),Steel);
        y.Box(c+P(0,3.59f,-3.804f),P(7.78f,.412f,.38f),"727364",10);
        y.Box(c+P(0,3.379f,-3.809f),P(7.21f,.171f,.44f),Black,11);
        y.Box(c+P(0,3.258f,-3.809f),P(7.17f,.072f,.46f),Acid);
        FarmPlate(y,c+P(-2.07f,3.609f,-4.034f),0,1.7f,.304f,"CONTAINMENT","b7af96","464b44");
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
            y.Tube(a,a+Y*h,2.659f,2.656f,"96a297",4,26,true);
            for(int j=0;j<7;j++)y.Tube(a+Y*j*h/7,a+Y*(j*h/7+.096f),2.72f,2.72f,Steel,10,26);
            y.Tube(a+Y*h,a+Y*(h+2.06f),2.76f,.372f,Tin,4,24);
            y.Tube(a+Y*(h+2f),a+Y*(h+2.59f),.38f,.32f,Steel,10);
            for(int k=-1;k<2;k+=2)y.Box(a+P(k*.291f,h*.52f,-2.802f),P(.041f,h*1.03f,.049f),Iron);
            for(int j=0;j<34;j++)y.Box(a+P(0,.39f+j*.318f,-2.801f),P(.578f,.036f,.04f),Iron);
        }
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
    }


    static void Truck(Yard y) {
        // Utility box truck. Rear doors open beside the extraction beacon.
        Vector3 o=P(-5.96f,0,-20.4f);
        y.Box(o+Y*.694f,P(6.424f,.421f,2.383f),"252c29",10,true);
        y.Box(o+P(.89f,1.819f,0),P(4.017f,1.972f,2.582f),"555f55",4,true,.473f);
        y.Box(o+P(-1.923f,1.268f,0),P(1.562f,.976f,2.449f),"545f52",10,true);
        y.Box(o+P(-3.141f,1.162f,0),P(1.198f,.696f,2.274f),"626d5f",10,true);
        y.Box(o+P(-1.93f,2.02f,0),P(1.513f,.697f,2.277f),"14252a");
        y.Box(o+P(-1.922f,2.45f,0),P(1.668f,.18f,2.404f),"667061",10);
        for(int s=-1;s<2;s+=2){
            for(int j=-1;j<2;j+=2)y.Box(o+P(-1.91f+j*.728f,2.05f,s*1.139f),P(.118f,.773f,.098f),Steel);
            for(int j=0;j<3;j++){
                Vector3 a=o+P(j==0?-2.52f:.783f+(j-1)*1.362f,.514f,1.046f*s);
                y.Tube(a,a+Z*.385f*s,.552f,.554f,"1c201e",11,22);
                y.Tube(a+Z*.375f*s,a+Z*.422f*s,.354f,.343f,Steel,10,16);
                y.Tube(a+Z*.417f*s,a+Z*.467f*s,.183f,.16f,Black,-1,12);
                for(int k=0;k<8;k++){
                    Vector3 hub=a+Quaternion.Euler(0,0,k*45)*X*.231f;
                    y.Tube(hub+Z*.424f*s,hub+Z*.449f*s,.032f,.033f,Rim,-1,6);
                }
            }
            for(int j=0;j<6;j++)y.Box(o+P(-1.074f+j*.781f,1.852f,s*1.313f),P(.052f,1.927f,.061f),Steel);
            y.Box(o+P(2.937f,1.778f,s*1.081f),P(.116f,2.106f,.252f),Steel,10);
            y.Box(o+P(3.068f,1.146f,s*1.084f),P(.214f,.24f,.196f),Red,rough:1.1f);
            y.Halo(o+P(3.216f,1.146f,s*1.084f),.947f,"f53218",.81f);
            y.Box(o+P(3.61f,1.766f,s*1.403f),P(1.394f,1.732f,.099f),"69745f",10,true,yaw:s*-21);
            y.Box(o+P(3.63f,1.064f,s*1.403f),P(1.402f,.079f,.116f),Acid,yaw:s*-21);
        }
        y.Box(o+P(3,1.801f,0),P(.132f,1.869f,1.904f),"222827",11);
        y.Box(o+P(3.436f,.841f,0),P(.793f,.154f,2.569f),Iron,10,true);
        y.Box(o+P(3.042f,2.762f,0),P(.201f,.086f,1.202f),Mint,rough:1.1f);
        y.Halo(o+P(3.191f,2.787f,0),1.259f,Mint,.328f);
        FarmPlate(y,o+P(3.186f,2.19f,0),-90,1.436f,.276f,"EXTRACTION","b3c8ad","3f5248");
        Label(y.root,"RECOVERY  09",o+P(.93f,1.928f,1.365f),.229f,"897f69",true,yaw:180);
        y.Box(o+P(3.714f,1.281f,0),P(.382f,.529f,.418f),"424d48",10);
        y.Box(o+P(3.918f,1.333f,0),P(.046f,.164f,.163f),Mint,rough:1.1f);
    }
    static void Perimeter(Yard y){
        Vector3[] sides={P(-24.95f,0,-24),P(24.95f,0,-24),P(24.95f,0,28),P(-24.95f,0,28)};
        for(int i=0;i<4;i++){
            var a=sides[i];var b=sides[(i+1)%4];
            y.Barrier((a+b)*.5f+Y*1.88f,P(.221f,4.1f,Vector3.Distance(a,b)),Quaternion.LookRotation(b-a));
            for(int j=0;j<19;j++){
                var l=Vector3.Lerp(a,b,j/19f);var h=Vector3.Lerp(a,b,(j+1)/19f);
                y.Box(l+Y*.93f,P(.178f,1.912f,.156f),Creosote,13,yaw:y.R(-8,8));
                for(int k=0;k<3;k++)y.Rod(l+Y*(.32f+.565f*k),h+Y*(.32f+.565f*k),.087f,Wood,2,depth:.158f);
                if(j%4==0)y.Rod(l+Y*.39f,h+Y*1.409f,.057f,Wood,2,depth:.132f);
                y.Wire(l+Y*1.821f,h+Y*1.821f,.053f,.016f,Steel,3);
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
        for(int i=0;i<37;i++){
            var dir=Quaternion.Euler(0,i*137.508f,0)*Z;
            var p=dir*(y.R(28.8f,44.3f)/Mathf.Max(Mathf.Abs(dir.x),Mathf.Abs(dir.z)));
            float h=y.R(5.46f,13.41f);
            Vector3 v=p+Y*h+X*y.R(-1.83f,.627f)+Z*y.R(-1.08f,1.19f);
            y.Tube(p-Y*.467f,v,.157f,.039f,"514e41",9,5);
            for(int k=0;k<6;k++){
                var a=Vector3.Lerp(p,v,y.R(.26f,.87f));
                var b=a+Quaternion.Euler(0,k*141,0)*X*y.R(.74f,3.119f)+Y*y.R(1.591f,3.157f);
                y.Rod(a,b,.122f,"392f26");
                y.Rod(b,b+P(y.R(-1.24f,1.283f),1.85f,y.R(-1.613f,1.64f)),.044f,"392f26");
            }
        }
        for(int i=0;i<(Quest2?1826:2958);i++) {
            var o=P(y.R(-27,27),-.047f,y.R(-26,28));
            if(Plan.Building(o)!=0||Mathf.Abs(o.x)<3.1f||Mathf.Abs(o.z+1.89f)<2.06f||o.z<-16&&o.x<1&&o.x>-10)continue;
            bool tall=Mathf.Abs(o.x)>21||o.z>25||o.z<-21||Mathf.Abs(o.x)>12&&o.z<-10.1f;
            float h=tall?y.R(.62f,1.726f):y.R(.087f,.56f);
            string color=i%3==0?"8f7953":i%3==1?"767950":"555a3b";
            Vector3 t=o+Y*h+X*h*.119f;
            if(tall){
                var a=t-Y*h*.59f;
                y.Blade(o-X*.026f,o+X*.024f,t+Y*.169f,"827851",true,Y);
                for(int k=0;k<4;k++){
                    var j=Quaternion.Euler(0,k*105+i*7,0)*X;
                    y.Blade(a,a+Y*h*.19f,a+j*.361f+Y*h*.36f,color,true,Y);a+=Y*h*.105f;
                }
                y.Blade(t-X*.043f,t+X*.045f,t+Y*.296f+X*.047f,"baa26b",true,Y);
            }else for(int k=0;k<5;k++) {
                var a=o+P(y.R(-.168f,.168f),0,y.R(-.191f,.191f));
                Vector3 side=Quaternion.Euler(0,k*69+i*7,0)*X;
                y.Blade(a-side*.026f,a+side*.021f,a+Y*y.R(.56f,1.079f)*h+P(y.R(-.164f,.041f),0,y.R(-.16f,.16f)),color,true,Y);
            }
        }
    }
}
}

