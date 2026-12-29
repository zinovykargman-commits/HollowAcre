using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void Headers(Yard y){
        const string brace="645e50",color="6a7166",rust="72472f",paint="797b66";
        // An uneven rack of old supply and drain pipes. Each pipe reaches a
        // return, a high water line or the starter cabinet. Pair the suspension
        // bolts with the transverse trusses so nothing hangs in open air.
        for(int k=0;k<4;k++){
            float x=-17.28f+k*.269f;
            float r=k==0?.127f:k==2?.115f:.075f;
            float gz=k==3?1.548f:4.731f-k*.15f;
            Vector3 A(float h,float z)=>P(x,h,z);
            string tin=k==0?"865034":k==1?"5c7168":k==2?"81846c":"654932";
            if(k!=3){
                y.Hose(new[]{A(3.126f,-8.93f),A(3.126f,-4.61f),A(3.126f,-1.04f),A(3.126f,gz-.273f),
                        A(3.081f,gz-.103f),A(2.969f,gz-.016f),A(2.817f,gz),A(.01f,gz)},r,tin,8,0);
                y.Tube(A(.011f,gz),A(.18f,gz),r*1.46f,r*1.27f,brace,0,8);
            }else{
                y.Hose(new[]{A(3.126f,-8.96f),A(3.126f,gz-.228f),A(3.084f,gz-.095f),
                    A(2.995f,gz-.021f),A(2.846f,gz),A(2.595f,gz)},r,tin,7,0);
                y.Bend(A(2.595f,gz),A(2.321f,gz),A(2.321f,gz+.291f),r,tin,4,7,0);
                y.Tube(A(2.321f,gz+.288f),A(2.321f,4.993f),r,r,tin,0,8,false,.516f,capped:false);
                y.Tube(A(2.321f,4.746f),A(2.321f,4.811f),r*1.34f,r*1.34f,brace,0,8);
            }
            for(int j=0;j<5;j++){
                float z=-7.41f+j*2.626f;
                if(z>gz-.21f)continue;
                y.Tube(A(3.126f,z),A(3.126f,z+.094f),r*1.19f,r*1.19f,j==2?rust:color,0,8,capped:false);
            }
        }
        for(int j=-2;j<3;j++){
            var hanger=P(-16.86f,2.963f,-1.91f+2.718f*j);
            y.Box(hanger,P(1.364f,.066f,.107f),color,0,step:2);
            for(int s=-1;s<2;s+=2){
                Vector3 leg=hanger+X*.612f*s;
                y.Tube(leg-Y*.04f,leg+Y*.468f,.018f,.018f,brace,0,5);
                y.Tube(leg-Y*.062f,leg+Y*.014f,.038f,.038f,paint,-1,5);
            }
        }
        // A second run at the far wall feeds the pressure regulator.
        for(int j=0;j<2;j++){
            Vector3 a=P(-23.102f,.688f+.248f*j,-1.324f);
            y.Hose(new[]{a-Z*1.61f-X*.246f,a-Z*1.594f-X*.102f,a-Z*1.52f,a-Z*.104f,a+Z*1.974f,a+Z*4.918f,
                a+Z*5.063f-Y*.056f,a+Z*5.11f-Y*.224f,a+Z*5.11f-Y*(a.y-.006f)},.07f,
                j==0?"774d36":"677061",7,0);
            for(int i=0;i<4;i++){
                var saddle=a+Z*(i*1.448f-.104f);
                y.Tube(saddle,saddle+Z*.069f,.097f,.097f,brace,0,7);
                y.Box(saddle-X*.126f,P(.183f,.087f,.057f),rust,0);
            }
        }
        var panel=P(-23.176f,1.847f,1.091f);
        y.Box(panel,P(.23f,1.267f,1.049f),"596356",3);
        y.Press(panel+X*.116f,Z*.986f,Y*1.181f,.019f,.021f,"7d8774","49483a",3);
        for(int i=-1;i<=1;i++){
            var a=panel+P(.141f,.295f,i*.277f);
            Gauge(y,a,Z,Y,.103f,i==0?.43f:i==-1?.16f:.794f,i!=1);
            y.Tube(a-X*.164f+Y*.288f,a-X*.164f+Y*1.069f,.038f,.038f,rust,0,7);
            var b=a-Y*.47f;
            y.Box(b,P(.046f,.202f,.098f),"504834",0);
            y.Rod(b+X*.019f,b+P(.059f,i<1?-.072f:.05f,0),.044f,"443328",0);
        }
        y.Stamp(Print.Separator,panel+P(.14f,-.408f,0),Z*.199f,Y*.19f,"eadab2",.054f);
        y.Wire(panel+Y*.601f+Z*.326f,panel+Y*1.56f+Z*1.954f,.488f,.03f,"343832",8);
    }
    static void StarterCabinet(Yard y){
        const string wall="727867",seal="484a40",edge="a29779",oil="48392e";
        Vector3 p=P(-16.88f,1.258f,-5.699f);
        y.Barrier(p,P(1.24f,2.526f,2.457f));
        var q=Quaternion.AngleAxis(180,Y);
        Vector3 Face(float h,float side=0,float reach=0)=>P(p.x-side,h,-4.47f+reach);
        y.Box(p,P(1.153f,2.465f,2.354f),wall,3,scale:.547f);
        y.Box(p-Y*1.181f,P(1.256f,.182f,2.476f),"41473c",0);
        y.Box(p+Y*1.234f,P(1.249f,.083f,2.457f),"707764",0);
        // Folded panel lips and shielded horizontal gills along the side.
        for(int s=-1;s<=1;s+=2){
            var u=Z*s;
            var outside=X*s;
            for(int j=0;j<2;j++){
                var cover=p+u*(j==0?.583f:-.583f)+outside*.576f;
                y.Press(cover,u*1.154f,Y*2.264f,.025f,.041f,j==0?wall:"767765","45483b",3);
                for(int k=0;k<2;k++){
                    var slats=cover+outside*.045f+Y*(k==0?.779f:-.775f);
                    for(int r=0;r<5;r++){
                        var row=slats+Y*(.067f*(r-2));
                        y.Plane(row,Y*.048f,u*.696f,"36392f");
                        y.Facet(row-u*.36f+Y*.026f,row+u*.36f+Y*.026f,row+u*.36f+outside*.037f-Y*.007f,
                            row-u*.36f+outside*.037f-Y*.007f,"949075",0,.61f,.714f,true,(outside+Y).normalized);
                    }
                }
                var catchPt=cover+outside*.069f-u*.461f;
                y.Box(catchPt,P(.051f,.206f,.084f),seal,0);
                y.Rod(catchPt+Y*.022f,catchPt+outside*.033f+Y*.146f,.029f,oil,0);
                if(j==0&&s>0)y.Stamp(Print.HighVoltage,cover+outside*.046f+Y*.209f,u*.303f,Y*.138f,"e1d6b8",.134f);
            }
        }
        // Top cable glands feeding the four trunk lines, each visibly connected.
        for(int j=0;j<4;j++){
            var gland=P(-17.28f+j*.269f,2.525f,-5.17f-j*.307f);
            y.Tube(gland,gland+Y*.098f,.116f,.104f,seal,0,8);
            y.Tube(gland+Y*.096f,gland+Y*.541f,.064f,.064f,j==0?"8d5e40":wall,0,7);
            y.Tube(gland+Y*.424f,gland+Y*.516f,.099f,.097f,"5e5d4f",0,8);
        }
        y.Box(Face(1.286f,0,-.025f),P(1.168f,2.248f,.124f),seal,0);
        y.Press(Face(1.312f,0,.039f),-X*1.102f,Y*2.138f,.023f,.024f,"83816a","4d4d42",0);
        for(int k=0;k<2;k++){
            var hinge=Face(.53f+1.56f*k,-.557f,.051f);
            y.Tube(hinge-Y*.097f,hinge+Y*.097f,.031f,.03f,seal,0,7);
        }
        var bezel=Face(1.834f,0,.072f);
        y.Box(bezel,P(.916f,.554f,.045f),"484d3f",0);
        for(int k=0;k<3;k++){
            var indic=bezel+P(-.289f*(k-1),.112f,.026f);
            Gauge(y,indic,-X,Y,.101f,k==2?.036f:.683f-.11f*k,k==1);
            var c=indic-Y*.266f;
            y.Tube(c,c+Z*.028f,.044f,.046f,"322e25",0,8);
            y.Tube(c+Z*.027f,c+Z*.052f,.032f,.024f,k==0?"b1a369":k==1?"7a7749":"753226",-1,9,false,k==0?1.1f:.31f);
        }
        var mode=Face(1.127f,-.209f,.071f);
        y.Box(mode,P(.329f,.324f,.019f),seal,0);
        y.Stamp(Print.Selector,mode+Z*.012f,-X*.316f,Y*.31f,"e1d5b9",.151f);
        y.Tube(mode-Y*.033f,mode-Y*.033f+Z*.046f,.047f,.044f,"252821",-1,8);
        y.BoxQ(mode-Y*.021f+Z*.061f,P(.023f,.096f,.043f),q*Quaternion.Euler(0,0,-37),"4b463a",0);
        var door=Face(1.132f,.207f,.074f);
        y.Press(door,-X*.278f,Y*.326f,.019f,.019f,"58594b",seal,0);
        y.Box(door+Z*.023f,P(.046f,.211f,.012f),oil,-1);
        y.Rod(door+Z*.018f,door+Z*.108f-Y*.066f,.034f,seal,0);
        y.Tube(door+P(-.073f,-.066f,.108f),door+P(.073f,-.066f,.108f),.025f,.027f,"884830",0,8);
        y.Stamp(Print.HighVoltage,Face(.632f,0,.066f),-X*.416f,Y*.189f,"e7d5ae",.128f);
        y.Hose(new[]{Face(1.078f,.448f,.061f),Face(1.073f,.448f,.132f),Face(1.031f,.448f,.16f),
            Face(.883f,.448f,.16f),Face(.851f,.448f,.128f),Face(.844f,.448f,.055f)},.017f,edge,5,0);
        y.Brush(Leaf.Streak,Face(.773f,.391f,.067f),-X*.236f,Y*.548f,"a49471",0,0,Z);
    }
}
}
