"""Bake station-only contact and spill data from a geometry export.

Run from work using Python 3 with numpy, scipy and embreex available.
    python Authoring/LowWaterSilt.py <directory holding LowWater.dat> [output directory]
"""
from pathlib import Path
import sys,struct
import numpy as np
sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'ArtTools'))
from scipy.ndimage import gaussian_filter
from embreex import rtcore_scene,mesh_construction

def bake(folder,destination):
    with open(folder/'LowWater.dat','rb') as f:
        for step in [9,5]:
            n=struct.unpack('<i',f.read(4))[0]
            f.seek(step*4*n,1)
        geo=np.fromfile(f,dtype='<f4').reshape(-1,3,3)
    width=1024
    scale=width/64
    origin=(np.arange(width,dtype='f4')+.5)/scale-32
    x,z=np.meshgrid(origin,origin)
    within=(abs(x)<23)&(z>-24)&(z<26)
    rng=np.random.default_rng(1937098)
    # Contact through the flood is strongest directly below a fixed object.
    # Trace oblique, short shadow rays at the lip of the slab, never against
    # a live character. The relief remains fixed while the tide recedes.
    points=np.stack((x[within],np.full_like(x[within],.026),z[within]),axis=1)
    scene=rtcore_scene.EmbreeScene()
    mesh=mesh_construction.TriangleMesh(scene,geo)
    contact=np.zeros(points.shape[0],dtype='f4')
    for k in range(12):
        a=k*2.399963
        cast=np.array([np.cos(a),.26+.47*((k%4)/3),np.sin(a)],dtype='f4')
        rays=np.ascontiguousarray(np.broadcast_to(cast,points.shape))
        hit=scene.run(points,rays,query='DISTANCE')
        contact+=(np.exp(-hit*3.21)+.6*np.exp(-hit*8.9))/12
    def field(sd):
        m=gaussian_filter(rng.standard_normal(x.shape,dtype='f4'),sd)
        return m/max(m.std(),1.e-4)
    grain,banks,scree=field(.57),field(8.7),field(2.13)
    ao=np.ones(x.shape,'f4')
    ao[within]=np.exp(-contact*2.12)
    ao*=.866+.041*grain+.057*banks+.032*scree
    stain=np.zeros_like(ao)
    def mark(image,cx,cz,rx,rz,power,angle=0):
        edge=max(rx,rz)*1.9+.103
        ax=origin.searchsorted(cx-edge);bx=origin.searchsorted(cx+edge)
        az=origin.searchsorted(cz-edge);bz=origin.searchsorted(cz+edge)
        region=np.s_[az:bz,ax:bx]
        dx=x[region]-cx;dz=z[region]-cz
        u=(dx*np.cos(angle)-dz*np.sin(angle))/rx
        v=(dx*np.sin(angle)+dz*np.cos(angle))/rz
        weight=np.clip(1.064-u*u-v*v,0.,1.)**.74
        image[region]+=weight*power
    def drop(px,pz,radius,amount=1,oblique=1,angle=0):
        mark(stain,px,pz,radius,radius*oblique,amount,angle)
        mark(ao,px,pz,radius*1.41,radius*oblique*1.29,-.21*amount,angle)
    def dragged(path,width=.25,density=.56):
        for start,end in zip(path,path[1:]):
            a=np.asarray(start);segment=np.asarray(end)-a
            length=np.linalg.norm(segment)
            angle=np.arctan2(segment[0],segment[1])
            side=np.array([segment[1],-segment[0]])/max(length,.0001)
            for i in range(int(length*23)):
                progress=rng.random()
                spill=a+progress*segment
                f=rng.normal(0,.41*width)
                t=spill+side*f
                value=density*(.4+rng.random())
                drop(t[0],t[1],rng.uniform(.026,.123),value,2.47,angle)
            for j in range(int(length*9)):
                t=a+rng.random()*segment+side*rng.normal(0,.976*width)
                drop(*t,rng.uniform(.021,.061),rng.uniform(.175,.884),1.38,angle)
    def source(px,pz,w,depth):
        drop(px,pz,w,.54,1.21)
        for k in range(17):
            a=rng.uniform(-np.pi,np.pi)
            d=rng.uniform(.138,1.42)*w
            x1=px+d*np.cos(a);z1=pz+d*np.sin(a)
            drop(x1,z1,w*rng.uniform(.137,.65),depth,1.429,a)
        for j in range(31):
            dx,dz=rng.normal(0,w*1.448,2)
            drop(px+dx,pz+dz,rng.uniform(.022,.088),depth*.94,1.314)
    # Three different traces. The haul passes a torn boot. Voss and Hale
    # retreated independently, leaving uneven trails to their hiding places.
    dragged([(-8.77,6.88),(-7.28,6.37),(-6.68,5.28)],.31,.535)
    source(-6.68,5.28,.49,.58)
    dragged([(-16.64,15.88),(-16.15,16.38),(-15.53,17.69),(-14.55,17.16)],.12,.318)
    source(-14.34,17.11,.279,.327)
    dragged([(15.436,15.298),(15.56,16.804),(14.45,17.23),(14.12,17.868)],.134,.388)
    source(14.38,17.887,.329,.38)
    source(10.017,-13.376,.21,.384)
    for px,pz in [(-21.596,-1.09),(21.527,4.77),(8.55,1.19),(2.68,24.475)]:
        source(px,pz,.242,.23)
    # Sludge in the service trench, oil beneath the transformer and a crescent
    # of graphite around the worn pump shaft. The pale floor remains legible.
    for px,pz,rx,rz in [(-4.62,1.32,2.793,3.465),(4.22,3.61,2.678,3.195),(-17.13,3.72,3.222,2.7),
                        (17.66,-2.48,2.726,2.953),(18.576,19.266,3.728,3.612),(-3.491,23.94,2.986,2.166)]:
        mark(ao,px,pz,rx,rz,-.135)
        for _ in range(35):
            t=rng.uniform(-np.pi,np.pi)
            mark(ao,px+.696*rx*np.cos(t),pz+.666*rz*np.sin(t),rng.uniform(.16,.658),rng.uniform(.229,.656),-.18,t)
    stain*=np.maximum(.27,.81+.165*grain+.134*scree+.045*banks)
    image=np.stack([np.clip(ao,.033,1),np.clip(stain,0,1)],axis=-1)
    disk=np.uint8(image*255+.5)
    disk.tofile(destination/'LowWaterSilt.bytes')
    print(f'LOW_SILT {width}x{width} / contact {ao[within].mean():.3f}, {np.count_nonzero(stain>.05)} stained samples')

if __name__=='__main__':
    default=Path(__file__).resolve().parents[1]/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Art'
    bake(Path(sys.argv[1]),Path(sys.argv[2]) if len(sys.argv)>2 else default)
