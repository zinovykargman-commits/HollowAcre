using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
public sealed partial class LowWater {
    partial void NorthRooms(){
        yard.Subgroup(12);ChangeLockers();
        yard.Subgroup(13);WashHouse();
        yard.Subgroup(14);SettlingTank();
        yard.Subgroup(15);ClarifierService();
        yard.Subgroup(16);Collector();
        yard.Subgroup(0);
    }
    static Vector4 Section(float height,float x,float z,float depth=0)=>new Vector4(height,x,z,depth);

    void Oilskin(Vector3 hook,Vector3 u,string cloth="a77c3a",bool trim=true){
        var n=Normal(u);
        // Drape from the hook. Narrow reinforced collar, rolled hem and an
        // opening on the breast break up the silhouette behind the glass.
        var profile=new[]{
            Section(-1.057f,.166f,.077f,-.055f),Section(-1.039f,.184f,.091f,-.049f),
            Section(-.957f,.151f,.066f,-.019f),Section(-.827f,.168f,.107f,-.026f),
            Section(-.553f,.132f,.084f,-.011f),Section(-.391f,.161f,.093f),
            Section(-.268f,.164f,.104f),Section(-.165f,.208f,.098f),
            Section(-.091f,.172f,.077f),Section(-.044f,.056f,.036f),Section(-.031f,.012f,.009f)
        };
        yard.Loft(hook,Frame(u),profile,cloth,Wall,10,.847f,.013f,.724f,1.553f);
        foreach(int s in new[]{-1,1}){
            var top=hook+u*(s*.151f)-Y*.134f;
            var sleeve=new[]{top-Y*.029f,top-Y*.163f+u*(s*.042f)+n*.028f,
                top-Y*.378f+u*(s*.058f)+n*.044f,top-Y*(s>0?.518f:.477f)+u*(s*.04f)+n*.099f,
                top-Y*(s>0?.649f:.566f)+u*(s*.027f)+n*.124f};
            yard.Hose(sleeve,.077f,cloth,8,Wall,.61f,.691f);
            Ferrule(sleeve[4],(sleeve[4]-sleeve[3]).normalized,.043f,.057f,"514933",8);
            if(trim)Ferrule(sleeve[3],(sleeve[4]-sleeve[2]).normalized,.051f,.068f,"baae76",8);
            var lapel=hook-Y*.097f+u*(s*.107f);
            yard.Blade(lapel+n*.071f,lapel-u*(s*.066f)+n*.071f+Y*.042f,hook-Y*.349f+n*.119f,"594c35",true,n);
        }
        var seam=hook+n*.103f;
        yard.Rod(seam-Y*.304f,seam-Y*.773f,.015f,"5f503a");
        if(trim)yard.Hoop(hook-Y*.751f+n*.024f,u*.162f,n*.097f,.02f,"baac71",13,4);
    }
    void HardHat(Vector3 basePt,Vector3 u,string shell="c59540"){
        var q=Frame(u);
        var profile=new[]{
            Section(.001f,.145f,.179f,-.027f),Section(.014f,.152f,.181f,-.027f),Section(.022f,.142f,.178f,-.027f),
            Section(.024f,.121f,.149f),Section(.096f,.108f,.13f),Section(.148f,.072f,.081f),Section(.163f,.032f,.037f),
            Section(.161f,.002f,.003f)};
        yard.Loft(basePt,q,profile,shell,0,13,.88f,0,.332f,1.175f);
        var n=Normal(u);
        yard.Bend(basePt+n*.104f+Y*.106f,basePt+Y*.243f,basePt-n*.143f+Y*.049f,.017f,shell,6,5);
        yard.BoxQ(basePt+Y*.082f+n*.141f,P(.069f,.046f,.024f),q,Midnight,Wall);
    }
    void Locker(Vector3 p,Vector3 u,int variation,bool open=false){
        var n=Normal(u);
        var q=Frame(u);
        var tint=variation%3==0?"788579":variation%3==1?"829180":"65796f";
        Vector3 center=p+Y*1.133f;
        yard.BoxQ(center-n*.369f,P(.596f,1.924f,.637f),q,tint,Wall,true,.619f,.625f);
        if(open){
            // Open-front shell with a recessed backing. A real leaf swings
            // into the aisle and old belongings remain visible inside.
            yard.BoxQ(center-n*.014f,P(.542f,1.805f,.106f),q,"2b332e",Wall);
            var hook=center+Y*.637f+n*.073f;
            yard.Tube(hook-n*.029f,hook+n*.114f,.017f,.019f,Bare,Wall,7);
            yard.BoxQ(center+Y*.731f+n*.072f,P(.536f,.042f,.186f),q,Slate,Wall);
            if(variation%2==1)Oilskin(hook+n*.056f,u,variation==3?"ae7435":"537272",variation==3);
            else HardHat(center-Y*.816f+n*.116f,u);
        }
        var swing=open?Quaternion.AngleAxis(67,Y)*u:u;
        var leaf=center-u*.289f+swing*.287f+n*(open?.114f:-.013f);
        var face=Normal(swing);
        var rot=Frame(swing);
        yard.BoxQ(leaf,P(.564f,1.874f,.048f),rot,tint,Wall,open,.781f,.519f);
        yard.Press(leaf+face*.024f,swing*.517f,Y*1.808f,.019f,.014f,tint,"9b9f8c");
        for(int j=0;j<4;j++){
            var a=leaf+face*.043f+Y*(.683f+.047f*j);
            yard.BoxQ(a,P(.276f,.023f,.014f),rot,"3c4439",Wall);
            yard.BoxQ(a+Y*.012f,P(.292f,.012f,.037f),rot,"8b9280",Wall);
        }
        var latch=leaf+face*.064f+swing*.201f;
        yard.BoxQ(latch,P(.082f,.293f,.061f),rot,"424b43",Wall);
        yard.BoxQ(latch+Y*.033f+face*.033f,P(.043f,.156f,.039f),rot,"b49667",Wall);
        var plate=leaf+Y*.519f+face*.053f;
        yard.BoxQ(plate,P(.179f,.064f,.016f),rot,Midnight,Wall);
        yard.BoxQ(plate+face*.011f,P(.147f,.037f,.009f),rot,variation%2==1?"a8916a":"989a82",Wall);
        if(variation==3){
            var tag=latch-Y*.195f+face*.057f;
            yard.Wire(latch+face*.061f-Y*.037f,tag+Y*.066f,.023f,.011f,Tar,4);
            yard.GaugeStamp(Gauge.Voss,tag,swing*.144f,Y*.089f,.131f);
        }
    }
    void Seat(Vector3 p,Vector3 u,float length){
        var n=Normal(u);
        var q=Frame(u);
        for(int j=-1;j<=1;j++)yard.BoxQ(p+Y*.475f+n*(.153f*j),P(length,.067f,.138f),q,j==0?"976a40":"805735",0);
        yard.Barrier(p+Y*.252f,P(length,.501f,.473f),q,"Bench");
        for(int j=-1;j<2;j+=2){
            var a=p+u*(j*(length*.5f-.149f));
            yard.BoxQ(a+Y*.398f,P(.119f,.096f,.401f),q,Slate,Wall);
            for(int k=-1;k<2;k+=2){
                var foot=a+n*.164f*k;
                Ferrule(foot+Y*.208f,Y,.416f,.037f,Ferro,7);
                Ferrule(foot+Y*.027f,Y,.055f,.082f,Oxide,7);
                Ferrule(foot+Y*.511f,Y,.012f,.016f,Bare,6);
            }
        }
    }
    void ChangeLockers(){
        var sign=P(-14.05f,3.646f,11.772f);
        yard.Subgroup(47);Plaque(Gauge.Change,sign,X,1.931f,.502f,.096f);
        yard.Subgroup(12);
        var west=X*-20.946f+Z*16.754f;
        for(int j=-3;j<=3;j++)Locker(west+Z*(j*.622f),Z,j+3,j==0||j==3);
        yard.Box(west-X*.367f+Y*.123f,P(.744f,.243f,4.429f),"56574b",Wall,true);
        var east=P(-9.191f,0,15.162f);
        for(int j=0;j<5;j++)Locker(east+Z*((2-j)*.618f),-Z,j+4,j==3);
        yard.Box(east+X*.347f+Y*.111f,P(.754f,.226f,3.117f),"56574b",Wall,true);
        var bench=P(-18.686f,0,16.922f);
        Seat(bench,Z,3.813f);
        HardHat(bench+Y*.511f-Z*1.311f,Z);
        // One locker was dragged out of the bank and toppled. The position
        // leaves the worker's sitting pose and two separate rescue paths open.
        var fallen=P(-16.631f,.446f,18.935f);
        var q=Quaternion.Euler(0,-19,0);
        yard.BoxQ(fallen,P(.781f,.89f,2.112f),q,"6c8078",Wall,true,.751f,.519f);
        var cover=fallen+Y*.457f;
        yard.Press(cover,(q*X)*.727f,(q*Z)*1.999f,.02f,.023f,"8d9481","b6ac8b");
        for(int j=0;j<5;j++)yard.BoxQ(cover+(q*Z)*(.641f+.054f*j)+Y*.026f,P(.324f,.009f,.031f),q,"474b40",Wall);
        yard.BoxQ(cover+(q*X)*.277f+Y*.051f,P(.088f,.058f,.229f),q,Ferro,Wall);
        Seat(P(-11.303f,0,15.759f),-Z,2.047f);
        var pole=P(-11.303f,0,16.914f);
        Ferrule(pole+Y*.956f,Y,1.892f,.044f,Ferro,7);
        Ferrule(pole+Y*.088f,Y,.177f,.165f,Oxide,10);
        var hanger=pole+Y*1.724f;
        Run(hanger-X*.312f,hanger+X*.309f,.031f,Bare,false,7);
        Oilskin(hanger-X*.191f-Z*.042f,X,"877342");
        Trough(P(-21.8f,0,20.862f),P(-8.19f,0,20.862f),.366f);
    }

