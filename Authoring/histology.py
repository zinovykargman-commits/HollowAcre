"""Packed, tileable, linear skin response for the skinned 3199 material.

Red is follicle occlusion. Green and blue are the tangent gradients of
the relief. Alpha moves from cold vein to skin to warmer capillary flush.
Run with Python, NumPy and SciPy. The runtime makes the filtered mip chain.
"""
from pathlib import Path
from math import sin,cos,pi
import math,os
import numpy as np
from scipy.ndimage import gaussian_filter, map_coordinates

N=1024
seed=np.random.default_rng(3199)
def smooth(x,size):
    return gaussian_filter(x,size,mode='wrap',truncate=2.85)
def norm(x):
    return (x-x.mean())/(x.std()+1e-8)
def rnd(w):
    return norm(smooth(seed.standard_normal((N,N),dtype=np.float32),w))
def sat(x):
    return np.clip(x,0,1)

# Branches are painted above and below the same thin layer of skin. Paths bend
# with a random walk and taper as they divide, then share a common distortion.
deep=np.zeros((N,N),np.float32)
fine=np.zeros_like(deep)
def vessels(dest,x,y,angle,length,width,life):
    prev=angle
    step=.41
    rootx=x;rooty=y
    size=max(1,int(length/step))
    fork=seed.uniform(.255,.477)
    for i in range(size):
        t=i/size
        if i%7==0:
            angle=angle*.913+prev*.087+seed.normal(0,.147)
        dx=cos(angle);dy=sin(angle)
        x+=dx*step;y+=dy*step
        r=width*(1-t*.77)
        signal=((1-t)**.364)*min(1,.418*width+.31)
        if life>=2:signal*=min(1,.26+t*7.13)
        for mark in range(-math.ceil(r),math.ceil(r)+1):
            blend=max(0,1-abs(mark)/(r+.557))
            a=int(x-mark*dy+.5)%N;b=int(y+mark*dx+.5)%N
            dest[b,a]=max(dest[b,a],blend*signal)
        if life and t>fork:
            d=seed.choice([-1,1])*seed.uniform(.29,.986)
            vessels(dest,x,y,angle+d,length*seed.uniform(.29,.65),width*seed.uniform(.42,.67),life-1)
            fork+=seed.uniform(.28,.45)
for dest,count,minlen,maxlen,r,w in [(deep,24,112,317,1.21,3.16),(fine,81,39,173,.47,1.2)]:
    for j in range(count):
        x,y=seed.uniform(0,N,2);a=seed.uniform(-pi,pi);l=seed.uniform(minlen,maxlen);width=seed.uniform(r,w)
        vessels(dest,x,y,a,l,width,3 if dest is deep else 2)
        if j%3!=0:vessels(dest,x,y,a+pi+.163,l*.665,width*.66,1)
y,x=np.mgrid[:N,:N].astype(np.float32)
warp=[y+rnd(16)*3.5+rnd(3)*.65,x+rnd(18)*4.6+rnd(3)*.54]
def sample(a):return map_coordinates(a,warp,order=1,mode='grid-wrap')
deep=sample(smooth(deep,.777))
fine=sample(smooth(fine,.481))
pool=sat(.47+.247*rnd(34)+.096*rnd(9.3)+.026*rnd(1.55))
old=sat(.26+.254*rnd(14)+.149*rnd(5)+.059*rnd(1.26))
fleck=seed.random((N,N),dtype=np.float32)
scales=np.clip((fleck-.988)*79,0,1)
pores=smooth(scales,.753)*5
papule=np.clip((fleck-.9987)*900,0,1)
bump=smooth(papule,1.36)*9+smooth(papule,2.6)*10
pigment=sat((.556*sat((smooth(bump,1)-.241)*5)+.414*pores)*(.48+old))
vessel=sat(deep*1.012+smooth(deep,1.87)*.871+smooth(deep,4.26)*.39)
capillary=sat(fine*1.71+smooth(fine,1.83)*1.26)
# Older swollen areas are nearly avascular. Preserve localized relief while
# letting large surfaces return to an almost translucent eggshell tone.
patch=sat(.51+.296*rnd(68)+.216*rnd(26))
vessel*=.362+.521*patch
capillary*=.411+.473*patch
papillae=rnd(.488)*.143+rnd(1.571)*.208+rnd(3.152)*.19
# Fine grooves across the follicles rather than a globally regular noise grain.
fine_ridges=map_coordinates(rnd((.766,2.83)),warp,order=1,mode='grid-wrap')
h=.372*papillae+.04*fine_ridges+.133*rnd(6.4)-pores*.57+vessel*.294+capillary*.143+bump*.551
slope_x=np.roll(h,1,axis=1)-np.roll(h,-1,axis=1)
slope_y=np.roll(h,1,axis=0)-np.roll(h,-1,axis=0)
channels=[
    .594+.043*rnd(47)+.055*rnd(11.11)+.043*rnd(3.51)+.135*papillae+.019*fine_ridges-.27*pores-.24*pigment-.192*vessel-.265*capillary-.093*old,
    .5+.815*slope_x,
    .5+.815*slope_y,
    .477+.144*pool-.056*old+.023*rnd(3.48)-.516*vessel+.535*capillary+.282*pigment,
]
raw=np.stack([np.round(sat(ch)*255).astype(np.uint8) for ch in channels],axis=-1)
out=Path(os.environ.get('ACRE_CREATURE_OUT',Path(__file__).resolve().parent.parent/'HollowAcre/Assets/HollowAcre/Resources/Art'))
out.mkdir(exist_ok=True,parents=True)
(out/'Corium.bytes').write_bytes(raw.tobytes())
print('CORIUM',raw.shape,raw.mean(axis=(0,1)).round(1),raw.std(axis=(0,1)).round(1))
