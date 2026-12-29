using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void FeedAndTackle(Yard y){
        // They shut the rear doors before finishing the evening feed. The pail
        // lies on its rolled edge, with the handle resting across the floor.
        var m=P(-6.267f,.208f,22.539f);
        var axis=P(.724f,.064f,-.686f).normalized;
        var side=Vector3.Cross(Y,axis).normalized;
        var v=Vector3.Cross(axis,side);
        int sides=Quest2?10:13;
        Casting(y,m,axis,"8b8675",0,sides,
            -.169f,.004f,-.169f,.167f,-.16f,.178f,-.147f,.169f,
            .198f,.211f,.205f,.222f,.221f,.219f,.221f,.21f);
        Casting(y,m,axis,"4d4b42",0,sides,.221f,.21f,.192f,.201f,-.157f,.157f,-.157f,.002f);
        y.Tube(m-axis*.103f,m-axis*.093f,.18f,.181f,"635c47",0,sides,capped:false);
        var hub=m+axis*.148f;
        for(int s=-1;s<=1;s+=2){
            var lug=hub+v*(.199f*s);
            y.Tube(lug,lug+v*(.022f*s),.026f,.023f,"6c6458",0,6);
        }
        y.Hose(new[]{hub+v*.221f,hub+v*.237f-side*.108f,hub-side*.296f+v*.107f,
            hub-side*.34f-v*.074f,hub-side*.217f-v*.159f,hub-side*.093f-v*.198f,hub-v*.214f},
            .0065f,"7d715b",5,0);
        y.ShadePatch(m,.349f,.301f,.77f);
        var spill=P(m.x,.011f,m.z)+axis*.369f-Y*.024f;
        y.Brush(Leaf.Chaff,spill,X*.913f,Z*.768f,"d2b58a",0,0,Y);
        y.Brush(Leaf.Chaff,spill+Y*.0017f+side*.038f,side*.431f,axis*.546f-Y*.035f,"cda979",0,0,Y);
        for(int i=0;i<(Quest2?21:49);i++){
            float a=2.39f*i,r=.0068f*i+.031f;
            var c=spill+P(Mathf.Cos(a)*r,.004f+Mathf.Max(.026f-r*.12f,0),Mathf.Sin(a)*r*.777f);
            var w=P(Mathf.Cos(i),0,Mathf.Sin(i))*.0056f;
            y.Blade(c-w,c+w,c+Vector3.Cross(Y,w)*2.58f+Y*.0026f,i%3==1?"bca171":"917745",true,Y);
        }
        // Stock leans into the bale where the floor is dry. A crimped folded
        // seam runs to a gathered neck, with twine and a worn printed patch.
        void Sack(Vector3 p,float yaw,bool lime,bool label){
            var q=Quaternion.Euler(0,yaw,0);
            Vector3 V(float x,float h,float z)=>p+q*P(x,h,z);
            y.Loft(p,q,new[]{
                new Vector4(.012f,.187f,.115f,0),new Vector4(.054f,.228f,.161f,0),
                new Vector4(.236f,.241f,.161f,-.004f),new Vector4(.398f,.218f,.158f,0),
                new Vector4(.461f,.207f,.117f,.022f),new Vector4(.551f,.071f,.051f,.057f),
                new Vector4(.573f,.048f,.032f,.057f),new Vector4(.633f,.104f,.067f,.058f),
                new Vector4(.646f,.109f,.021f,.06f),new Vector4(.637f,.032f,.006f,.057f)},
                lime?"bcae90":"aa8c64",1,Quest2?7:10,.571f,.0084f,.84f,1.72f);
            y.Tube(V(0,.554f,.057f),V(0,.578f,.057f),.064f,.062f,"796241",2,7,capped:false);
            y.Hose(new[]{V(.207f,.057f,-.041f),V(.241f,.236f,-.031f),
                V(.215f,.389f,-.046f),V(.187f,.47f,-.024f),V(.053f,.561f,.039f)},
                .007f,"897655",4);
            if(label)y.Stamp(lime?Print.Lime:Print.Layer,V(0,.26f,-.169f),q*X*.346f,Y*.184f,"d9c4a1");
            if(p.y<.3f)y.ShadePatch(p,.312f,.26f,.78f);
        }
        Sack(P(-7.477f,.001f,16.721f),-81,true,true);
        Sack(P(-7.533f,.001f,16.117f),-49,true,false);
        y.Interior(3,1);
        Sack(P(4.099f,3.297f,22.895f),71,false,true);
        Sack(P(4.179f,3.297f,22.336f),97,false,false);
        y.Interior(3,2);
        Vector3[] windrows={
            P(-5.293f,.009f,17.873f),P(-6.731f,.009f,16.372f),P(-4.278f,.009f,17.279f),
            P(-6.962f,.009f,23.147f),P(-6.087f,.009f,24.43f),P(-5.579f,.009f,22.971f),
            P(5.078f,.009f,20.591f),P(6.622f,.009f,20.616f),P(6.738f,.009f,18.915f),
            P(4.912f,.009f,21.696f),P(6.115f,.009f,21.837f),P(7.399f,.009f,23.882f),
            P(3.738f,.009f,23.708f),P(4.13f,.009f,24.204f),P(7.503f,.009f,22.413f)};
        for(int j=0;j<windrows.Length;j++){
            var c=windrows[j];
            var r=Quaternion.AngleAxis(j*149,Y);
            y.Brush(Leaf.Chaff,c,r*X*1.749f,r*Z*1.252f,j<6?"baa479":"927850",0,0,Y);
            y.Brush(Leaf.Chaff,c+Y*.00165f,r*Z*1.024f,r*X*.827f,"d9b888",0,0,Y);
            int count=Quest2?3:8;
            for(int k=0;k<count;k++){
                float a=k+j*8.927f;
                var stem=c+P(.693f*Mathf.Cos(a),.0023f,.452f*Mathf.Sin(a*6.331f));
                var w=Quaternion.AngleAxis(a*41.233f,Y);
                y.Blade(stem,stem+w*X*.013f,stem+w*Z*(.127f+Mathf.Sin(a)*.061f)+Y*.012f,
                    strawColor[(j+k)%7],true,Y);
            }
        }
    }
}
}
