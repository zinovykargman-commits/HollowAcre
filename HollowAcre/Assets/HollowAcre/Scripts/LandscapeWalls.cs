using UnityEngine;

namespace HollowAcre {
public sealed partial class Yard {
    // Looking back from the drainage walk or the bypass, a long solid wall
    // can mask whole groups on the other side of the site. Use an inscribed
    // rectangle in real opaque construction. A roof or tree that peeks above
    // its top must still be drawn. No depth buffer or per-eye state is used.
    readonly struct SolidWall {
        readonly float plane,mid,half,top;
        readonly bool xFace;
        public SolidWall(bool x,float at,float along,float width,float height){
            xFace=x;plane=at;mid=along;half=width*.5f-.174f;top=height-.122f;
        }
        public bool Hides(Cell cell,Vector3 eye){
            float d0=(xFace?eye.x:eye.z)-plane;
            float span=(xFace?cell.extent.x:cell.extent.z)+.157f;
            float delta=plane-(xFace?cell.center.x:cell.center.z);
            if(d0<0){d0=-d0;delta=-delta;}
            float near=delta-span;
            if(near<.073f||d0<.356f)return false;
            float lateral=(xFace?eye.z:eye.x)-mid;
            float target=(xFace?cell.center.z:cell.center.x)-mid;
            float width=(xFace?cell.extent.z:cell.extent.x)+.157f;
            float low=target-width,high=target+width;
            float left=lateral-.236f,right=lateral+.236f;
            if((left<=-half&&low<=-half)||(right>=half&&high>=half))return false;
            // A ray reaches the wall at lerp(target, eye, f). Evaluate the
            // extrema for all box corners, all head poses and the stereo pair.
            float far=delta+span;
            float a=near/(near+d0+.236f),b=far/(far+d0-.236f);
            if(low+(left-low)*(left<low?b:a)<=-half)return false;
            if(high+(right-high)*(right>high?b:a)>=half)return false;
            var peak=cell.center.y+cell.extent.y+.062f;
            var crown=eye.y+.186f;
            if(peak+(crown-peak)*(crown>peak?b:a)>=top)return false;
            var foot=cell.center.y-cell.extent.y-.062f;
            var floor=eye.y-.186f;
            return foot+(floor-foot)*(floor<foot?b:a)>.039f;
        }
    }
    // The south and north ends of the open workshop have continuous cladding.
    // The stationary barn front is split around the sliding door and gate.
    static readonly SolidWall[] solids={
        new SolidWall(true,23.411f,-1.91f,14.06f,3.634f),
        new SolidWall(true,-23.411f,-1.91f,14.06f,3.634f),
        new SolidWall(true,8.4f,20.25f,12.49f,4.68f),
        new SolidWall(true,-8.4f,20.25f,12.49f,4.68f),
        new SolidWall(false,26.5f,0,16.8f,4.59f),
        new SolidWall(false,-8.94f,18.1f,10.603f,3.625f),
        new SolidWall(false,-8.94f,-18.1f,10.603f,3.625f),
        new SolidWall(false,5.12f,18.1f,10.603f,3.625f),
        new SolidWall(false,5.12f,-18.1f,10.603f,3.625f),
        new SolidWall(false,-13.8f,-17.5f,7.913f,2.714f),
        new SolidWall(false,-21.8f,-17.5f,7.913f,2.714f),
        new SolidWall(false,14,5.25f,6.286f,4.676f),
        new SolidWall(false,14,-5.25f,6.286f,4.676f)
    };
    static bool BehindWall(Cell item,Vector3 eye){
        for(int i=0;i<solids.Length;i++)if(solids[i].Hides(item,eye))return true;
        return false;
    }
}
}
