using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // Folded seams sit on the same polygonal sections as the cask hoops so
    // their outer rims stay seated in either detail mode at grazing angles.
    static Vector3[] Band(Vector3 p,float r,float y,int slats){
        var path=new Vector3[slats+1];
        for(int i=0;i<=slats;i++){
            float a=i*6.2831853f/slats;
            path[i]=p+P(r*Mathf.Cos(a),y,-r*Mathf.Sin(a));
        }
        return path;
    }
    static void WaterWorks(Yard y){
        const string aged="73553a",tin="857c60",copper="82653d",oxide="71523a",grease="454633";
        // A rolled outlet holds the folded mouth open. The falling jet begins
        // inside the dark bore, so the rim still reads from below the elbow.
        var end=P(-22.006f,1.096f,-20.611f);
        int ring=Quest2?9:13;
        Casting(y,end,-X,"6a624e",0,ring,0,.073f,.039f,.074f,.049f,.082f,
            .057f,.081f,.061f,.074f,.06f,.064f,.006f,.065f);
        y.Tube(end-X*.034f,end-X*.035f,.069f,.066f,"25271f",0,ring);
        var axis=P(-21.854f,1.488f,-20.611f);
        for(int i=0;i<2;i++){
            var c=axis+Y*(.761f*i);
            var a=c+X*.256f;
            y.Box(a,P(.057f,.141f,.132f),oxide,3);
            y.Box(c+X*.157f,P(.237f,.036f,.038f),grease,0);
            Casting(y,c,Y,i==1?"716146":"6d573c",0,ring,-.029f,.074f,-.026f,.081f,.026f,.081f,.028f,.075f);
            y.Box(c+Z*.085f,P(.039f,.044f,.035f),copper,0);
            y.Tube(c+P(-.012f,0,.087f),c+P(-.03f,0,.087f),.012f,.011f,tin,0,6);
            for(int j=-1;j<=1;j+=2)y.Tube(a+P(-.026f,.048f*j,.011f),a+P(-.036f,.048f*j,.011f),.013f,.012f,aged,0,6);
        }
        var p=P(-22.16f,-.039f,-20.637f);
        int n=Quest2?16:22;
        for(int i=0;i<n;i++){
            float a=i*6.2831853f/n;
            var d=P(Mathf.Cos(a),0,-Mathf.Sin(a));
            if(d.x>.66f)continue;
            var across=Vector3.Cross(d,Y);
            var lo=p+d*.3314f+Y*.062f;
            var hi=p+d*.3315f+Y*.736f;
            // Fine stave seams widen where the iron strapping has slipped.
            y.Facet(lo-across*.002f,lo+across*.002f,hi+across*.0028f,hi-across*.0028f,
                i%3==1?"483628":"4f3a28",2,.764f,.72f,true,d);
            var rim=p+d*.322f+Y*.892f;
            var well=rim-d*.042f;
            y.Facet(well-across*.002f,rim-across*.0035f,rim+across*.0035f,well+across*.002f,"514031",2,.96f,.623f,true,Y);
            if(i%3==1){
                var spot=lo+Y*(.326f+.083f*Mathf.Sin(i*7.891f));
                y.Facet(spot-across*.003f,spot+across*.003f,hi+across*.009f,hi-across*.014f,"553527",2,.865f,.874f,true,d);
            }
        }
        // Each bent hoop has its own overlap, bolt and washer.
        for(int i=0;i<3;i++){
            var d=Quaternion.AngleAxis(-32+i*26,Y)*-X;
            var offset=p+Y*(.109f+i*.338f);
            var a=offset+d*(i==2?.328f:.331f);
            y.BoxQ(a,P(.066f,.051f,.016f),Quaternion.LookRotation(d),i==1?tin:"846646",3);
            y.Tube(a+d*.007f,a+d*.013f,.013f,.011f,aged,0,7);
        }
        // Old brass stopcock turned tightly shut. Twin cast lugs give the
        // wing handle a recognizable edge-on silhouette close to the boards.
        var fwd=P(-.883f,0,.469f).normalized;
        var u=Vector3.Cross(fwd,Y);
        var tap=p+Y*.269f+fwd*.324f;
        Casting(y,tap,fwd,copper,0,9,-.017f,.05f,.011f,.048f,.018f,.033f,.018f,.022f,.081f,.021f,.095f,.028f,.119f,.024f);
        var boss=tap+fwd*.107f;
        Casting(y,boss,Y,"816945",0,7,-.03f,.024f,.025f,.031f,.041f,.023f,.052f,.023f,.057f,.014f,.077f,.014f);
        y.Hose(new[]{boss,boss+fwd*.041f,boss+fwd*.056f-Y*.011f,boss+fwd*.06f-Y*.049f},.019f,"8e7545",7,0);
        var tail=boss+fwd*.06f;
        y.Tube(tail-Y*.041f,tail-Y*.055f,.024f,.021f,"836642",0,7);
        y.Tube(tail-Y*.054f,tail-Y*.056f,.014f,.015f,"363325",0,7);
        var h=boss+Y*.078f;
        y.Tube(h-u*.055f,h+u*.055f,.008f,.008f,"916834",0,6);
        for(int j=-1;j<=1;j+=2)y.Tube(h+u*(j*.035f),h+u*(j*.06f)+Y*.007f,.011f,.014f,"916040",0,6);
        y.Brush(Leaf.Leak,p+fwd*.352f,X*.65f,Z*.77f,"504638",0,0,Y,drape:true);
        PoolMarks(y);
        CatchRack(y,1,6.876f,.539f);
        CatchRack(y,-1,-5.918f,.398f);
    }
    static void CatchRack(Yard y,int side,float z,float radius){
        bool running=side>0;
        var p=P(Yard.Ditch(z)+side*1.149f,radius*.423f,z);
        var normal=-X*side;
        var tangent=Z*side;
        Vector3 A(float u,float v,float d)=>p+(u*tangent+v*Y+d*normal)*radius;
        Vector3 Ground(Vector3 t,float h)=>P(t.x,Yard.Grade(t.x,t.z)+h,t.z);
        string rust=running?"765235":"6c482e";
        int ring=Quest2?14:19;
        // A rolled band ties the grate to the inside step in the concrete bell.
        // The two edge straps still have their washers and square-head pins.
        Casting(y,p,normal,rust,3,ring,.066f*radius,.763f*radius,.155f*radius,.772f*radius,
            .17f*radius,.756f*radius,.17f*radius,.722f*radius,.136f*radius,.698f*radius,
            .02f*radius,.701f*radius);
        for(int k=-1;k<=1;k+=2){
            var a=A(.728f*k,.327f,.177f);
            var lockPoint=a+normal*.011f;
            y.BoxQ(a,P(.09f,.121f,.028f),Quaternion.LookRotation(normal,Y),k==1?rust:"7e633e",3);
            y.Tube(lockPoint,lockPoint+normal*.011f,.029f,.026f,"4c4637",0,8);
            y.Tube(lockPoint+normal*.007f,lockPoint+normal*.027f,.019f,.017f,"8a714f",0,6);
            var lug=A(.872f*k,.208f,.167f);
            var u=tangent*(.05f*k);
            var b=lug-Y*(radius*(running?.491f:.262f));
            y.Facet(lug-u*.68f,lug+u*.68f,b+u*.085f,b-u*.364f,"71523b",3,3,.89f,true,normal);
            y.Tube(lug-normal*.013f,lug+normal*.016f,.02f,.017f,"63462f",3,6);
            var m=A(.631f*k,.568f,.167f);
            y.Brush(Leaf.Leak,m,tangent*.089f,Y*.097f,"7f5d3f",0,0,normal);
            // A line of pale mineral salts marks the old high-water level.
            var anchor=A(1.056f*k,.424f,-.185f);
            y.Brush(Leaf.Streak,anchor,tangent*.264f,Y*(radius*.981f),"b7b094",0,0,normal);
        }
        var end=A(.143f,-.127f,.486f);
        var broken=(end-A(.201f,.129f,.42f)).normalized;
        y.Tube(end-broken*.006f,end+broken*.004f,.0186f,.015f,"a68965",0,6);
        y.Blade(end-tangent*.014f,end+tangent*.008f,end+broken*.038f+normal*.009f,"986f4a",true,normal);
        if(!running){
            // This inlet clogged first. Thin hazel rods, old baler twine and
            // half-rotted straw caught behind its twisted central bars.
            var knot=A(-.209f,-.172f,.296f);
            for(int i=0;i<9;i++){
                float v=-.417f+.078f*i;
                var a=A(-.683f+.101f*Mathf.Sin(i*3.386f),v,.112f);
                var b=A(.414f+.123f*Mathf.Sin(1.989f*i),v+.176f*Mathf.Cos(i*2.093f),.168f);
                var mid=Vector3.Lerp(a,b,.443f)+normal*(.018f+.029f*Mathf.Sin(6.733f*i));
                y.Hose(new[]{a,mid,b},.0042f+.0014f*(i%4),i%3==0?"60482c":"7d673a",4,2,.918f,.44f);
                y.Blade(a,a+Y*.039f,mid+Y*.027f,"978549",true,normal);
                if(i%2==1) y.Brush(Leaf.Chaff,mid,tangent*.648f,Y*.251f,"91784b",0,.012f,normal);
            }
            y.Hose(new[]{A(.226f,.184f,.278f),A(.013f,.187f,.448f),knot+Y*.037f,
                A(-.206f,-.073f,.191f),A(-.273f,.038f,.251f),knot,Ground(knot+normal*.226f,-.014f)},.005f,"a27944",4,2);
            var fallen=Ground(A(.097f,-.451f,.414f),.018f);
            y.Brush(Leaf.Chaff,fallen,tangent*.859f,normal*.337f,"a78c4f",0,0,Y,drape:true);
        }else{
            // A worn apron starts behind the outlet and ends at the first
            // drop. Expose a jagged lip on either side of the falling sheet.
            for(int k=-1;k<=1;k+=2){
                var edge=A(.435f*k,-.456f,.191f);
                var u=tangent*k;
                Vector3 Top(float l,float h,float d)=>P(edge.x,.019f,edge.z)+normal*d+u*l+Y*h;
                var a=Top(-.137f,0,-.081f);
                var b=Top(.134f,.027f,-.081f);
                var c=Top(.161f,.01f,k==1?.188f:.139f);
                var d=Top(.026f,-.017f,k==1?.164f:.126f);
                var e=Top(-.126f,-.018f,.092f);
                y.Facet(a,b,c,d,"77705b",1,1.179f,.743f,true,Y);
                y.Facet(a,d,e,e+u*.001f,"716951",1,1.655f,.869f,true,Y);
                y.Facet(c,d,d-Y*.122f,c-Y*.122f,"6e6552",1,1.574f,.729f,true,normal);
                y.Facet(d,e,e-Y*.122f,d-Y*.122f,"756951",1,1.331f,.69f,true,normal);
                y.Facet(b,c,c-Y*.146f,b-Y*.146f,"726b5b",1,1.277f,.693f,true,u);
                y.Facet(a,e,e-Y*.121f,a-Y*.121f,"5d5a4a",1,1.112f,.671f,true,-u);
            }
            var stalk=A(-.517f,-.154f,.193f);
            y.Hose(new[]{A(-.789f,-.123f,.096f),stalk,A(-.308f,-.219f,.225f),A(-.116f,-.21f,.173f)},.0057f,"8e7a4c",4,2,.855f,.327f);
            y.Facet(stalk,stalk+Y*.026f,A(-.297f,-.068f,.228f),A(-.283f,-.076f,.228f),"79633b",2,.766f,.869f,true,normal);
            var m=A(-.42f,-.229f,.218f);
            y.Facet(m,m+tangent*.022f,m+normal*.039f-Y*.081f,m+normal*.039f-Y*.076f,"795937",2,.742f,.835f,true,normal);
        }
        // Water carries the fines away but leaves a ragged line of shale.
        for(int i=0;i<(Quest2?11:17);i++){
            int s=i%2==0?-1:1;
            float q=.617f+.278f*Mathf.Cos(i*2.389f);
            var b=Ground(A((running?.676f:.28f)*s+s*.167f*Mathf.Sin(i*3.71f),0,q),-.012f);
            float w=.029f+.019f*Mathf.Cos(i*8.132f);
            var t=b+Y*(.014f+w*.781f)+tangent*(w*.138f);
            y.Tube(b,t,w*1.207f,w*.782f,i%3==0?"756954":i%3==1?"6b6551":"544f3c",1,5,false,.412f);
        }
    }
    static void PoolMarks(Yard y){
        // Bent trampled stalks mark the irregular open turn where the corn
        // rows meet the two ways down. No paint, stakes or glowing markers.
        for(int i=0;i<19;i++){
            float x=15.853f+i*.393f;
            float r=x-14.673f;
            float z=i%2==1?-15.641f+.857f*Mathf.Min(3.53f,r)+.402f*Mathf.Max(0,r-3.53f):
                -15.691f-.851f*Mathf.Min(4.429f,r)+1.129f*Mathf.Max(0,r-4.429f);
            var v=P(1,0,(i%2==1?.491f:r<4.429f?-.792f:1.14f)+.43f*Mathf.Sin(7.452f*i)).normalized;
            var u=Vector3.Cross(v,Y);
            var a=Rooted(x,z+.688f*Mathf.Sin(2.354f*i),0);
            y.Brush(Leaf.Chaff,a,u*(.866f+.331f*Mathf.Sin(i)),v*1.208f,
                i%3==0?"ab9962":"c3a873",0,0,Y,drape:true);
            for(int t=0;t<3+(i%4);t++){
                float b0=1.033f*t+2.4368f*i;
                var c=a+v*(.617f*Mathf.Cos(b0*1.472f))+u*(.417f*Mathf.Cos(b0));
                var d=Quaternion.AngleAxis(62*Mathf.Sin(b0*3.11f),Y)*v;
                var l=Vector3.Cross(Y,d)*(.008f+.005f*Mathf.Cos(b0));
                Vector3 Press(Vector3 at,float h)=>P(at.x,Yard.Grade(at.x,at.z)+h,at.z);
                var m=Press(c+d*.111f,.012f);
                var lo=Press(c,.009f);
                var hi=Press(c+d*(.192f+.09f*Mathf.Sin(b0)),.008f);
                y.Facet(lo-l*.44f,lo+l*.44f,m+l,m-l,t%3==0?"a18c55":"77663b",2,1,.916f,true,Y);
                y.Blade(m-l,m+l,hi,"7b6739",true,Y);
            }
            if(i%4!=1)continue;
            var foot=a+u*.146f;
            var bend=foot+v*.034f+Y*.102f;
            var tip=a+v*.841f-u*.078f;tip.y=Yard.Grade(tip.x,tip.z)+.019f;
            y.Hose(new[]{foot-Y*.026f,bend,bend+v*.069f,tip},.011f,"8d7946",4,3,.924f,.433f);
            var b=Vector3.Lerp(bend,tip,.28f);
            var end=tip-u*.218f;end.y=Yard.Grade(end.x,end.z)+.008f;
            y.Blade(b-v*.052f,b+v*.062f,end,"9e8d59",true,Y);
        }
    }
}
}
