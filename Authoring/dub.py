"""Preview stereo edit. Uses the game's own Sound voice tracks, location recordings and effects."""
from pathlib import Path
import sys, fractions, subprocess
import numpy as np, soundfile as sf
from scipy.signal import resample_poly
import imageio_ffmpeg
base=Path(__file__).resolve().parent.parent
media=base/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Audio'
session=base/'qa'/(sys.argv[1] if len(sys.argv)>1 else 'film01')
sr=48000; duration=31.5
mix=np.zeros((int(duration*sr),2),dtype=np.float32)
rng=np.random.default_rng(80)
def lay(key,time,gain=1,pan=0,pitch=1,trim=0,dur=None,attack=.008,tail=.041):
    s,r=sf.read(media/(key+'.wav'),dtype='float32')
    if s.ndim==2:s=s.mean(axis=1)
    frac=fractions.Fraction(sr/float(r*pitch)).limit_denominator(1150)
    s=resample_poly(s,frac.numerator,frac.denominator)
    start=int(time*sr);n=min(len(mix)-start,len(s)-int(trim*sr),round((dur or duration)*sr))
    if n<=2:return
    x=s[int(trim*sr):int(trim*sr)+n].copy()
    f=min(n//2,round(attack*sr));g=min(n//2,round(tail*sr))
    if f>0:x[:f]*=np.linspace(0,1,f)
    if g>0:x[-g:]*=np.linspace(1,0,g)
    weights=np.sqrt(np.array([1-pan,1+pan]))*float(gain)
    mix[start:start+n]+=x[:,None]*weights
lay('room',0,.118,dur=4.77,attack=.18,tail=.58)
lay('brief',0,1.354,dur=13.375,tail=.278)
lay('field',4.28,.163,-.107,trim=1.51,attack=.52,tail=.24)
lay('storm',4.67,.39,.2,dur=5.3,tail=.74)
for j in range(21):
    lay('step'+str(j%3),4.61+j*.239,rng.uniform(.17,.279),(-1)**j*.52,rng.uniform(.87,1.12))
lay('eggs',9.85,.835,.412,attack=.23,dur=3.56,tail=.34)
lay('steam',11.03,.242,-.34,dur=2.56,tail=.43)
lay('snap',12.56,.39)
lay('chase',12.9,.104,trim=3.26,dur=8.847,attack=.9,tail=.6)
lay('mimic2',21.866,1.11,.22,.968,tail=.075)
lay('adultAir',21.813,.69,.14,trim=.363,dur=5.818,attack=.97,tail=.602)
lay('rattle',25.14,1.16,-.2,.793)
lay('eggs',26.111,.617,-.2,1.08,dur=1.575,tail=.265)
lay('step5',26.82,.58,-.21,.765)
lay('chase',27.6,.244,0,1.067,trim=9.725,dur=3.46,attack=.82,tail=.107)
lay('beastChase0',28.554,.742,-.091,.964,dur=1.985,tail=.395)
lay('beastLunge2',30.116,1.234,.056,dur=1.04,tail=.087)
foot=0
for line in (session/'events.txt').read_text().splitlines():
    t,k=line.split();t=float(t)
    if k=='take':
        lay('take',t,.512,.13,.921 if t>17 else 1.035)
    elif k in ('eject','latch','seat','rack','pistol','carbine'):
        amp={'eject':.89,'latch':.53,'seat':1.022,'rack':1.247,'pistol':.713,'carbine':.892}[k]
        lay(k,t,amp,.05,.92 if t>=17.56 else 1.032)
    elif k=='foot':
        if t<31.05:lay('beastStep'+str([2,0,4,1,3][foot%5]),t,min(.914,.356+.062*foot),(-1)**foot*.22,.915+.027*(foot%5))
        foot+=1
a=int(31.102*sr);e=int(31.18*sr);mix[a:e]*=np.linspace(1,0,e-a)[:,None];mix[e:]=0
mix=np.tanh(1.47*mix)*.94
sf.write(session/'Preview.wav',mix,sr,subtype='PCM_16')
print('peak',round(float(np.max(abs(mix))),4),'rms',round(float(np.sqrt(np.mean(mix**2))),4),flush=True)
if '--audio' not in sys.argv:
    src=session/'frames.rgb'
    stream=session/'frames.video.mp4'
    if not stream.is_file():assert src.stat().st_size==1890*1600*900*3
    exe=imageio_ffmpeg.get_ffmpeg_exe()
    dest=session/'HollowAcre-Preview.mp4'
    cmd=[exe,'-v','error','-y','-f','rawvideo','-video_size','1600x900','-framerate','60','-pixel_format','rgb24','-i',str(src),
        '-i',str(session/'Preview.wav'),'-vf','vflip,fade=t=in:st=0:d=0.29,fade=t=out:st=31.03:d=0.041,scale=in_range=full:out_range=tv:out_color_matrix=bt709,format=yuv420p',
        '-c:v','libx264','-preset','veryfast','-crf','17','-threads','7','-pix_fmt','yuv420p','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709',
        '-c:a','aac','-b:a','196k','-movflags','+faststart','-metadata','title=Hollow Acre | In-engine preview',str(dest)]
    if stream.is_file():
        cmd=[exe,'-v','error','-y','-i',str(stream),'-i',str(session/'Preview.wav'),'-c:v','copy','-c:a','aac','-b:a','196k','-movflags','+faststart','-metadata','title=Hollow Acre | In-engine preview',str(dest)]
    subprocess.run(cmd,check=True)
    print('MP4 bytes',dest.stat().st_size,flush=True)
    subprocess.run([exe,'-v','error','-i',str(dest),'-f','null','-'],check=True)
