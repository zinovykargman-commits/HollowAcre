using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // Continuous surfaces of revolution for castings, bowls and lamp shades.
    // Dimensions are pairs of axial position and radius, in metres.
    static void Casting(Yard y,Vector3 basePt,Vector3 axis,string ink,int tex,int sides,params float[] section){
        int count=section.Length>>1;
        var profile=new Vector4[count];
        for(int j=0;j<count;j++){
            float r=section[j*2+1];
            profile[j]=new Vector4(section[j*2],r,r,0);
        }
        y.Loft(basePt,Quaternion.FromToRotation(Y,axis),profile,ink,tex,sides,1,0,.521f,.691f);
    }

    static void Gauge(Yard y,Vector3 mounting,Vector3 across,Vector3 vertical,float radius,float reading,bool pressure=true){
        var n=Vector3.Cross(vertical,across).normalized;
        var f=mounting+n*(radius*.536f);
        int sides=Quest2?14:18;
        // Black backing cup, rolled nickel bezel and a real needle raised off
        // a calibrated face. Each tank has a different dial reading.
        y.Tube(mounting-n*.024f,f-n*.012f,radius*.946f,radius*1.019f,"393c35",0,sides,capped:false);
        y.Tube(f-n*.015f,f,radius*1.041f,radius,"918672",0,sides,false,.272f,capped:false);
        y.ScaleFace(pressure?Print.Psi:Print.Temp,f,across*radius,vertical*radius,sides);
        float a=(225-270*reading)*Mathf.Deg2Rad;
        var pointer=(across*Mathf.Cos(a)+vertical*Mathf.Sin(a))*radius;
        var w=Vector3.Cross(n,pointer)*.031f;
        var center=f+n*.0041f;
        y.Facet(center-pointer*.289f-w,center-pointer*.289f+w,
                center+pointer*.712f+w*.233f,center+pointer*.712f-w*.233f,"682c21",-1,.5f,.441f,true,n);
        y.Tube(f+n*.002f,f+n*.008f,radius*.087f,radius*.082f,"40362c",-1,7);
    }

    static void Documents(Yard y,Vector3 center,Vector3 u,Vector3 v,Print kind,float width=.234f){
        var outwards=Vector3.Cross(v,u).normalized;
        var r=Quaternion.LookRotation(-outwards,v);
        var h=width*(kind==Print.Service?1.344f:1.288f);
        y.BoxQ(center-outwards*.006f,P(width+.036f,h+.051f,.018f),r,"5b4534",2);
        y.BoxQ(center+outwards*.005f,P(width,h,.007f),r,"c1ad89",0);
        y.Stamp(kind,center+outwards*.0105f,u*width,v*h,"fff9e1",.207f);
        var clip=center+v*(h*.496f)+outwards*.015f;
        y.Press(clip,u*(width*.443f),v*.035f,.004f,.009f,"989478","6f6a53",0);
        y.Tube(clip-u*(width*.178f)+v*.016f,clip+u*(width*.178f)+v*.016f,.008f,.008f,"57594d",0,7);
        y.Hose(new[]{clip-u*.021f,clip-u*.021f+v*.022f,clip+v*.036f,
                     clip+u*.021f+v*.022f,clip+u*.021f},.003f,"827c68",4);
        // Stubby carpenter's pencil snagged under the clip.
        var pen=clip-u*(.371f*width)+outwards*.011f;
        y.Tube(pen+v*.003f,pen+u*.139f-v*.002f,.0041f,.0041f,"9a5d30",0,5);
        y.Tube(pen+u*.139f-v*.002f,pen+u*.153f-v*.0024f,.0041f,.001f,"d4b478",0,5);
    }

    static void PlantLamp(Yard y,Vector3 p,Vector3 axis,float length,float supportY,string shade,bool oneTube=false){
        var span=Vector3.Cross(Y,axis);
        var rotate=Quaternion.LookRotation(span,Y);
        string shell="6b6b59";
        y.BoxQ(p+Y*.093f,P(length+.163f,.097f,.227f),rotate,shell,3);
        for(int k=-1;k<=1;k+=2){
            var a=p+axis*length*.499f*k;
            var strut=a+Y*.153f;
            y.Rod(strut,P(strut.x,supportY,strut.z),.014f,"444332");
            y.BoxQ(a+Y*.037f,P(.087f,.147f,.257f),rotate,"575d51",0);
            y.BoxQ(p+Y*.051f+span*k*.127f,P(length+.133f,.132f,.035f),rotate*Quaternion.Euler(-31*k,0,0),"8d896e",0);
            Vector3 tube=p+span*k*.051f;
            bool lit=k==1||!oneTube;
            y.Tube(tube-axis*length*.461f,tube+axis*length*.461f,.024f,.024f,lit?shade:"817d69",-1,8,false,lit?1.14f:.5f);
        }
        for(int i=0;i<4;i++){
            var a=p+axis*((i/3f-.5f)*length*.848f);
            y.Hose(new[]{a+span*.151f+Y*.069f,a+span*.136f-Y*.052f,a-span*.136f-Y*.052f,a-span*.151f+Y*.069f},
                .0061f,"484633",4);
        }
        y.Halo(p-Y*.06f,.87f,shade,oneTube?.12f:.176f);
    }

    static void Drain(Yard y,Vector3 bottom,Vector3 axis,float len,float width,int slots) {
        var across=Vector3.Cross(Y,axis);
        var q=Quaternion.LookRotation(across,Y);
        y.BoxQ(bottom,P(len,.014f,width),q,"484a3f",0,step:2.219f);
        y.Plane(bottom+Y*.008f,axis*(len-.043f),across*(width-.042f),"1f211a");
        float span=(len-.093f)/slots;
        for(int j=0;j<slots;j++){
            var v=bottom+Y*.009f+axis*((j+.5f-slots*.5f)*span);
            y.Plane(v,axis*(span*.533f),across*(width-.035f),j%9==2?"5c5649":"81806d",0,.621f,.47f);
        }
        y.Plane(bottom+Y*.0101f,axis*(len-.024f),across*.02f,"514f42",0);
        for(int s=-1;s<=1;s+=2){
            y.BoxQ(bottom+across*(width*.475f*s)+Y*.009f,P(len,.014f,.026f),q,"6a6954",0,step:2.112f);
            y.Plane(bottom+Y*.011f+axis*(len*.47f*s),axis*.024f,across*(width-.021f),"564b38",0);
        }
    }
}
}
