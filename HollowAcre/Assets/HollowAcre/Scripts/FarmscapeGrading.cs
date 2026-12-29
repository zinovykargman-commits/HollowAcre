using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void GradingTable(Yard y){
        const string steel="93896f",gray="777762",dark="47483b",belt="474336";
        Vector3 o=P(18.855f,0,-8.283f);
        Vector3 A(float x,float h,float d)=>o+P(x,h,d);
        y.Barrier(o+Y*.424f,P(3.172f,.852f,.762f));
        y.Box(A(0,.877f,0),P(3.256f,.072f,.816f),"8c7857",13,scale:.594f);
        y.Box(A(0,.817f,.371f),P(3.263f,.106f,.047f),steel,0);
        // Rolling egg inspection table. Swaged legs, low rack and narrow
        // guarded conveyor survive as one piece of farm equipment.
        for(int s=-1;s<=1;s+=2) {
            var carrier=A(1.449f*s,.431f,0);
            for(int j=-1;j<2;j+=2){
                var foot=carrier+Z*.317f*j;
                y.Box(foot,P(.109f,.832f,.097f),gray,0);
                y.Box(foot-Y*.348f,P(.143f,.131f,.139f),dark,0);
            }
            y.Box(carrier-Y*.204f,P(.072f,.089f,.713f),steel,0);
            y.Box(carrier+Y*.334f,P(.103f,.132f,.729f),steel,0);
        }
        y.Box(A(0,.286f,0),P(2.858f,.059f,.674f),gray,4);
        y.Box(A(0,.285f,.337f),P(2.846f,.069f,.024f),steel,0);
        for(int j=0;j<2;j++){
            var crate=A(.737f-j*.836f,.317f,-.014f);
            y.Box(crate+Y*.192f,P(.77f,.381f,.547f),j==0?"b49a6f":"9e835b",1);
            y.Box(crate+Y*.375f,P(.784f,.056f,.558f),j==0?"998459":"a68c63",1);
            if(j==0)y.Stamp(Print.EggCase,crate+P(.068f,.186f,.276f),-X*.389f,Y*.189f,"c8bf9e",.042f);
            else{
                y.Plane(crate+P(.231f,.174f,.276f),X*.047f,Y*.331f,"61563f",1);
                y.Plane(crate+P(.143f,.17f,.276f),X*.098f,Y*.074f,"847458",1);
                y.Plane(crate+P(-.007f,.341f,.285f),X*.151f,Y*.031f,"433a29",1);
            }
            y.Plane(crate+P(-.259f,.172f,.277f),X*.06f,Y*.317f,"70644d",1);
        }
        var tray=A(-1.172f,.922f,.012f);
        Carton(y,tray,Quaternion.AngleAxis(11,Y),true);
        Carton(y,A(-.521f,.923f,-.019f),Quaternion.AngleAxis(-4,Y),false);
        // Small candling station. Its inspection aperture faces up and the
        // unpowered belt terminates before the technician's log sheet.
        var lamp=A(.188f,.918f,.006f);
        Vector4 Shell(float h,float x,float z)=>new Vector4(h,x,z,0);
        y.Loft(lamp,Quaternion.identity,new[]{
            Shell(.017f,.203f,.245f),Shell(.039f,.221f,.265f),Shell(.147f,.219f,.262f),
            Shell(.181f,.211f,.251f),Shell(.199f,.191f,.232f),Shell(.202f,.01f,.01f)
        },"646d5a",3,16,.286f,0,.493f,1.541f);
        for(int s=-1;s<=1;s+=2)for(int d=-1;d<=1;d+=2)
            y.Tube(lamp+P(.167f*s,-.005f,.203f*d),lamp+P(.167f*s,.044f,.203f*d),.031f,.028f,belt,0,6);
        Casting(y,lamp,Y,dark,0,13,.191f,.139f,.213f,.134f,.239f,.086f,.268f,.065f,.286f,.084f,.292f,.078f,.293f,.054f,.261f,.052f);
        y.Tube(lamp+Y*.266f,lamp+Y*.273f,.054f,.054f,"ce9454",-1,12,false,1.08f);
        y.Halo(lamp+Y*.313f,.284f,"be844d",.095f);
        for(int k=0;k<4;k++)y.Plane(lamp+P(.084f,.066f+.019f*k,.264f),X*.109f,Y*.008f,belt);
        y.Tube(lamp+P(-.081f,.095f,.256f),lamp+P(-.081f,.095f,.268f),.049f,.047f,"968664",0,12);
        y.Tube(lamp+P(-.081f,.095f,.269f),lamp+P(-.081f,.095f,.302f),.032f,.03f,"3c382e",0,9);
        y.Rod(lamp+P(-.082f,.104f,.303f),lamp+P(-.093f,.119f,.304f),.004f,"b39061");
        y.Wire(lamp+P(-.074f,.031f,-.224f),A(.417f,.999f,-.516f),.066f,.009f,"2f2c28",8);
        y.Wire(lamp-X*.224f+Y*.038f,A(-.673f,.971f,-.504f),.023f,.018f,"342f27",8);
        var rake=Quaternion.AngleAxis(-11,X);
        var back=A(.918f,1.153f,-.289f);
        Documents(y,back,-X,rake*Y,Print.Flock,.341f);
        y.Box(A(.918f,1.147f,-.421f),P(.361f,.471f,.137f),"655442",2);
        y.Rod(A(.919f,1.331f,-.527f),back+Y*.221f,.043f,"544939",0);
        var source=A(.799f,1.614f,.146f);
        y.Hose(new[]{A(1.407f,.93f,-.241f),A(1.408f,1.325f,-.241f),A(1.345f,1.478f,-.16f),
            A(1.026f,1.768f,.051f),A(.829f,1.761f,.145f),A(.775f,1.752f,.187f)},.021f,dark,7,0);
        y.Tube(A(1.406f,.912f,-.239f),A(1.406f,.967f,-.239f),.093f,.071f,dark,0,10);
        var normal=P(-.184f,.91f,.335f).normalized;
        Casting(y,source,normal,"8d5a39",0,14,
            -.004f,.178f,.015f,.175f,.043f,.157f,.096f,.128f,.133f,.093f,.149f,.061f,.151f,.039f);
        y.Tube(source+normal*.142f,source+normal*.178f,.046f,.043f,dark,0,9);
        y.Tube(source-normal*.013f,source+normal*.01f,.135f,.144f,"e9c187",-1,12,false,1.075f);
        y.Halo(source-normal*.071f,.54f,"e9c187",.132f);
        // Paperwork, a grease pencil from the clip, and a half-used roll.
        var roll=A(1.256f,.913f,.034f);
        Casting(y,roll,Y,"bca577",1,11,0,.094f,.061f,.094f,.064f,.056f,0,.055f);
        var page=A(.899f,.916f,.163f);
        var q=Quaternion.AngleAxis(-24,Y);
        y.Plane(page,q*X*.304f,q*(-Z*.192f),"b9ad91",1);
        for(int t=0;t<4;t++)y.Plane(page+q*Z*(.054f-.028f*t)+Y*.002f,q*X*(t==2?.139f:.218f),q*(-Z*.006f),t==0?"6f3225":"776b56");
        var pencil=page+P(.148f,.006f,-.062f);
        y.Tube(pencil,pencil+P(-.139f,0,.082f),.006f,.006f,"994e2d",0,6);
        y.Tube(pencil+P(-.139f,0,.082f),pencil+P(-.151f,0,.089f),.006f,.001f,"ad9769",0,6);
        y.Box(A(.596f,1.163f,-.501f),P(.123f,.184f,.086f),dark,3);
        y.Box(A(.597f,1.169f,-.452f),P(.105f,.157f,.022f),steel,0);
        y.Hose(new[]{A(1.407f,.935f,-.257f),A(1.35f,.92f,-.319f),A(1.113f,.926f,-.387f),
            A(.807f,.956f,-.441f),A(.598f,1.057f,-.441f),A(.598f,1.158f,-.431f)},.011f,belt,4);
        // Broken shells are ordinary chicken-sized fragments, distinct from
        // the anomalous eggs. Sparse scatter crosses the aisle, not the desk.
        for(int k=0;k<16;k++){
            var a=A(-.952f+.581f*Mathf.Cos(k*1.784f),.011f,.94f+.249f*Mathf.Sin(k*2.431f));
            Vector3 d=Quaternion.AngleAxis(129*k,Y)*Z;
            y.Blade(a,a+d*.042f,a+Vector3.Cross(Y,d)*.034f+Y*.019f,k%3==1?"b98e60":"c4b698",true,Y);
        }
    }

    static void Carton(Yard y,Vector3 p,Quaternion q,bool ajar){
        Vector3 A(float x,float h,float z)=>p+q*P(x,h,z);
        y.BoxQ(A(0,.024f,0),P(.498f,.045f,.347f),q,"928463",1);
        for(int s=-1;s<=1;s+=2){
            y.BoxQ(A(.242f*s,.054f,0),P(.021f,.069f,.344f),q,"b4a078",1);
            y.BoxQ(A(0,.057f,.168f*s),P(.489f,.074f,.013f),q,"ab9366",1);
        }
        // Paper pulp cups with rounded separator peaks.
        for(int x=0;x<5;x++)for(int j=0;j<3;j++){
            var c=A(.092f*(x-2),.048f,(j-1)*.101f);
            y.Tube(c-Y*.004f,c+Y*.016f,.024f,.039f,"776145",0,6,false,.83f,capped:false);
            if(ajar&&(x==2&&j==1||j==2&&x<2||j==0&&x==4)){
                var s=q*X;
                var egg=c+Y*.011f;
                var roll=Quaternion.AngleAxis(x*9-13,s);
                var u=roll*Y;
                Casting(y,egg,u,"dcc197",0,7,.001f,.013f,.009f,.021f,.017f,.026f,.029f,.029f,.031f,.026f,.012f,.012f);
                for(int n=0;n<7;n++){
                    var a=Quaternion.AngleAxis(n*(360f/7),u)*s;
                    var b=Quaternion.AngleAxis((n+1)*(360f/7),u)*s;
                    y.Blade(egg+u*.029f+a*.029f,egg+u*.029f+b*.029f,
                        egg+u*(n%2==1?.034f:.043f)+(a+b)*.013f,"d3b88d",true,a);
                }
            }
            if(j<2&&x<4)y.Tube(c+q*P(.046f,-.011f,.049f),c+q*P(.046f,.061f,.049f),.034f,.017f,"baa881",1,5);
        }
        if(ajar){
            var lid=q*Quaternion.AngleAxis(68,X);
            var m=A(0,.083f,-.16f)+lid*(-Z*.172f);
            y.BoxQ(m,P(.489f,.027f,.342f),lid,"a8986f",1);
        }else{
            var m=A(0,.119f,-.017f);
            y.BoxQ(m,P(.511f,.055f,.363f),q,"9f8d66",1);
            y.Stamp(Print.EggCase,m+Y*.029f,-(q*X)*.388f,-(q*Z)*.211f,"e8dbc1",.052f);
            y.BoxQ(A(.071f,.081f,.171f),P(.079f,.052f,.013f),q,"946941",1);
        }
    }
}
}
