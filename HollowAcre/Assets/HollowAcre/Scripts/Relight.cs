using UnityEngine;
using System.Collections.Generic;
using System.IO;
namespace HollowAcre {
public sealed partial class Yard {
    struct Face {public Batch b;public Vector3 mid,u,v;public int start,a,d;}
    readonly List<Face> cards=new List<Face>();
    #if ACRE_QA
    void Geometry(string file){
        if(System.Environment.GetEnvironmentVariable("ACRE_BAKE")!="1")return;
        Directory.CreateDirectory(Review.Dir);
        using(var w=new BinaryWriter(File.Create(Path.Combine(Review.Dir,file+".dat")))){
            void V(Vector3 p){w.Write(p.x);w.Write(p.y);w.Write(p.z);}
            w.Write(cards.Count);
            foreach(var card in cards){V(card.mid);V(card.u);V(card.v);}
            w.Write(lamps.Count);
            foreach(var l in lamps){V(l.pos);w.Write(Vector3.Dot(l.rgb,new Vector3(.3f,.58f,.12f)));w.Write(l.r2);}
            foreach(var batch in map.Values){
                foreach(var k in batch.tri)V(batch.p[k]);
            }
        }
        Debug.Log("HA_CHART_SOURCE "+file+" "+cards.Count);
    }
    #endif
    public void Transfer(Vector3 at,Vector3 u,Vector3 v,int x,int y,int w,int h,string tint="ffffff"){
        var batch=Choose(at);
        int start=batch.p.Count;
        int a=Mathf.Max(1,Mathf.CeilToInt(u.magnitude/.224f)),d=Mathf.Max(1,Mathf.CeilToInt(v.magnitude/.224f));
        var normal=Vector3.Cross(v,u).normalized;
        var ink=Pigment(tint,.84f);
        for(int j=0;j<=d;j++)for(int i=0;i<=a;i++){
            float h0=i/(float)a,h1=j/(float)d;
            Vector3 p=at+u*(h0-.5f)+v*(h1-.5f);
            Point(batch,p,normal,ink,new Vector3((x+1+(w-2)*h0)/2048f,1-(y+1+(h-2)*(1-h1))/2048f,-2));
            if(i==a||j==d)continue;
            int id=start+i+j*(a+1);
            batch.tri.Add(id);batch.tri.Add(id+a+1);batch.tri.Add(id+1);
            batch.tri.Add(id+1);batch.tri.Add(id+a+1);batch.tri.Add(id+a+2);
        }
    }
    Material BindLighting(){
        string file=root.name.StartsWith("01 /")?"Depot":root.name.StartsWith("02 /")?"Grounds":root.name.StartsWith("03 /")?"LowWater":null;
        if(file==null)return Art.world;
        byte[] raw=null;
        #if ACRE_QA
        Geometry(file);
        string folder=System.Environment.GetEnvironmentVariable("ACRE_ART");
        if(!string.IsNullOrEmpty(folder)&&File.Exists(Path.Combine(folder,file+".bytes")))
            raw=File.ReadAllBytes(Path.Combine(folder,file+".bytes"));
        #endif
        if(raw==null){
            var asset=Resources.Load<TextAsset>("Art/"+file);
            if(!asset)return Art.world;
            raw=asset.bytes;Resources.UnloadAsset(asset);
        }
        using(var r=new BinaryReader(new MemoryStream(raw))){
            int width=r.ReadInt32(),height=r.ReadInt32(),count=r.ReadInt32(),bound=0;
            for(int i=0;i<count;i++){
                var center=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                int x=r.ReadUInt16(),y=r.ReadUInt16(),w=r.ReadUInt16(),h=r.ReadUInt16();
                if(i>=cards.Count||w==0)continue;
                var f=cards[i];
                if((center-f.mid).sqrMagnitude>.000004f)continue;
                var b=f.b;
                if(b.chart==null)b.chart=new List<Vector2>(new Vector2[b.p.Count]);
                for(int row=0;row<=f.d;row++)for(int k=0;k<=f.a;k++)
                    b.chart[f.start+row*(f.a+1)+k]=new Vector2((x+.5f+(w-1)*(k/(float)f.a))/width,(y+.5f+(h-1)*(row/(float)f.d))/height);
                bound++;
            }
            cards.Clear();
            var mask=new Texture2D(width,height,TextureFormat.R8,false,true){name=file+" irradiance",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            mask.SetPixelData(raw,0,(int)r.BaseStream.Position);mask.Apply(false,true);
            var m=new Material(Art.world);m.SetTexture("_Contact",mask);
            Debug.Log("HA_BAKE "+file+" "+bound+"/"+count);return m;
        }
    }
}
}
