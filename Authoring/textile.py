"""Packed seamless ripstop, woven rib / salt-and-wear / fibre detail for operator's kit."""
from pathlib import Path
import numpy as np
from scipy.ndimage import gaussian_filter
from PIL import Image
home=Path(__file__).resolve().parents[1]
rng=np.random.default_rng(3613)
n=512
y,x=np.indices((n,n)).astype(float)
def noise(width):
    q=gaussian_filter(rng.normal(size=(n,n)),width,mode='wrap')
    return q/max(q.std(),1e-9)
def unit(a):return np.minimum(1,np.maximum(a,0))
u=(x+.51*noise(12)+.241*noise(5))*.125
v=(y+.41*noise(18)+.204*noise(4))*.125
tau=2*np.pi
def ridge(q,w):return np.exp(-np.square(((q+.5)%1-.5)/w))
warp=.81*ridge(u,.316)+.25*ridge(u+.226,.105)
weft=.86*ridge(v,.31)+.23*ridge(v-.252,.125)
twill=unit(1.5*np.sin((u+v)*tau*.25)+.6)
h=(warp*twill+weft*(1-twill))*.54+.096*noise(.51)+.077*noise(2.72)
h+=.142*(ridge(u/8,.058)+ridge(v/8,.051))
h=gaussian_filter(h,.68,mode='wrap')
grime=.074*noise(7)+.102*noise(23)+.041*noise(3.6)
seam=.41*ridge(u/8,.042)+.43*ridge(v/8,.039)
fibre=unit(.35+.57*h+.26*seam+.111*noise(.55))
img=np.stack([unit(.5+(np.roll(h,1,1)-np.roll(h,-1,1))*.85),unit(.5+(np.roll(h,1,0)-np.roll(h,-1,0))*.85),unit(.51+grime),fibre],axis=-1)
path=home/'HollowAcre/Assets/HollowAcre/Resources/Art/Ripstop.png'
Image.fromarray((255*img+.5).astype('uint8')).save(path)
print('Field fabric',path.stat().st_size)
