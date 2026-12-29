using UnityEngine;
using System.Collections.Generic;

namespace HollowAcre {
public enum Leaf {
    Straw, Bend, Rush, Dock, Maize, Corn, Hedge, Twig,
    Vine, MeshWire, Feathers, Chaff, Boot, Leak, Streak, Pressed
}
public sealed partial class Yard {
    static Texture2D thicket;
    static Material coverMaterial;
    readonly Dictionary<int,Batch> brushwork=new Dictionary<int,Batch>();

    Batch BrushBatch(Vector3 p){
        int k=p.z<-60?-1:Mathf.Clamp(Mathf.FloorToInt((p.x+30f)/15f),0,3)+
            4*Mathf.Clamp(Mathf.FloorToInt((p.z+30f)/15f),0,3);
        if(roomPass>0)k=32+roomPass;
        if(!brushwork.TryGetValue(k,out var batch))brushwork.Add(k,batch=new Batch());
        return batch;
    }
    // Curved plant strips belong to a fixed patch of terrain, never to the view.
    // The outer mips have an eight-pixel colour guard all around each tile.
    public void Brush(Leaf tile,Vector3 p,Vector3 u,Vector3 v,string tint,float sway=0,
                      float arc=0,Vector3 n=default,float baseShade=1,float lift=0,bool drape=false){
        var batch=BrushBatch(p);
        var color=Pigment(tint,.76f);
        int id=(int)tile;
        int cols=Mathf.Abs(arc)>.0001f?2:1;
        var front=Vector3.Cross(v,u).normalized;
        if(n==default)n=front;
        int start=batch.p.Count;
        for(int j=0;j<=1;j++)for(int i=0;i<=cols;i++){
            float t=i/(float)cols;
            var w=p+u*(t-.5f)+v*(j-.5f)+front*(i==1&&cols==2?arc:0);
            if(drape)w.y=Grade(w.x,w.z)+.0076f;
            Vector3 face=(n+front*.053f+(i*2-cols)*u.normalized*arc).normalized;
            Vector3 uv=new Vector3(((id%4)+.0175f+t*.965f)*.25f,1-((id/4)+.0175f+(1-j)*.965f)*.25f,j*sway);
            Point(batch,w,face,color,uv);
            int at=batch.b.Count-1;
            var col=batch.b[at];
            float f=j==0?baseShade:1;
            batch.b[at]=new Vector4((col.x+lift)*f,(col.y+lift)*f,(col.z+lift)*f,col.w);
            if(j==1||i==cols)continue;
            int a=start+i;
            batch.tri.Add(a);batch.tri.Add(a+cols+1);batch.tri.Add(a+1);
            batch.tri.Add(a+1);batch.tri.Add(a+cols+1);batch.tri.Add(a+cols+2);
        }
    }
    void FinishBrushwork(){
        if(brushwork.Count==0)return;
        if(!coverMaterial){
            if(!thicket)thicket=Page("Thicket");
            if(!thicket){Debug.LogError("Missing thicket atlas");return;}
            var shader=Resources.Load<Shader>("Shaders/Brush");
            #if ACRE_QA
            if(!shader){
                Debug.LogWarning("HA_BRUSH_PLAYER Older QA assets, brush disabled");
                brushwork.Clear();return;
            }
            #endif
            if(!shader)throw new System.InvalidOperationException("Missing brush shader");
            coverMaterial=new Material(shader){name="Bank and verge",enableInstancing=true,mainTexture=thicket};
        }
        foreach(var pair in brushwork){
            var mesh=pair.Value.Bake(root,"Verge "+pair.Key,coverMaterial);
            RegisterStatic(pair.Key>32?pair.Key-32:0,mesh);
            triangles+=pair.Value.tri.Count/3;batches++;
        }
        brushwork.Clear();
    }
}
}
