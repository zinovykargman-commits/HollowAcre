"""Generate seamless chitin relief and calcium deposits. Run with NumPy and SciPy."""
from pathlib import Path
import numpy as np
from scipy.ndimage import map_coordinates
import os
src=Path(__file__).resolve().parent
out=Path(os.environ.get('ACRE_SURGEON_OUT',src.parent/'HollowAcre/Assets/HollowAcre/Resources/Art'))
out.mkdir(exist_ok=True,parents=True)
n=512
rng=np.random.default_rng(98045)
y,x=np.mgrid[0:n,0:n].astype(np.float64)/n
def smooth(a,b,v):
    q=np.clip((v-a)/(b-a),0,1)
    return q*q*(3.-2.*q)
def saturate(x):return np.clip(x,0,1)
def noise(f,u=x,v=y,shape=1):
    f,g=int(f),int(f*shape)
    sample=rng.standard_normal((f,g))
    z=map_coordinates(sample,[v*f,u*g],mode='grid-wrap',order=3)
    return (z-z.mean())/z.std()
dx=x+.026*noise(6)+.005*noise(29)
dy=y+.024*noise(6)+.007*noise(31)
low=noise(12,dx,dy)
ripple=noise(46,dx,dy,2)
mid=noise(67)+.51*noise(147)
mark=low*.56+.17*mid+.42*noise(23,dx,dy)
tent=1.-smooth(0,.31,np.abs(mark-.49))
scale=smooth(.17,.89,mark)
chip=smooth(.72,1.1,mid+mark*.62)
deposits=smooth(1.12,1.76,noise(16)+.65*mark+.32*ripple+.24*mid)
speck=rng.standard_normal((n,n))
scratch=noise(15,x+.006*noise(18),y,9)
stain=smooth(.22,.267,np.abs(scratch-.876))
height=mark*.28+.068*ripple+.104*mid+.392*chip-.105*tent+.112*deposits+.073*stain+.034*speck
gx,gy=[np.roll(height,-1,axis=i)-np.roll(height,1,axis=i) for i in (1,0)]
tone=.505+.055*ripple+.064*low+.049*mid+.117*chip+.071*scale-.102*tent+.044*speck-.095*(1-stain)
pigment=.316+.102*mark+.093*scale+.412*deposits+.067*speck
img=np.stack([tone,.5-gx*.494,.5-gy*.494,pigment],axis=-1)
file=out/'SurgeonCrust.bytes'
saturate(img).__mul__(255).round().astype(np.uint8).tofile(file)
print('CRUST',file.name,file.stat().st_size)