    void Tilework(Vector3 lower,Vector3 u,float w,float h){
        var n=Normal(u);
        var panel=lower+Y*h*.5f;
        yard.Plane(panel,Y*h,u*w,"9faaa1",Wall,.47f,.338f);
        int xCount=RoundToInt(w/.328f),yCount=RoundToInt(h/.271f);
        for(int j=0;j<=xCount;j++){
            var joint=panel+n*.003f+u*((j/(float)xCount-.5f)*w);
            yard.Plane(joint,Y*h,u*.012f,"54574d",Wall,.56f,.566f);
        }
        for(int k=1;k<=yCount;k++){
            var stripe=lower+n*.003f+Y*(h*k/yCount);
            yard.Plane(stripe,Y*.011f,u*w,"5c6559",Wall,.56f,.557f);
        }
        yard.BoxQ(lower+Y*(h-.119f),P(w,.169f,.051f),Frame(u),"637d72",Wall);
    }
    void WashHouse(){
        var panel=P(-17.896f,0,24.577f);
        Tilework(panel,X,7.788f,2.694f);
        yard.Box(panel+Y*1.335f+Z*.132f,P(7.829f,2.698f,.228f),"65776e",Wall,true);
        for(int j=0;j<3;j++){
            var station=panel+X*((j-1)*2.038f)-Z*.144f;
            var pipe=station+Y*2.224f;
            Run(station+Y*.911f,pipe,.027f,"958856",false,7);
            Sweep(pipe,Y,-Z,.173f,.027f,"958856",7);
            Run(pipe-Z*.166f,pipe-Z*.381f,.031f,"958856",false,7);
            var faucet=pipe-Z*.367f;
            yard.Tube(faucet,faucet-Y*.11f-Z*.159f,.052f,.123f,"949483",Wall,11,false,.313f);
            var tap=station+Y*1.109f;
            Ferrule(tap,X,.491f,.046f,Bare,8);
            for(int k=-1;k<2;k+=2){
                var nozzle=tap+X*(k*.193f);
                Ferrule(nozzle,Z,.176f,.042f,Bare,8);
                Wheel(nozzle-Z*.083f,X,Y,.076f,k==1?"597375":"9a5139",3);
            }
            var side=station+X*1.024f;
            if(j==2)continue;
            var bay=side-Z*.953f+Y*1.223f;
            yard.Box(bay,P(.109f,2.368f,2.329f),"8a9076",Wall,true);
            yard.Box(bay-Z*1.183f,P(.127f,2.421f,.139f),Ferro,Wall);
        }
        var vanity=P(-11.779f,.91f,24.239f);
        yard.Box(vanity-Y*.382f,P(3.671f,.896f,.896f),"57665b",Wall,true);
        yard.Box(vanity+Y*.078f,P(3.763f,.181f,1.014f),"c0b593",Wall);
        var wall=vanity+Z*.421f+Y*.905f;
        yard.Box(wall,P(3.7f,1.316f,.119f),Ferro,Wall);
        yard.Press(wall-Z*.061f,X*3.58f,Y*1.196f,.019f,.026f,"83958a","bcb8a2",0,.957f,.236f);
        var light=wall-Z*.063f+Y*.717f;
        yard.Box(light,P(2.789f,.136f,.161f),"444b42",Wall);
        yard.Box(light-Z*.061f-Y*.049f,P(2.387f,.054f,.109f),"a7af87",-1,false,.43f,1.1f);
        for(int j=-1;j<=1;j++){
            var basin=vanity+X*(j*1.226f)+Y*.177f-Z*.048f;
            Ferrule(basin,Y,.029f,.326f,Midnight,19);
            yard.Hoop(basin+Y*.019f,X*.321f,Z*.321f,.031f,"aca184",18,6);
            var bent=basin+Z*.343f;
            yard.Hose(new[]{bent,bent+Y*.224f,bent-Z*.064f+Y*.274f,bent-Z*.183f+Y*.273f,bent-Z*.237f+Y*.198f},.025f,Bare,7,Wall,.245f);
            for(int s=-1;s<2;s+=2)Ferrule(bent+X*(.133f*s)+Y*.041f,Y,.104f,.039f,Bare,7);
        }
        var kit=P(-8.535f,1.581f,22.889f);
        yard.Box(kit+X*.167f,P(.322f,.819f,.871f),"a9ad98",Wall);
        yard.Press(kit,-Z*.821f,Y*.781f,.027f,.034f,"bdc1ac","718076");
        Plaque(Gauge.Medical,kit-X*.067f,-Z,.667f,.183f);
        var bar=Z*22.191f-X*17.969f+Y*2.414f;
        Run(bar-X*3.818f,bar+X*3.824f,.037f,Ferro,false,7);
        for(int j=-1;j<2;j+=2)Run(bar+X*j*3.687f,bar+X*j*3.687f+Y*1.619f,.021f,Bare,false,5);
        // A torn shower screen hangs diagonally to the floor. Loose corners
        // bridge adjacent folds so the screen remains an opaque physical sheet.
        Vector3 prev=default,tail=default;
        for(int j=0;j<19;j++){
            float x=-2.367f+.071f*j;
            var top=bar+X*x+Z*(.11f*Sin(j*1.87f))-Y*.068f;
            var end=bar+X*(x*.91f+.096f)+Z*(.154f*Sin(j*1.87f+.32f))-Y*(2.047f+Sin(j*.883f)*.077f);
            if(j>0&&j!=11)yard.Facet(prev,top,end,tail,j%4<2?"848875":"8f9581",0,.917f,.651f,true);
            if(j%3==0)yard.Hoop(top+Y*.059f,Y*.091f,Z*.083f,.012f,Bare,9,4);
            prev=top;tail=end;
        }
        yard.Barrier(bar-X*1.599f-Y*1.173f,P(1.463f,2.226f,.184f));
    }
    void SettlingTank(){
        // A side stream clarifier. Concentric cast bands, the scraper bridge
        // and an offset gearbox make a recognisable silhouette from both doors.
        Vector3 foot=P(18.561f,0,18.962f);
        const float radius=2.519f;
        var lip=foot+Y*1.399f;
        yard.Tube(foot,lip,radius-.206f,radius,"8c8471",Crack,32,false,.632f,.448f);
        Ferrule(foot+Y*.206f,Y,.27f,radius-.084f,"565846",30);
        Ferrule(lip,Y,.187f,radius+.098f,"716550",32);
        Ferrule(lip+Y*.094f,Y,.093f,radius,"8d8d78",32);
        Ferrule(lip+Y*.142f,Y,.023f,radius-.217f,"2b423c",32,.146f);
        yard.Hoop(lip+Y*.134f,X*(radius-.115f),Z*(radius-.115f),.049f,Oxide,31,5,Wall);
        for(int j=0;j<6;j++){
            var z=(j-2.5f)*.815f;
            float reach=Sqrt(Max(.13f,radius*radius-z*z));
            yard.Barrier(foot+Y*.782f+Z*z,P(reach*1.972f,1.564f,.822f));
        }
        for(int k=0;k<16;k++){
            var v=Tooth(1,0,PI*k/8);
            var brace=foot+v*radius;
            var orient=Quaternion.LookRotation(v,Y);
            yard.BoxQ(brace+Y*.797f,P(.187f,1.176f,.131f),orient,"5c6252",Wall);
            Ferrule(brace+Y*1.536f,Y,.064f,.082f,Bare,7);
            if(k==12||k==11)continue;
            var post=lip+v*(radius-.049f);
            Run(post+Y*.064f,post+Y*1.039f,.036f,Ferro,false,7);
            Ferrule(post+Y*.207f,Y,.173f,.063f,Oxide,7);
        }
        for(int k=0;k<2;k++){
            float y=.532f+.482f*k;
            yard.Hoop(lip+Y*y,X*(radius-.047f),Z*(radius-.047f),.041f,k==1?Ochre:Ferro,30,6,Wall,-67.5f,292.5f);
        }
        var deck=lip+Y*.324f;
        yard.Box(deck,P(1.046f,.163f,5.603f),"726a55",Grate);
        for(int j=-1;j<2;j+=2){
            var rim=deck+X*(j*.453f);
            yard.Box(rim-Y*.087f,P(.123f,.161f,5.631f),Ferro,Wall);
            Guard(rim+Y*.067f-Z*2.47f,rim+Y*.067f+Z*2.474f,.838f,4,false);
        }
        var pedestal=deck+Y*.423f;
        Ferrule(pedestal,Y,.861f,.401f,IntakePaint,14);
        Ferrule(pedestal+Y*.454f,Y,.113f,.437f,Ferro,15);
        var motor=pedestal+Y*.871f;
        Ferrule(motor,Y,.734f,.328f,"617566",13);
        for(int k=0;k<9;k++){
            var v=Tooth(.341f,0,PI*2*k/9);
            yard.BoxQ(motor+v,P(.046f,.582f,.11f),Quaternion.LookRotation(v,Y),"788675",Wall);
        }
        Ferrule(motor+Y*.376f,Y,.079f,.397f,"708474",12);
        var gear=pedestal-X*.346f;
        Wheelcase(gear,-Z,.301f);
        var line=foot-X*1.263f-Y*.011f-Z*2.314f;
        Ladder(line,X,1.986f);
        yard.Box(line+P(-.234f,.789f,.111f),P(.831f,1.554f,.327f),"7c7662",Wall,true);
        var plate=foot-Z*2.558f+Y*.797f;
        Plaque(Gauge.Automatic,plate,X,.641f,.443f,.086f);
        var channel=lip+P(1.471f,-.411f,1.862f);
        // The sludge riser leaves a walkable service passage behind the tank.
        var bottom=channel+Z*.823f;
        var crown=bottom+Y*2.238f;
        Run(channel,bottom-Z*.31f,.152f,Oxide,true,10);
        Sweep(bottom,Z,Y,.311f,.152f,Oxide,10);
        Run(bottom+Y*.31f,crown-Y*.31f,.152f,Oxide,true,10);
        Collar(bottom+Y*.758f,Y,.164f,Bare,6);
        Sweep(crown,Y,Z,.311f,.152f,Oxide,10);
        Run(crown+Z*.31f,crown+Z*3.283f,.152f,Oxide,false,10);
        Ferrule(crown+Z*3.136f,Z,.119f,.237f,Ferro,10);
    }
    void ClarifierService(){
        yard.Subgroup(48);
        Plaque(Gauge.Clarifier,P(14,3.719f,11.777f),X,2.149f,.566f,.096f);
        yard.Subgroup(15);
        var pier=P(9.356f,0,15.182f);
        yard.Box(pier+Y*.236f,P(1.763f,.471f,4.541f),"8b8877",Crack,true);
        for(int k=-1;k<=1;k++){
            var source=pier+Z*(1.486f*k)+Y*.468f;
            Run(source,source+Y*4.612f,.326f,k==0?"a0804b":"486563",true,13);
            Ferrule(source+Y*.129f,Y,.263f,.487f,Ferro,12);
            Collar(source+Y*1.146f,Y,.342f,Bare,6);
            Collar(source+Y*3.829f,Y,.361f,Oxide);
            var valve=source+Y*1.813f;
            Ferrule(valve+X*.392f,X,.281f,.148f,Crown,11);
            Wheel(valve+X*.604f,Z,Y,.252f,k==1?"a8523b":"85866a");
        }
        yard.Subgroup(33);
        var table=P(11.337f,0,22.887f);
        yard.Box(table+Y*.476f,P(3.419f,.951f,1.181f),"666752",Wall,true,.41f,.58f);
        yard.Box(table+Y*.976f,P(3.571f,.104f,1.343f),Bare,Wall);
        var nose=table+P(0,1.028f,.17f);
        var frame=Quaternion.Euler(-13,0,0);
        yard.BoxQ(nose+Y*.294f,P(3.168f,.707f,.424f),frame,"4a5853",Wall);
        for(int j=-2;j<=2;j++){
            var at=nose+P(.531f*j,.416f,-.289f);
            GaugeCase(at,X,.163f,j%2!=0,.294f+.131f*j);
            var p=at-Y*.279f;
            Ferrule(p,Z,.159f,.048f,Crown,7);
            yard.Box(p-Z*.092f,P(.083f,.049f,.131f),j==1?Rust:Ivory,Wall);
        }
        var handset=table+P(1.309f,1.117f,-.414f);
        yard.Box(handset,P(.482f,.148f,.346f),Midnight,Wall);
        yard.Hose(new[]{handset-X*.163f+Y*.124f,handset-X*.144f+Y*.169f,handset+X*.129f+Y*.169f,handset+X*.144f+Y*.123f},
            .047f,"40473f",7,Wall);
        var id=table+P(-.196f,1.032f,-.341f);
        yard.GaugeStamp(Gauge.Hale,id,X*.232f,Z*.147f,.091f);
        var point=P(16.482f,.831f,24.189f);
        yard.Box(point,P(2.168f,1.662f,.974f),Moss,Sheet,true);
        yard.Box(point+Y*.871f,P(2.231f,.09f,1.081f),Bare,Wall);
        for(int k=0;k<3;k++)Run(point+Y*.842f+X*(.41f*(k-1)),point+Y*4.286f+X*(.41f*(k-1)),.119f,Oxide,false,8);
        Trough(P(15.491f,0,12.043f),P(15.491f,0,24.819f),.459f);
    }
    void Collector(){
        // A barred trunk sewer and the rake bridge above it. A gate torn free
        // of its hinges points towards the damaged grille over the return path.
        var grate=P(-3.591f,2.062f,24.368f);
        const float r=2.071f;
        Ferrule(grate+Z*.193f,Z,.464f,r+.369f,"726655",31);
        Ferrule(grate-Z*.107f,Z,.234f,r+.142f,"40473e",30);
        Ferrule(grate-Z*.249f,Z,.119f,r,"121e1e",32);
        yard.Hoop(grate-Z*.319f,X*(r+.039f),Y*(r+.039f),.109f,"7b694e",32,7,Wall);
        for(int j=-7;j<=7;j++){
            float x=j*.251f;
            float h=Sqrt(r*r-x*x);
            var picket=grate+X*x-Z*.336f;
            if(j>=1&&j<=4){
                Run(picket+Y*h,picket+Y*.219f,.043f,Bare,false,7);
                var bent=picket+Y*.219f;
                yard.Hose(new[]{bent,bent-Y*.217f-Z*.081f,bent-Y*.361f-Z*.448f,bent-Y*.491f-Z*.61f+X*.136f},.044f,Oxide,7,0);
                Run(picket-Y*h,picket-Y*1.431f,.043f,Ferro,false,7);
                continue;
            }
            Run(picket+Y*h,picket-Y*h,.046f,Ferro,false,7);
            if(j%3==0){
                var shear=picket+Y*(h-.18f);
                yard.Box(shear,P(.146f,.246f,.173f),Oxide,Wall);
            }
        }
        yard.Box(grate+Y*.928f-Z*.369f,P(3.77f,.144f,.091f),Bare,Wall);
        yard.Barrier(Flat(grate)+Y*1.912f-Z*.118f,P(4.693f,3.823f,.841f));
        var beam=grate-Z*.317f+Y*2.481f;
        yard.Box(beam,P(6.292f,.263f,.917f),Ferro,Grate);
        Guard(beam+Y*.121f-X*3.03f-Z*.412f,beam+Y*.121f+X*3.029f-Z*.412f,.862f,4,false);
        Ladder(P(-6.531f,0,24.506f),X,4.673f);
        var rack=P(5.861f,0,22.807f);
        yard.Box(rack+Y*.377f,P(2.727f,.754f,2.132f),"706956",Wall,true);
        var gate=rack+Y*2.291f;
        yard.Box(gate,P(2.187f,3.541f,.227f),Ferro,Sheet,true);
        for(int k=-1;k<2;k+=2){
            var profile=gate+X*(k*.966f);
            yard.Box(profile,P(.238f,3.726f,.517f),Bare,Wall);
            var jack=profile+Y*1.167f-Z*.346f;
            Ferrule(jack,Y,1.416f,.162f,Crown,9);
            Ferrule(jack-Y*1.301f,Y,1.196f,.083f,Ferro,7);
            Run(jack+Y*.688f,jack+Y*2.359f,.066f,Bare,false,7);
        }
        Ferrule(gate-Y*.499f-Z*.266f,Z,.429f,.13f,Crown,9);
        Wheel(gate-Y*.499f-Z*.569f,X,Y,.429f,"a76437");
        Plaque(Gauge.Return,gate+Y*.629f-Z*.161f,X,1.421f,.748f,.076f);
        var cross=P(.617f,3.963f,18.302f);
        for(int j=-1;j<=1;j++){
            var pipe=cross+Z*(j*.451f);
            Run(pipe-X*8.481f,pipe+X*7.247f,j==0?.231f:.146f,j==0?"7f5841":"5d6860",false,11);
            for(int k=-1;k<2;k+=2)Collar(pipe+X*(k*4.263f),X,j==0?.232f:.154f,Bare);
        }
        for(int s=-1;s<2;s+=2){
            var cradle=cross+X*(2.693f*s)-Y*.233f;
            yard.Box(cradle,P(.167f,.127f,1.591f),Ferro,Wall);
            for(int k=-1;k<2;k+=2){
                var rod=cradle+Z*(k*.693f);
                Run(rod,rod+Y*2.133f,.027f,Bare,false,5);
            }
        }
        Trough(P(-6.939f,0,22.47f),P(7.814f,0,22.47f),.588f);
    }
}
}
