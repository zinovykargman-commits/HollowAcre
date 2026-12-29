"""Assemble the stereo companion track from the game's original foley and the QA event log."""
from pathlib import Path
import sys, subprocess, fractions
import numpy as np, soundfile as sf, imageio_ffmpeg
from scipy.signal import resample_poly
root=Path(__file__).resolve().parents[1]
d=root/'qa'/(sys.argv[1] if len(sys.argv)>1 else 'drillFull')
media=root/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Audio'
rate=48000
dst=np.zeros((22*rate,2),dtype='float32')
def play(at,clip,level,pan=0,pitch=1,fade=.004):
    x,sr=sf.read(media/(clip+'.wav'),dtype='float32',always_2d=True)
    fraction=fractions.Fraction(rate/(sr*pitch)).limit_denominator(800)
    v=resample_poly(x.mean(axis=1),fraction.numerator,fraction.denominator)
    a=round(at*rate)
    end=min(len(dst),a+len(v))
    y=v[:end-a]
    ramp=min(len(y)//2,round(fade*rate))
    if ramp:
        y[:ramp]*=np.linspace(0,1,ramp);y[-ramp:]*=np.linspace(1,0,ramp)
    dst[a:end,:]+=y[:,None]*level*np.sqrt(np.array([1-pan,1+pan]))
play(0,'room',.068,-.1,1,.21)
play(19.96,'room',.065,.09,.967,.19)
for line in (d/'drill.txt').read_text().splitlines():
    t,clip=line.split();t=float(t);long=t>=11
    groups={'carbine':(.66,.044,.992),'pistol':(.645,.042,1.01),'latch':(.386,-.12,1.13),'take':(.786,.101,.952),
        'knock':(.79,.157,.831),'rack':(.91,-.094,1.012),'brass':(.234,.46,.99),'plate':(.194,-.16 if not long else .16,1.17),
        'eject':(.732,.12,1.06),'seat':(.851,-.09,1.04),'holster':(.56,.235,.983)}
    if clip not in groups:continue
    level,pan,pitch=groups[clip]
    if long and clip not in ('brass','carbine','plate'):pitch*=.87
    if clip=='plate':
        t+=.029;clip='ping'
    if clip=='brass':pitch*=1+.112*np.sin(t*23)
    play(t,clip,level,pan,pitch,.00049)
dst[-7850:]*=np.linspace(1,0,7850)[:,None]
dst=np.tanh(dst*1.46)*.925
sf.write(d/'Drill.wav',dst,rate,subtype='PCM_16')
print('peak',round(float(abs(dst).max()),3),'rms',round(float(np.sqrt((dst*dst).mean())),3))
exe=imageio_ffmpeg.get_ffmpeg_exe()
src=d/'frames.rgb'
assert src.stat().st_size==1320*1440*810*3
out=d/'HollowAcre-Handling.mp4'
subprocess.run([exe,'-v','error','-y','-f','rawvideo','-video_size','1440x810','-framerate','60','-pixel_format','rgb24','-i',str(src),
 '-i',str(d/'Drill.wav'),'-vf','vflip,fade=t=in:st=0:d=0.185,fade=t=out:st=21.866:d=0.134,scale=in_range=full:out_range=tv:out_color_matrix=bt709,format=yuv420p',
 '-c:v','libx264','-preset','veryfast','-crf','16.7','-threads','6','-pix_fmt','yuv420p','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709',
 '-c:a','aac','-b:a','192k','-movflags','+faststart','-metadata','title=Hollow Acre | Handling drill',str(out)],check=True)
subprocess.run([exe,'-v','error','-i',str(out),'-f','null','-'],check=True)
print(out.name, out.stat().st_size)
