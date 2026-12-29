"""Bake area-light visibility and ambient contact from the two actual Unity scenes.
Requires Python 3, numpy, scipy and embreex. Set ACRE_BAKE=1 for a QA player capture,
then run python relight.py <capture directory> [Depot Grounds]. All units are metres.
"""
import sys,time,struct
from pathlib import Path
import numpy as np
from scipy.ndimage import gaussian_filter
from embreex import rtcore_scene,mesh_construction
out=Path(__file__).resolve().parents[1]/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Art'
def light(folder,name):
    t=time.time(); inside=name=='Depot'
    rng=np.random.default_rng(323)
    with open(folder/(name+'.dat'),'rb') as f:
        def values(n):
            count=struct.unpack('<i',f.read(4))[0]
            return np.fromfile(f,dtype='<f4',count=count*n).reshape(-1,n)
        quads=values(9).reshape(-1,3,3)
        lights=values(5)
        tri=np.fromfile(f,dtype='<f4').reshape(-1,3,3)
    norm=lambda x:np.linalg.norm(x,axis=-1)
    scene=rtcore_scene.EmbreeScene()
    geo=mesh_construction.TriangleMesh(scene,tri)
    def cast(o,d):return scene.run(np.ascontiguousarray(o,'f4'),np.ascontiguousarray(d,'f4'),query='DISTANCE')
    width=1536 if inside else 2048
    density=42. if inside else 18.
    lengths=norm(quads[:,1:])
    factor=np.where((abs(quads[:,0,0])<2.65)&(quads[:,0,2]<-74.)&(quads[:,0,2]>-78.3)&(quads[:,0,1]<1.82),1.9,1.) if inside else np.where(np.max(np.abs(quads[:,0,[0,2]]),axis=1)>23.,.52,1.)
    while True:
        dim=np.maximum(3,np.round(lengths*density*factor[:,None]).astype('i4')+1)
        xy=np.zeros(dim.shape,'i4');x=y=h=0
        for k in np.argsort(-dim[:,1]):
            w1,h1=dim[k]
            if x+w1>width:x=0;y+=h;h=0
            xy[k]=x,y
            x+=w1;h=max(h,h1)
        if y+h<=width and dim.max()<=width:break
        density*=.95
    height=y+h
    print(name,len(quads),'planes',len(tri),'triangles',width,height,'at',round(density,1),'px/m',flush=True)
    image=np.full((height,width),1.,'f4')
    def calculate(ids):
        # Two-dimensional charts never sample beyond a face. Inset the ray origins
        # slightly from shared vertices so that a face cannot intersect itself.
        p=[];normal=[];flat=[]
        for k in ids:
            (x,z),(a,b)=xy[k],dim[k]
            center,u,v=quads[k]
            normal_ = np.cross(u,v);normal_/=max(.00001,norm(normal_))
            U,V=np.meshgrid(np.linspace(-.5,.5,a,dtype='f4'),np.linspace(-.5,.5,b,dtype='f4'))
            pt=(center+U.reshape(-1,1)*u*(1-min(.3,.027/lengths[k,0]))+V.reshape(-1,1)*v*(1-min(.3,.027/lengths[k,1])))
            ix,iz=np.meshgrid(np.arange(x,x+a),np.arange(z,z+b))
            flat.append((iz*width+ix).ravel())
            p.append(pt+normal_*.012)
            normal.append(np.broadcast_to(normal_,pt.shape))
        p=np.concatenate(p);n=np.concatenate(normal);flat=np.concatenate(flat)
        ao=np.zeros(len(p),'f4')
        samples=26 if inside else 14
        # Deterministic cosine-weighted hemisphere rotated onto surface normals.
        for k in range(samples):
            z=-1+(k+.5)*2/samples
            a=k*2.39996323
            b=np.sqrt(1-z*z)
            d=n+np.array([np.sin(a)*b,z,np.cos(a)*b],dtype='f4')
            d/=np.maximum(norm(d)[:,None],1.e-6)
            dist=cast(p,d)
            ao+=np.exp(-dist*(1.85 if inside else 1.29))*.75+np.exp(-dist*9.3)*.25
        ao=np.clip(1-ao/samples,.025,1.)**1.72
        total=np.full(len(p),.098 if inside else .052,'f4')
        lit=total.copy()
        for x,y,z,power,r2 in lights:
            src=np.array((x,y,z),'f4')
            ray=src-p
            sq=np.sum(ray*ray,axis=1)
            facing=np.sum(n*ray,axis=1)
            idx=np.flatnonzero((sq<r2)&(facing>0))
            if not len(idx):continue
            weight=power*(1-sq[idx]/r2)**2*(.11+.89*np.minimum(1,(facing[idx]+.14)/np.sqrt(.035+sq[idx])))/(.71+sq[idx]*(.26 if inside else .344))
            vis=0.
            samples=8 if inside else 4
            for j in range(samples):
                a=j*2.39996323;r=.16*np.sqrt((j+.25)/samples)
                vec=ray[idx]+np.array([(2.52 if inside else 1)*r*np.cos(a),.02,r*np.sin(a)],'f4')
                vis=vis+(cast(p[idx],vec)>.966)
            total[idx]+=weight
            lit[idx]+=weight*(.081+.919*vis/samples)
        if not inside:
            sun=np.array([-.39,.304,.774],dtype='f4');sun/=norm(sun)
            w=np.maximum(0,n@sun)*.124
            total+=w
            lit+=w*np.where(cast(p,np.broadcast_to(sun,p.shape))>40,1.,.13)
        image.ravel()[flat]=np.maximum(.075,(.22+ao*.78)*(lit/total)**.764)
    ids=[];pixels=0
    for k,(a,b) in enumerate(dim):
        ids.append(k);pixels+=a*b
        if pixels>=206000:calculate(ids);pixels=0;ids=[]
    if ids:calculate(ids)
    for k in range(len(dim)):
        (x,z),(w,h)=xy[k],dim[k]
        part=image[z:z+h,x:x+w]
        if w+h>=11:part[:]=gaussian_filter(part,.775,mode='nearest')
    image[0,0]=1.
    with open(out/(name+'.bytes'),'wb') as f:
        f.write(struct.pack('<iii',width,height,len(quads)))
        for i,(p,_,_) in enumerate(quads):f.write(struct.pack('<3f4H',*p,*xy[i],*dim[i]))
        f.write(np.clip(np.rint(image*255),0,255).astype('u1').tobytes())
    print(name,'finished',round(time.time()-t,1),'seconds, average',round(float(image.mean()),3),flush=True)
if __name__=='__main__':
    for what in (sys.argv[2:] or ['Depot','Grounds']):light(Path(sys.argv[1]),what)
