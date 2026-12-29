"""Master wet impact foley from the station's existing dry and wet stems."""
from pathlib import Path
import numpy as np
import soundfile as sf
from scipy.signal import butter,sosfilt,resample_poly
from fractions import Fraction
media=Path(__file__).resolve().parents[1]/'HollowAcre/Assets/HollowAcre/Resources/Audio'
sr=32000
def layer(key,start,end,speed,cut,amp,delay=0):
    a,r=sf.read(media/(key+'.wav'),always_2d=True)
    a=a[int(start*r):int(end*r),:].mean(1)
    k=Fraction(sr/(r*speed)).limit_denominator(190)
    a=resample_poly(a,k.numerator,k.denominator)
    a=sosfilt(butter(2,cut,fs=sr,output='sos',btype='highpass'),a)
    a*=amp/np.max(np.abs(a))
    a[:22]*=np.linspace(0,1,22)
    size=min(len(a)//4,int(.037*sr))
    a[-size:]*=np.linspace(1,0,size)**2
    return np.pad(a,(round(delay*sr),0))
def save(name,*cues):
    m=np.zeros(max(map(len,cues)))
    for x in cues:m[:len(x)]+=x
    m=np.tanh(m*1.57)
    sf.write(media/(name+'.wav'),.81*m/max(abs(m)),sr,subtype='PCM_16')
    print(name,len(m)/sr)
save('waterStrike',layer('surgeonSplash',.025,.344,1.232,442,.87),layer('wade2',.082,.715,1.47,395,.88,.048),
    layer('wade4',.20,.62,1.139,870,.391,.125))
save('waterTick',layer('brass',.012,.086,.978,1100,.25),layer('wade2',.164,.408,1.582,929,.856,.012),
    layer('surgeonSplash',.485,.819,1.76,713,.361,.066))
save('mudStep',layer('step0',.01,.493,.93,112,.63),layer('wade4',.068,.722,1.289,290,.827,.024),
     layer('surgeonSplash',.332,.679,1.11,1500,.281,.149))
