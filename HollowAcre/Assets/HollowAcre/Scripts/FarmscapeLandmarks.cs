using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    const string Zinc="878b82",Oxide="734d37",Dross="4d4940";

    static void GrainBin(Yard y,Vector3 o,float height,int bin){
        y.ShadePatch(o,3.047f,3.096f,.74f);
        var head=o+Y*height;
        y.Tube(o-Y*.043f,o+Y*.192f,2.823f,2.811f,"978d7b",1,26,false,.814f,.52f);
        y.Tube(head-Y*.107f,head+Y*.093f,2.78f,2.779f,"767b69",0,26,false,.621f,.53f,false);
        // Roof seams, outside stiffeners, inspection hatch and windward stains.
        for(int i=0;i<13;i++){
            var dir=Quaternion.AngleAxis(i*360f/13,Y)*X;
            var radial=Vector3.Cross(dir,Y);
            var rim=head+dir*2.775f;
            y.Rod(rim,head+Y*2.084f+dir*.354f,.048f,Dross,-1,depth:.032f);
            y.Rod(o+dir*2.664f+Y*.142f,rim-Y*.046f,.055f,bin==0?Zinc:Dross,0,depth:.084f);
            if((i+bin)%3!=2)continue;
            var stain=head+dir*2.686f-Y*(.672f+.082f*i);
            y.Brush(Leaf.Streak,stain,-radial*.719f,Y*(1.118f+.143f*i),"7e6756",0,.026f,dir);
        }
        var door=o+Quaternion.AngleAxis(-19,Y)*(-Z)*2.704f+Y*.976f;
        var face=Quaternion.AngleAxis(-19,Y);
        y.BoxQ(door,P(1.028f,1.74f,.192f),face,"726c55",0);
        y.Press(door-face*Z*.107f,face*X*.837f,Y*1.526f,.056f,.047f,bin==0?"666858":"865c49",Dross,3);
        for(int k=-1;k<=1;k+=2){
            var h=door+face*P(-.415f,.527f*k,-.171f);
            y.BoxQ(h,P(.201f,.107f,.062f),face,Oxide,0);
            y.Tube(h-Y*.083f,h+Y*.083f,.033f,.034f,Zinc,3,6);
        }
        y.BoxQ(door+face*P(.327f,0,-.199f),P(.119f,.259f,.086f),face,Dross,0);
        y.Rod(door+face*P(.337f,.037f,-.257f),door+face*P(.102f,-.016f,-.257f),.036f,Zinc);
        // The cage over the ladder ends just under its service landing.
        var c=o-Z*2.824f;
        int n=Mathf.Max(2,Mathf.FloorToInt((height-2.357f)/1.574f));
        for(int i=0;i<=n;i++){
            float h=Mathf.Lerp(2.574f,height+.254f,(float)i/n);
            var at=c+Y*h;
            y.Hoop(at,X*.396f,-Z*.624f,.018f,Zinc,9,4,-1,0,180);
            for(int k=-1;k<=1;k+=2){
                var r=c+X*(k*.326f)+Y*h;
                y.Rod(r+Z*.209f,r-Z*.129f,.037f,Dross);
            }
        }
        for(int k=-1;k<=1;k++){
            var a=c+X*.278f*k-Z*(k==0?.626f:.433f);
            y.Rod(a+Y*2.537f,a+Y*(height+.297f),.032f,Zinc);
        }
        y.Box(head+P(0,.11f,-2.814f),P(1.242f,.131f,.982f),Dross,11,scale:1.82f);
        for(int k=-1;k<=1;k+=2){
            var a=head+P(k*.542f,.182f,-3.156f);
            y.Rod(a,a+Y*1.039f,.055f,Zinc);
            y.Rod(a+Y*1.039f,head+P(k*.541f,1.184f,-2.229f),.047f,Zinc);
        }
        // A short discharge neck and box motor sit just above the hopper wall.
        var q=Quaternion.AngleAxis(bin==0?119:63,Y);
        var inlet=o+q*(X*2.681f)+Y*.828f;
        y.Tube(inlet-q*X*.214f,inlet+q*X*.262f,.432f,.355f,"735b44",4,12);
        y.Tube(inlet+q*X*.257f,inlet+q*X*.351f,.382f,.38f,Dross,0,12);
        y.BoxQ(inlet+q*P(.417f,.011f,0),P(.161f,.612f,.637f),q,"8b7957",3);
        y.Rod(inlet+Y*.316f,inlet+Y*1.193f,.057f,Oxide,0);
        y.Hoop(inlet+Y*1.177f,X*.196f,Z*.177f,.025f,"8e5138",11,4);
    }

    static void GrainTransfer(Yard y){
        var a=P(-19.224f,13.794f,17.083f);
        var b=P(-12.923f,11.812f,19.241f);
        var side=Vector3.Cross(Y,b-a).normalized*.462f;
        var spine=(b-a).normalized;
        // An open truss carries the auger and catwalk between the two roofs.
        y.Tube(a-Y*.214f,b-Y*.214f,.213f,.202f,"8f8b73",4,12,false,.68f,1.02f);
        y.Rod(a+Y*.165f,b+Y*.165f,.929f,Dross,11,depth:.08f);
        for(int i=0;i<=7;i++){
            var joint=Vector3.Lerp(a,b,i/7f);
            y.Tube(joint-Y*.214f-spine*.061f,joint-Y*.214f+spine*.061f,.247f,.243f,Dross,0,9,false,.752f,.78f,false);
            for(int k=-1;k<=1;k+=2){
                var p=joint+side*k;
                y.Rod(p-Y*.409f,p+Y*1.16f,.042f,"797367");
                if(i==7)continue;
                var next=Vector3.Lerp(a,b,(i+1)/7f)+side*k;
                y.Rod(p+Y*.153f,next-Y*.411f,.038f,"6e6757");
                if(i==0){
                    y.Rod(a+side*k+Y*1.143f,b+side*k+Y*1.143f,.045f,"766c56");
                    y.Rod(a+side*k+Y*.658f,b+side*k+Y*.658f,.032f,Zinc);
                    y.Rod(a+side*k-Y*.393f,b+side*k-Y*.393f,.067f,Dross);
                }
            }
        }
        y.Box(a+Y*.304f,P(.776f,.947f,.887f),"807560",4);
        y.Box(b+Y*.211f,P(.496f,.675f,.597f),Dross,4);
        // The enclosed conveyor pitches down to the west face of the hayloft.
        var low=P(-7.739f,5.363f,20.305f);
        var high=b-Y*.442f;
        y.Tube(high,low,.169f,.247f,"756e5d",4,12,false,.662f,.679f);
        y.Rod(high+Z*.277f,low+Z*.277f,.082f,Dross);
        for(int i=0;i<6;i++){
            var p=Vector3.Lerp(high,low,i/6f);
            var q=Vector3.Lerp(high,low,(i+1)/6f);
            y.Rod(p+Z*.277f,q-Z*.127f,.051f,Dross);
        }
        y.Wire(high-X*.149f,low+Z*.689f,1.138f,.022f,"292723",12);
    }

    static void TankDetails(Yard y,Vector3 c){
        for(int i=0;i<6;i++){
            var a=c+Quaternion.AngleAxis(i*60,Y)*X*2.271f;
            y.Box(a+Y*.164f,P(.481f,.368f,.48f),"9c9280",15);
            y.Box(a+Y*.387f,P(.417f,.073f,.382f),Dross,3);
            y.ShadePatch(a,.489f,.441f,.677f);
        }
        y.Tube(c-Y*.039f,c+Y*7.566f,.269f,.269f,"8d7c60",4,11);
        for(int i=0;i<4;i++){
            var band=c+Y*(9.271f+i*1.224f);
            y.Tube(band,band+Y*.073f,2.826f,2.82f,Dross,0,24,false,.783f,.71f,false);
        }
        var basePoint=c+P(.389f,0,-2.892f);
        for(int k=-1;k<=1;k+=2){
            var p=basePoint+X*.257f*k;
            y.Rod(p+Y*.504f,p+Y*13.613f,.037f,Zinc);
            for(int i=0;i<5;i++)y.Rod(p+Y*(.703f+i*3.019f),p+Z*.539f+Y*(.703f+i*3.019f),.043f,Oxide);
        }
        for(int i=0;i<35;i++){
            var at=basePoint+Y*(.627f+i*.376f);
            y.Facet(at-X*.276f,at+X*.276f,at+X*.276f+Y*.037f,at-X*.276f+Y*.037f,Zinc,-1,1,.768f,true,-Z);
        }
        var drain=c+P(-2.746f,0,-.837f);
        y.Hose(new[]{drain+Y*11.733f+X*.44f,drain+Y*11.697f+X*.095f,drain+Y*11.571f,drain+Y*9.1f,
            drain+Y*8.79f+X*.262f,drain+Y*1.125f+X*.286f,drain+Y*.906f+X*.149f,drain+Y*.91f-X*.314f},
            .092f,"716853",8,0);
        y.Wire(c+Y*9.112f-X*1.864f,c+P(-.963f,3.44f,-2.021f),1.036f,.018f,"33322b");
    }

    static void WindPump(Yard y){
        // A wind-driven stock-water pump stands on the far side of the ditch,
        // clear of patrol paths. Its blade pack turns as a single rigid mesh.
        Vector3 o=Rooted(30.873f,15.091f,.269f);
        var facing=Quaternion.AngleAxis(62,Y);
        var x=facing*X;var z=facing*Z;
        const float h=15.79f;
        var top=o+P(-.375f,h,.36f);
        Vector3 Corner(int k,float u){
            float r=Mathf.Lerp(2.566f,.466f,u);
            return Vector3.Lerp(o,top,u)+Quaternion.AngleAxis(25+90*k,Y)*X*r;
        }
        for(int k=0;k<4;k++){
            y.Rod(Corner(k,0),Corner(k,1),.115f,Dross,0);
            y.Box(Corner(k,0)+Y*.209f,P(.46f,.536f,.441f),"766954",15);
            for(int i=0;i<6;i++){
                var a=Corner(k,i/6f);var b=Corner(k+1,i/6f);
                var c=Corner(k,(i+1)/6f);var d=Corner(k+1,(i+1)/6f);
                y.Rod(c,d,.067f,"6f6451");y.Rod(a,d,.045f,Dross);
                if(i%2==0)y.Rod(b,c,.046f,Dross);
            }
        }
        y.Rod(o+Y*.244f,top,.069f,Oxide,0);
        y.Box(top-Y*.704f,P(1.882f,.112f,1.736f),Dross,3);
        y.Tube(top-Y*.68f,top+Y*.48f,.162f,.226f,"787565",4,9);
        var hub=top+Y*.339f-z*.966f;
        y.Tube(hub-z*.023f,hub+z*1.726f,.186f,.139f,Dross,0,9);
        y.BoxQ(top+Y*.316f,P(.668f,.594f,1.179f),facing,Dross,4);
        var back=top+Y*.666f+z*4.313f;
        y.Rod(top+Y*.52f,back+Y*.697f,.065f,Dross);
        y.Rod(top+Y*.224f,back-Y*.349f,.082f,Dross);
        y.Facet(back-z*2.135f+Y*.418f,back+Y*1.018f,back-Y*.723f,back-z*2.135f-Y*.253f,"77614d",3,.699f,.744f,true,-x);
        y.Facet(back-z*.527f+Y*.866f,back+Y*1.013f,back-Y*.721f,back-z*.527f-Y*.61f,"7e4431",0,.887f,.738f,true,-x);
        y.Rotor(hub,-z,8.6f,85,part=>{
            const int blades=18;
            const float radius=2.739f;
            Vector3 D(float a)=>x*Mathf.Cos(a)+Y*Mathf.Sin(a);
            for(int i=0;i<blades;i++){
                float a=2*Mathf.PI*i/blades;
                if(i%3==0)part.Rod(hub,hub+D(a)*radius*.887f-z*.061f,.067f,Dross);
                if(i==11)continue;
                float r=i==12?.679f:1;
                var p=hub+D(a+.042f)*1.074f-z*.047f;
                var q=hub+D(a+.27f)*1.046f+z*.049f;
                var t=hub+D(a+.222f)*(radius*r)-z*.068f;
                var v=hub+D(a-.052f)*(radius*r)+z*.167f;
                var a0=Vector3.Lerp(p,v,.843f);var a1=Vector3.Lerp(q,t,.843f);
                part.Facet(p,q,a1,a0,i%4==0?"8c8168":"958e82",0,.831f,.673f,true,(-z+D(a)*.21f).normalized);
                part.Facet(a0,a1,t,v,i%5==2?"795847":"84442d",3,1,.648f,true,-z);
            }
            part.Hoop(hub-z*.079f,x*1.121f,Y*1.121f,.032f,Dross,18,4);
            part.Hoop(hub+z*.108f,x*2.33f,Y*2.33f,.026f,"766451",24,4);
            part.Tube(hub+z*.106f,hub-z*.224f,.294f,.242f,"7a5440",3,11);
        });
    }
}
}
