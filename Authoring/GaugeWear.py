"""Build the station's R8 wear masks. No light or colour information is baked here."""
import sys
from pathlib import Path
import numpy as np
sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'ArtTools'))
from scipy.ndimage import gaussian_filter, map_coordinates

def draw():
    rng=np.random.default_rng(19871098)
    width,height=512,256
    y,x=np.mgrid[0:height,0:width].astype('f4')
    u=x/(width-1);v=y/(height-1)
    def clamp(a):
        return np.clip(a,0,1)
    def fade(a):
        a=clamp(a)
        return a*a*(3-2*a)
    def f(sy,sx=None):
        m=gaussian_filter(rng.standard_normal(u.shape,dtype='f4'),(sy,sy if sx is None else sx),mode='wrap')
        return m/max(m.std(),.0001)
    def blob(px,pz,w,h,angle=0):
        dx=u-px;dz=v-pz
        a=(dx*np.cos(angle)-dz*np.sin(angle))/w
        b=(dx*np.sin(angle)+dz*np.cos(angle))/h
        return fade((1-a*a-b*b)*2.8)
    grain=f(.52);rough=f(2.24);pore=f(1.09);rock=f(6.15);bloom=f(13.127)
    wear=.71+.12*grain+.19*rough+.085*pore+.183*rock
    ridges=f(8,.82);trails=f(25,2.451)
    vignette=fade(u*6)*fade((1-u)*6)*fade(v*8)*fade((1-v)*8)
    band=fade(v*12)*fade((1-v)*12)
    pieces=[]
    # Marine scale. A gradual crust on the immersed surface gives way to
    # one sharp sediment line, with small pockets of air under the rim.
    wet=.61+.051*f(48,17)+.024*rock+.011*rough+.005*grain
    tide=fade((wet-v)*16)*(.43+.124*rock+.12*grain+.17*rough)
    tide+=np.exp(-np.abs(wet-v)*38)*(.788+.31*grain)
    tide+=np.exp(-np.abs(wet-v-.19)*64)*.467
    pieces.append(clamp(tide)*band)
    # Hairline rust and dirty water from the upper fixing of a broken pipe.
    hard=fade((trails+.701*ridges-.14)*1.47)*.68+fade((ridges-.77)*1.1)*.44
    leak=hard*fade(v*1.12+.128*bloom)*vignette
    for j in range(24):
        px=rng.uniform(.131,.878);floor=rng.uniform(.13,.793)
        dx=px+.0023*rough+.002*pore-.004*v
        smear=np.exp(-np.abs(u-dx)*rng.uniform(103,411))
        leak+=smear*fade((v-floor)*24)*fade((1-v)*13)*rng.uniform(.39,1)
    pieces.append(clamp(leak*(.99+.13*grain+.24*rough)))
    # Failing paint. The darkest area sits just inside each ragged edge.
    corrosion=rock+.43*bloom+.994*rough+.473*grain+.48*pore
    shell=fade((corrosion-.316)*3.9)+.151*fade((pore-.27)*4.29)
    pieces.append(clamp(shell*(.591+.176*grain+.26*rough))*vignette)
    # Aged soot tongue from masonry shoulders and service alcoves.
    soot=fade(v+.127*bloom+.051*grain+.052*rock)*(.731+.083*grain+.147*rough+.121*pore)
    soot+=fade((ridges+.47*trails-.516)*1.33)*v*.46
    pieces.append(clamp(soot)*vignette)
    # A low burst of spray. The base paths are analytic segments with varied
    # drag tails and small chips, sampled at inverse-warped coordinates.
    burst=blob(.47,.517,.109,.161,.51)
    for k in range(191):
        a=rng.uniform(-np.pi,np.pi)
        d=min(.421,rng.exponential(.147))
        px=.47+d*np.cos(a);pz=.52+d*np.sin(a)
        w=rng.uniform(.0029,.018)*(.92-d)
        burst+=blob(px,pz,w*rng.uniform(1.14,4.57),w,-a)*rng.uniform(.56,1.28)
    for k in range(9):
        px=rng.uniform(.368,.626);length=rng.uniform(.043,.224)
        burst+=blob(px,.486-length,rng.uniform(.0017,.0076),length,.007)
    def warping(m,level):
        return map_coordinates(m,[y+level*(.14*grain+.33*rough+.87*rock),x+level*(.2*pore+.31*rough+1.02*f(5))],order=1,mode='nearest')
    pieces.append(clamp(warping(burst,1.41))*vignette*clamp(.87+.123*grain+.083*rough))
    # A brushed chevron cut from the same stencil in the pump shop.
    paint=fade((np.cos(2*np.pi*(u*6-v*2.62))+.012)*16)
    pieces.append(paint*clamp(.717+.123*grain+.139*rock+.153*pore+.175*rough)*fade(49*v)*fade(49*(1-v)))
    # A partial palm imprint. Broken heels, distal pads, heel smear and thumb.
    trace=blob(.498,.381,.078,.154,.061)+blob(.54,.333,.046,.114,.032)
    trace+=blob(.443,.299,.037,.108,-.116)+blob(.527,.507,.054,.077,.14)
    trace-=blob(.464,.375,.031,.089,-.297)*.712
    trace+=blob(.412,.458,.021,.07,-.269)+blob(.383,.541,.017,.067,-.329)
    for j in range(4):
        px=.441+.041*j
        scale=[.79,.98,1,.93][j];angle=(j-1.39)*.076
        for h in range(3):
            t=(.061+.107*h)*scale
            trace+=blob(px+angle*t,.551+t,.0157-.001*h,.052*scale+.011,angle)
    bleed=gaussian_filter(clamp(trace),(.43,.78))
    streak=map_coordinates(bleed,[np.clip(y+18,0,255),x+.007*y],order=1)
    trace=clamp(bleed+.29*streak)
    pieces.append(clamp(warping(trace,.92))*(clamp(.565+.196*grain+.197*rough+.352*trails)))
    # Double gouges made by the edge of a heavy sliding steel member.
    scratches=np.zeros_like(u)
    for k in range(18):
        px=rng.uniform(.32,.63);pz=rng.uniform(.316,.663)
        w=rng.uniform(.071,.382);h=rng.uniform(.003,.021)
        scratches+=blob(px,pz,w,h,.151+rng.uniform(-.023,.016))
    pieces.append(clamp(warping(scratches,.721))*vignette*clamp(wear))
    atlas=np.zeros((1024,1024),np.uint8)
    for j,mask in enumerate(pieces):
        row,col=divmod(j,2)
        atlas[row*256:(row+1)*256,col*512:(col+1)*512]=np.uint8(clamp(mask)*255+.5)
    return atlas

if __name__=='__main__':
    dest=Path(sys.argv[1]) if len(sys.argv)>1 else Path(__file__).resolve().parents[1]/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Art'
    data=draw()
    data.tofile(dest/'LowWaterWear.bytes')
    if '--proof' in sys.argv:
        from PIL import Image
        Image.fromarray(data).save(dest.parent/'wear-proof.png')
    print(f'LOW_WEAR {data.shape}, {np.count_nonzero(data)} raised texels')
