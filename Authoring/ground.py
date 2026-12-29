"""Offline penumbra and stain atlas from the game's world-space fixtures. X, Z, RG8."""
import pathlib, sys, numpy as np
from scipy import ndimage
from scipy.spatial import ConvexHull
here=pathlib.Path(__file__).resolve().parent
f=pathlib.Path(sys.argv[1]) if len(sys.argv)>1 else here/'lamps.txt'
boxes=[]; lamps=[]; imprints=[]
records={'B':boxes,'L':lamps,'S':imprints}
for line in f.read_text().splitlines():
    if not line.strip():continue
    typ,*nums=line.split()
    records[typ].append(tuple(map(float,nums)))
N=1536;ppm=N/64
random=np.random.default_rng(31990)
def rect(x,z,u,v,a):
    a=a*np.pi/180
    c=np.cos(a);s=np.sin(a)
    return np.array([[x+i*c+j*s,z-i*s+j*c] for i in (-.5*u,.5*u) for j in (-.5*v,.5*v)])
def fill(tex,poly,val):
    # Scan-convert convex silhouette into a clipped rectangle.
    poly=poly[ConvexHull(poly).vertices]
    low=np.maximum(0,np.floor(poly.min(0)).astype(int)); high=np.minimum(tex.shape[::-1],np.ceil(poly.max(0)).astype(int)+1)
    if (low>=high).any():return
    x0,z0=low;x1,z1=high
    Z,X=np.ogrid[z0:z1,x0:x1]
    mask=True
    for (x,z),(u,v) in zip(poly,np.roll(poly,-1,axis=0)):
        mask=mask&((u-x)*(Z-z)-(v-z)*(X-x)>=0)
    area=tex[z0:z1,x0:x1]
    area[mask]=val
def lum(x):return (x+32)*ppm-.5
def soft(tex,r):return ndimage.gaussian_filter(tex,r*ppm)
def noise(side):
    return ndimage.zoom(random.standard_normal((side,side)).astype('f4'),N/side,order=1,grid_mode=True,mode='reflect')
A=np.zeros((N,N),'f4');direct=np.zeros_like(A);horizon=np.zeros_like(A)
for x,z,dx,dz,h,a in boxes:
    q=rect(x,z,dx,dz,a)
    fill(A,lum(q),1.)
    fill(horizon,lum(np.concatenate([q,q+np.array([.847,-.481])*h])),1.)
d=ndimage.distance_transform_edt(A<.5).astype('f4')/ppm
ao=(1-.48*np.exp(-d*4.1)-.29*np.exp(-d*21.))*(1-.27*soft(A,.76))
occlusion=.358*soft(horizon,.145)+.116*soft(horizon,.38)
for x,z,h,r,intensity,room in lamps:
    src=np.array([x,z])
    low=np.maximum(np.floor(lum(src-r)).astype(int),0)
    x0,z0=low
    x1,z1=np.minimum(np.ceil(lum(src+r)).astype(int),N)
    shadow=np.zeros((z1-z0,x1-x0),'f4')
    for bx,bz,u,v,H,a in boxes:
        if abs(bx-x)>r+u*.71 or abs(bz-z)>r+v*.71:continue
        pts=rect(bx,bz,u,v,a)
        if abs(bx-x)<u*.51 and abs(bz-z)<v*.51:continue
        k=h/max(.04,h-H)
        proj=src+(pts-src)*k
        fill(shadow,lum(np.concatenate([pts,proj]))-low,1.)
    Z,X=np.ogrid[z0:z1,x0:x1]
    d2=((X-lum(x))**2+(Z-lum(z))**2)/ppm**2+h*h
    light=(np.maximum(0,1-d2/r**2)**2*(intensity*h)/np.sqrt(d2)/(.71+d2*.344)).astype('f4')
    sh=soft(shadow,.054)*.64+soft(shadow,.129)*.36
    direct[z0:z1,x0:x1]+=light
    occlusion[z0:z1,x0:x1]+=light*sh*11.3
