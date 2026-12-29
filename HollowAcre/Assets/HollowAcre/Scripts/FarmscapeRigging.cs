using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void Stallwork(Yard y){
        const string wood="85694a",strap="655440",black="392e25",stain="684331";
        // A proper work light hangs below the joists, clear of the ladder.
        var pin=P(4.857f,2.647f,22.832f);
        Lantern(y,pin,P(4.861f,3.091f,22.839f),.208f,"eda96d");
        y.Wire(pin+P(.021f,.234f,.038f),P(4.212f,2.794f,24.207f),.301f,.016f,black,6);
        // Timber feed rack in the first bay. The lip sits over solid cover,
        // with the bale fibres protruding at several uneven angles.
        var edge=P(6.714f,1.074f,18.025f);
        y.Box(edge,P(1.513f,.097f,.22f),"835f43",2,step:1.66f);
        y.Box(edge+P(.004f,.149f,.151f),P(1.598f,.081f,.081f),wood,13,step:1.673f);
        for(int j=0;j<9;j++){
            var post=edge+X*(j-4)*.186f;
            y.Rod(post+Z*.1f,post+P(0,.151f,.153f),.039f,j%3==1?wood:strap,0);
        }
        y.Brush(Leaf.Pressed,edge+P(0,.095f,.017f),X*1.419f,Z*.187f,"c1a677",0,0,Y);
        for(int j=0;j<11;j++){
            var p=edge+P(-.709f+j*.133f,.171f,.09f+.026f*Mathf.Sin(j));
            y.Brush(j%3==0?Leaf.Bend:Leaf.Straw,p,X*.313f,Y*(.19f+.086f*Mathf.Cos(j)),j%3==0?"af915b":"baa373",0,.017f,Y);
        }
        // The second stall has a draped wool rug on a broken rail.
        Vector3 Rug(float u,float t){
            float fold=Mathf.Sin(u*16.37f+t*1.28f);
            float x=4.682f+u*1.427f+.035f*Mathf.Sin(12*t);
            float y=2.167f+.027f*fold;
            if(t<.333f)return P(x,y-(.329f+.116f*u)*(1-3*t),20.924f+.044f*fold);
            if(t<.5f)return P(x,y,20.929f+(t-.333f)*1.27f);
            float v=2*(t-.5f);
            return P(x+v*.081f*fold,y-v*(.859f+.265f*u-.112f*fold),21.164f+.051f*fold+.097f*v);
        }
        y.Cloth(Rug,"86684c",13,6,1.632f,1.459f,1,true,true);
        for(int j=0;j<2;j++){
            var line=new Vector3[14];
            for(int k=0;k<line.Length;k++)line[k]=Rug(k/13f,j==0?.886f:.938f)+Z*.005f;
            y.Hose(line,j==0?.013f:.006f,j==0?"6b392a":"a68964",4);
        }
        for(int i=0;i<14;i++){
            var a=Rug(i/13f,1);
            y.Blade(a-X*.015f,a+X*.015f,a-Y*(.055f+.021f*Mathf.Sin(i)),"77503d",true,Z);
        }
        // Folded leather halter and water trough in the back corner.
        var bracket=P(8.161f,1.708f,22.594f);
        y.Box(bracket,P(.142f,.173f,1.884f),wood,2,step:2.4f);
        for(int j=0;j<3;j++){
            var peg=bracket+Z*(.67f*j-.603f);
            y.Rod(peg,peg-X*.257f+Y*.057f,.041f,strap,0);
            if(j==2)continue;
            var low=peg+P(-.216f,-.628f-.074f*j,.062f);
            var top=peg-X*.149f+Y*.057f;
            y.Hose(new[]{top,top-Z*.111f-Y*.092f,low-Z*.147f+Y*.147f,
                low-Z*.13f+Y*.024f,low,low+Z*.144f+Y*.109f,top+Z*.092f-Y*.076f,top},.018f,j==0?black:stain,5);
            y.Hoop(low+P(-.003f,-.048f,0),Z*.059f,Y*.051f,.008f,"8e7c59",10,4);
        }
        var tub=P(8.108f,.754f,22.72f);
        y.Box(tub,P(.387f,.216f,1.591f),"5e5e4d",0,step:1.77f);
        y.Box(tub+P(-.171f,.106f,0),P(.085f,.059f,1.634f),strap,0,step:2);
        y.Plane(tub+Y*.112f,X*.297f,-Z*1.497f,"292923",-1,1,.154f);
        for(int s=-1;s<2;s+=2){
            var support=tub+Z*.634f*s;
            y.Rod(support-X*.129f,support+X*.173f-Y*.366f,.046f,"695644",0);
        }
        // Joist end grain and one missing rung on the ladder.
        var foot=P(5.245f,.028f,17.182f);
        for(int s=-1;s<=1;s+=2){
            var b=foot+X*(.294f*s);
            y.Rod(b,b+P(0,3.819f,.572f),.081f,wood,13);
            y.Box(b+P(0,.093f,.019f),P(.101f,.179f,.095f),strap,0);
            y.Box(b+P(0,3.224f,.476f),P(.104f,.141f,.143f),strap,0);
        }
        for(int j=0;j<11;j++){
            var r=foot+P(0,.264f+.328f*j,.043f+.049f*j);
            if(j==6)y.Rod(r-X*.313f,r-X*.163f-Y*.015f,.049f,"876448",13);
            else y.Rod(r-X*.329f,r+X*.329f,.067f,j%3==0?"795339":"93724d",13);
        }
    }

    static void Lantern(Yard y,Vector3 p,Vector3 hanger,float r,string glow){
        const string tin="6d4d35",frame="4c3a2d";
        y.Tube(p-Y*r*.643f,p+Y*r*.425f,r*.373f,r*.412f,glow,-1,10,false,1.094f);
        y.Tube(p-Y*r*.819f,p-Y*r*.642f,r*.568f,r*.542f,tin,0,11);
        y.Tube(p+Y*r*.409f,p+Y*r*.773f,r*.721f,r*.327f,tin,0,11);
        y.Tube(p+Y*r*.732f,p+Y*r*1.059f,r*.347f,r*.279f,frame,0,8);
        for(int j=0;j<5;j++){
            var d=Quaternion.AngleAxis(j*72f,Y)*X;
            y.Rod(p+d*r*.479f-Y*r*.755f,p+d*r*.517f+Y*r*.469f,r*.074f,frame,0);
        }
        y.Hoop(p,X*r*.517f,Z*r*.517f,r*.026f,frame,11,4);
        y.Wire(p+Y*r*.921f,hanger,r*.086f,.018f,frame,5);
        y.Halo(p,r*4.43f,glow,.362f);
    }

    static void HayTrolley(Yard y){
        const string rail="776549",iron="54473b",metal="746e5c",tar="393128",rope="957a52";
        // Iron rail below the central beam. A pair of wheels, a swivel block
        // and a bent lifting hook occupy the gap in the loft's guard rail.
        var hub=P(2.609f,4.239f,20.157f);
        Vector3 A(float x,float h,float z)=>hub+P(x,h,z);
        y.Box(A(.114f,.319f,0),P(5.317f,.157f,.081f),iron,0,step:2.718f);
        y.Box(A(.094f,.228f,0),P(5.397f,.038f,.204f),metal,0,step:2.714f);
        for(int j=0;j<4;j++)y.Box(A(-2.213f+1.441f*j,.431f,0),P(.176f,.17f,.187f),rail,0);
        for(int side=-1;side<=1;side+=2){
            for(int j=-1;j<=1;j+=2){
                var p=A(j*.129f,.303f,side*.044f);
                y.Tube(p,p+Z*.097f*side,.061f,.062f,tar,0,8);
                y.Tube(p+Z*.094f*side,p+Z*.163f*side,.024f,.025f,metal,0,6);
            }
            y.Box(A(0,.236f,side*.163f),P(.405f,.192f,.052f),iron,0);
            y.Box(A(0,.088f,side*.103f),P(.117f,.292f,.062f),"734a36",0);
            y.Tube(A(0,.025f,.075f*side),A(0,.025f,.166f*side),.054f,.052f,metal,0,7);
        }
        y.Tube(A(0,.021f,-.074f),A(0,.021f,.074f),.177f,.178f,tar,0,14);
        var bottom=A(.11f,-1.201f,.055f);
        y.Hose(new[]{A(-.134f,.049f,0),A(-.122f,-.449f,.009f),bottom-X*.086f,
            bottom-Y*.101f,bottom+X*.088f,A(.144f,-.84f,.022f),A(.172f,.046f,0)},.019f,rope,6,0);
        y.Tube(bottom-Z*.06f,bottom+Z*.061f,.103f,.102f,iron,0,12);
        y.Tube(bottom-Z*.084f,bottom+Z*.085f,.038f,.037f,metal,0,7);
        y.Hose(new[]{bottom,bottom-Y*.146f,bottom+P(-.073f,-.217f,.012f),
            bottom+P(-.067f,-.309f,.021f),bottom+P(.007f,-.344f,.014f),
            bottom+P(.093f,-.307f,.011f),bottom+P(.124f,-.224f,.008f)},.034f,"73624b",7,0,end:.418f);
        // Interrupted purlins and collars make the roof read as a frame, with
        // dark air left open behind the upper struts.
        y.Interior(0);
        for(int s=-1;s<=1;s+=2){
            foreach(var p in new[]{P(s*2.64f,8.325f,20.318f),P(s*5.331f,7.207f,20.318f),P(s*6.937f,5.643f,20.318f)})
                y.Box(p,P(.154f,.189f,12.673f),s==1?"77593b":"866444",13,step:4.36f);
            for(int k=0;k<4;k++){
                float z=14.1f+3.026f*k;
                var end=P(s*5.164f,4.915f,z);
                y.Rod(end,end+P(-s*2.872f,3.634f,0),.124f,"806040",13);
                y.Box(end-Z*.124f,P(.377f,.297f,.054f),iron,0);
            }
        }
        y.Wire(P(.081f,7.417f,14.17f),P(3.613f,4.257f,17.676f),1.218f,.022f,tar,10);
    }
}
}
