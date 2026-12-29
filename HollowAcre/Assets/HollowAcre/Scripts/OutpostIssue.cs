using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // Galvanized, expanded wire. Thin two-sided folds have very little fill cost
    // and remain stable under MSAA up close. Each cut terminates inside the rails.
    static void Diamond(Yard y,Vector3 c,Vector3 u,Vector3 v,float pitch,float gauge,string color){
        float w=u.magnitude,h=v.magnitude;
        var x=u/w;var z=v/h;
        var normal=Vector3.Cross(z,x).normalized;
        for(int s=-1;s<=1;s+=2) {
            var bottom=c-u*.5f-v*s*.5f+normal*(s*.002f);
            var d=(x-s*z).normalized*(gauge*.5f);
            for(float a=-w+pitch*.36f;a<h;a+=pitch){
                float lo=Mathf.Max(0,-a),hi=Mathf.Min(w,h-a);
                if(hi-lo<.004f)continue;
                Vector3 p=bottom+x*lo+z*s*(lo+a),q=bottom+x*hi+z*s*(hi+a);
                y.Facet(p-d,p+d,q+d,q-d,color,-1,1,.431f,true,normal);
            }
        }
    }
    static void IssueWindow(Yard y){
        // The old stores grille has been lifted and wedged open for issue. The
        // aperture leaves Mercer's arm and both of the mat positions unobstructed.
        const string frame="535c51",brass="ac9463",edge="8a8871";
        Vector3 A(float x,float h,float z=0)=>P(x,h,-76.013f+z);
        for(int k=-1;k<=1;k+=2) {
            float outer=k*2.418f,inner=k*1.823f;
            var a=A(outer,.953f);
            float h=k==-1?2.829f:1.764f;
            y.Box(a+Y*(h*.5f),P(.1f,h,.102f),frame,0);
            y.Box(a+P(0,.047f,0),P(.152f,.081f,.148f),"444c43",3);
            y.Box(a+Y*.11f,P(.118f,.047f,.109f),edge,0);
            y.Box(A(inner,1.618f,.051f),P(.04f,1.333f,.044f),frame,0);
            y.Box(A(k*2.121f,1.016f,.041f),P(.614f,.072f,.061f),"3b4238",3);
            Diamond(y,A(k*2.12f,1.656f,.045f),X*.562f,Y*1.234f,.078f,.0072f,"45483d");
            for(int j=0;j<4;j++){
                var d=A(outer,1.113f+j*.341f,-.051f);
                y.Tube(d,d-Z*.016f,.014f,.012f,j==1?brass:edge,-1,6);
            }
            var stop=A(inner,2.283f,-.036f);
            y.Box(stop,P(.079f,.161f,.063f),"413f34",3);
            y.Box(stop+Y*.038f-Z*.042f,P(.094f,.031f,.047f),brass,0);
        }
        // Folded transom and mesh, two wheeled guides, counterweight chain and stopper.
        y.Box(A(0,2.671f),P(4.982f,.108f,.128f),frame,0,step:.964f);
        y.Box(A(0,2.598f),P(4.92f,.042f,.09f),Rail,3);
        y.Box(A(0,2.301f),P(4.892f,.086f,.086f),frame,0);
        y.Box(A(0,2.253f),P(4.739f,.021f,.104f),edge,0);
        for(int i=0;i<6;i++){
            float a=i*.792f-1.98f;
            Diamond(y,A(a,2.462f),X*.787f,Y*.252f,.075f,.0066f,"5b5f52");
            if(i<5)y.Box(A(a+.397f,2.466f),P(.031f,.271f,.045f),Rail,3);
        }
        for(float x=-2.08f;x<=1.99f;x+=.655f){
            var r=A(x,2.659f,-.071f);
            y.Box(r,P(.093f,.164f,.026f),"535343",3);
            y.Tube(r-Z*.012f,r-Z*.033f,.035f,.035f,"8d8972",0,9);
            y.Tube(r-Z*.033f,r-Z*.045f,.015f,.015f,"574f3d",3,6);
        }
        y.Wire(A(-2.264f,2.75f),A(-.366f,2.778f),.053f,.016f,"282825",7);
        y.Hose(new[]{A(-2.374f,1.25f,-.071f),A(-2.374f,2.269f,-.071f),A(-2.38f,2.588f,-.071f),A(-2.326f,2.714f,-.081f),A(-2.244f,2.744f,-.084f),A(-1.068f,2.756f,-.077f)},.013f,"443e2e",5);
        var tag=A(-2.073f,1.759f,.009f);
        var tilt=Quaternion.Euler(0,0,-5);
        y.BoxQ(tag,P(.332f,.434f,.006f),tilt,"b7b697",1);
        y.Stamp(Print.Return,tag-Z*.005f,tilt*X*.327f,tilt*Y*.421f,"c6bd9f",.051f);
        y.BoxQ(tag+tilt*Y*.211f-Z*.018f,P(.077f,.048f,.027f),tilt,"948a64",0);
        // The carbine gets its own short work light, canted so the hood is visible.
        var b=P(1.122f,2.759f,-76.908f);
        y.Box(b,P(1.037f,.067f,.172f),"82816a",0);
        y.Box(b-Y*.031f,P(.96f,.074f,.129f),"efeacc",rough:1.1f);
        y.Box(b+P(0,-.043f,-.078f),P(1.019f,.083f,.016f),"656852",3);
        for(int s=-1;s<=1;s+=2){
            var d=b+X*s*.447f;
            y.Rod(d+Y*.017f,d+Y*.651f,.014f,Black);
            y.Box(d+P(s*.04f,-.024f,0),P(.067f,.085f,.166f),frame,0);
        }
        y.Wire(b+X*.478f,b+P(1.11f,.304f,-.046f),.182f,.019f,"353126",8);
        // Two keys on a ring, hung beside the signed return log.
        var hook=A(1.972f,1.872f,-.018f);
        y.Rod(hook+Z*.065f,hook-Z*.029f,.014f,edge);
        y.Hoop(hook-Y*.033f-Z*.018f,X*.033f,Y*.035f,.004f,brass,11,4);
        for(int j=-1;j<=1;j+=2){
            var a=hook+P(.013f*j,-.061f,-.026f);
            y.Tube(a,a-Z*.008f,.016f,.017f,j==1?edge:brass,-1,7);
            y.Rod(a,a+P(j*.019f,-.076f,.004f),.009f,brass,0);
            y.Box(a+P(.018f*j,-.063f,0),P(.022f,.024f,.006f),brass);
        }
    }
    static void Transceiver(Yard y,Vector3 c){
        const string trim="888773",brown="604934";
        // The carry handle folds flat. Leather ears are riveted into the top cap.
        for(int k=-1;k<=1;k+=2) {
            var p=c+P(k*.182f,.375f,0);
            y.Box(p,P(.059f,.02f,.069f),trim,0);
            y.Tube(p+Y*.008f,p+Y*.017f,.013f,.012f,Rail,0,7);
            y.Rod(p,p+P(-k*.031f,.046f,0),.037f,brown,3,depth:.014f);
            for(int j=-1;j<=1;j+=2){
                var a=c+P(k*.266f,.189f+j*.141f,-.207f);
                y.Box(a,P(.038f,.044f,.065f),"343a31",0);
                y.Tube(a-Z*.036f,a-Z*.04f,.008f,.008f,trim,-1,6);
            }
        }
        y.Rod(c+P(-.159f,.423f,0),c+P(.159f,.423f,0),.049f,brown,3,depth:.025f);
        for(int i=0;i<8;i++)y.Box(c+P(-.131f+i*.032f,.368f,.117f),P(.018f,.006f,.079f),Black);
        // A used microphone cable loops out of the handset, then returns to the socket.
        var a0=c+P(.334f,.162f,-.13f);var a1=c+P(.286f,.047f,.116f);
        y.Tube(a1,a1+X*.067f,.022f,.021f,trim,0,7);
        y.Box(c+P(.343f,.254f,-.182f),P(.084f,.09f,.047f),"505344",3);
        for(int j=0;j<3;j++)y.Plane(c+P(.342f,.241f+j*.012f,-.206f),-X*.058f,Y*.005f,"30332a");
        int count=Quest2?30:56;
        var lead=new Vector3[count+1];
        for(int i=0;i<=count;i++){
            float t=i/(float)count,d=Mathf.Sin(t*Mathf.PI),a=t*2*Mathf.PI*(Quest2?7:11);
            lead[i]=Vector3.Lerp(a0,a1,t)+P(.164f*d+.014f*Mathf.Cos(a)*d,-.518f*d+.009f*Mathf.Sin(a)*d,.018f*d*Mathf.Sin(a));
        }
        // Hold both tails above the board before the wire drops over the end.
        for(int j=0;j<=count;j++){
            float t=j/(float)count;
            lead[j]+=X*.078f*Mathf.Sin(Mathf.Sqrt(Mathf.Min(t,1-t)*2)*Mathf.PI);
        }
        y.Hose(lead,.0078f,"292921",4);
        y.Tube(c+P(.24f,.35f,.145f),c+P(.243f,.425f,.149f),.021f,.015f,trim,0,8);
    }
    static void WorkSurface(Yard y,Vector3 b){
        // Recessed rule, scorched end grain and gouges are flush with the counter.
        for(int k=-1;k<=1;k+=2){
            float x=k*2.496f;
            y.Box(b+P(x,.907f,0),P(.031f,.074f,1.213f),"6a7065",3);
            for(int j=-2;j<=2;j++){
                var p=b+P(x,.91f,j*.251f);
                y.Tube(p+X*k*.011f,p+X*k*.024f,.012f,.013f,"868779",-1,7);
            }
            for(int j=-1;j<=1;j+=2){
                var p=b+P(k*2.436f,.903f,j*.616f);
                y.Box(p,P(.148f,.077f,.022f),"72715a",0);
                y.Tube(p+Z*j*.01f,p+Z*j*.019f,.012f,.012f,Rail,-1,6);
            }
        }
        var mid=b+P(.028f,.9509f,-.479f);
        y.Plane(mid,X*.598f,-Z*.039f,"967b4c",0,.76f,.411f);
        for(int j=0;j<=60;j++){
            var p=mid+P(-.291f+j*.0097f,.00029f,-.006f);
            y.Plane(p,X*(j%10==0?.0024f:.0011f),-Z*(j%10==0?.025f:j%5==0?.017f:.01f),"4a3924");
        }
        for(int i=0;i<91;i++){
            float a=i*2.39996f;
            var start=b+P(Mathf.Cos(a)*2.443f,.951f,Mathf.Sin(a*7.39f)*.592f);
            y.Blade(start,start+Z*(.0011f+i%4*.00082f),start+P(.013f+(i%17)*.0037f,0,.005f*Mathf.Sin(a*41)),i%5==0?"ad9670":"594432",true,Y);
        }
        // Worn leather tabs are stitched into the underside of the mat binding.
        foreach(int i in new[]{0,1}){
            float x=i==0?-1.05f:1.05f;
            float width=i==0?.857f:1.29f;
            for(int j=-1;j<=1;j+=2){
                var p=b+P(x+(width*.5f-.017f)*j,.9541f,-.24f);
                y.Plane(p,X*.0035f,-Z*.646f,"826f51");
                for(int n=0;n<9;n++)y.Plane(p+P(j*.006f,.00016f,n*.073f-.291f),X*.0031f,-Z*.026f,"94866d");
            }
            var tag=b+P(x-width*.5f+.081f,.9547f,.054f);
            y.Stamp(i==0?Print.A9:Print.C4,tag,X*.119f,Z*.037f,"c8baa1",.019f);
        }
    }
}
}