lit=ao*(1.-np.minimum(.851,occlusion/(1+direct*13.)))
X,Z=np.meshgrid((np.arange(N,dtype='f4')+.5)/ppm-32,(np.arange(N,dtype='f4')+.5)/ppm-32)
# Grass, tools and posts are too small for a collision proxy. Soft projected
# footprints supply local ambient contact without adding runtime shadow draws.
if imprints:
    rooted=np.zeros_like(lit)
    for x,z,rx,rz,strength,yaw in imprints:
        r=max(2,int(max(rx,rz)*ppm*1.5)+2)
        i,j=round(lum(x)),round(lum(z))
        sel=np.s_[max(0,j-r):min(N,j+r+1),max(0,i-r):min(N,i+r+1)]
        dx,dz=X[sel]-x,Z[sel]-z
        c,s=np.cos(np.deg2rad(yaw)),np.sin(np.deg2rad(yaw))
        d=((dx*c-dz*s)/max(.01,rx))**2+((dx*s+dz*c)/max(.01,rz))**2
        weight=np.clip(1.-d*.58,0.,1.)
        rooted[sel]=np.maximum(rooted[sel],strength*(weight*weight))
    grit=np.random.default_rng(2614).standard_normal((N,N)).astype('f4')
    rooted*=np.clip(1.+.117*grit,.61,1.25)
    lit*=1.-np.minimum(.84,.773*rooted+.227*soft(rooted,.117))
def daub(x,z,u,v,ang,value):
    r=int(ppm*(u+v)+2);i,j=round(lum(x)),round(lum(z))
    a=np.s_[max(0,j-r):j+r,max(0,i-r):i+r]
    dx=X[a]-x;dz=Z[a]-z;c=np.cos(ang);s=np.sin(ang)
    dist=((dx*c+dz*s)/u)**2+((dz*c-dx*s)/v)**2
    stain[a]=np.maximum(stain[a],value*np.maximum(0,1-dist)**.327)
stain=np.zeros_like(A)
def spill(x,z,size):
    a=random.random()*6.28
    daub(x,z,size,.47*size,a,.94)
    for i in range(64):
        ofs=random.normal(0,size*.636,2)
        w=random.uniform(.05,.58)**2*size+.013
        daub(x+ofs[0],z+ofs[1],w,w*.63,a+random.normal(),random.uniform(.57,1.38))
def track(a,b,k=.124):
    p=np.array(a);d=np.array(b)-p
    angle=np.arctan2(d[1],d[0])
    n=np.array([-np.sin(angle),np.cos(angle)])
    for i,t in enumerate(np.arange(0,1,.137/np.linalg.norm(d))):
        c=p+d*t+n*(np.sin(t*8.)*.062+random.normal()*.042)
        if random.random()>.25:
            daub(*c,random.uniform(.08,.371),random.uniform(.035,k),angle,random.uniform(.521,1.21))
        if i%3==0:
            daub(*(c+n*(.115 if i%2 else -.148)),.124,.048,angle+random.uniform(-.24,.24),.94)
        for q in range(6):
            daub(*(c+random.normal(0,.218,2)),random.uniform(.014,.072),random.uniform(.014,.052),angle,random.uniform(.69,1.375))
for x,z,s in [(-19.79,.66,1.56),(19.1,-4.5,1.8),(-3.31,22.36,1.69),(-1.1,16.9,.71),(5.2,20.1,.48),(1.05,23.8,.45),(-1.62,7,.64),
              (2.31,10.518,.81),(-14.21,-3.9,.54),(15.8,1.55,.6),(-1.1,-14.75,.28),(4.1,2.98,.44),(12.,-1.81,.22)]:spill(x,z,s)
for a,b in [((-1.1,16.92),(-3.,21.85)),((.6,12.33),(-1.15,16.9)),((2.36,10.49),(.58,12.33)),((2.34,10.5),(3.1,6.2)),
            ((-1.68,7),(-1.2,4.15)),((-19.6,.46),(-16.31,-1.91)),((-16.3,-1.91),(-11.3,-1.79)),((14.4,-1.46),(19.,-4.4)),((12.,-1.85),(14.4,-1.46))]:
    track(a,b)
stain=np.clip(stain*(.821+.23*noise(162)+.21*noise(511)+.286*noise(N))-.13,0,1)
raw=np.stack([lit,stain],axis=-1)
path=here.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Art'/'Footprint.bytes'
path.write_bytes(np.clip(raw*255+.5,0,255).astype('u1').tobytes())
print(len(boxes),'occluders',len(lamps),'lights',len(imprints),'contacts',path.stat().st_size,'bytes',float(lit.min()),float(lit.mean()))
