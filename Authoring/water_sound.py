"""Encode the Low Water preview with the engine mix and Mercer's original transmission."""
from pathlib import Path
import sys, math, subprocess
import numpy as np
import soundfile as sf
from scipy.signal import resample_poly
from imageio_ffmpeg import get_ffmpeg_exe
base=Path(__file__).resolve().parent.parent
take=base/'qa'/sys.argv[1]
media=base/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Audio'
mixdir=base/'qa'/sys.argv[2] if len(sys.argv)>2 else take
w,h,fps,count,sr,nch,ns=map(int,(mixdir/'station.info').read_text().split())
n=round(sr*count/fps)
assert nch==2 and ns>0 and abs(ns/nch-n)<2048
stream=take/'station.video.mp4'
if not stream.is_file():assert (take/'station.rgb').stat().st_size==w*h*3*count
pcm=np.fromfile(mixdir/'station.pcm',dtype='<f4')
assert pcm.size==ns and np.isfinite(pcm).all()
stereo=pcm.reshape((-1,nch))
mix=np.zeros((n,2),np.float32)
mix[:min(n,len(stereo))]=stereo[:n]
axis=np.arange(n)/sr
# Opening is a recording from the briefing monitor. Let the second line
# play over the two operators crossing the lift sill.
speech,rate=sf.read(media/'briefDeep.wav',dtype='float32')
if rate!=sr:
    common=math.gcd(sr,rate)
    speech=resample_poly(speech,sr//common,rate//common,axis=0)
if speech.ndim==2:speech=speech.mean(1)
speech=speech[round(8.03*sr):round(16.07*sr)]
speech[-4080:]*=np.linspace(1,0,4080)
mix*=np.interp(axis,[0,.21,.37,4,7.8,8.45,12.85,13.7,16.5,18,21,21.54,24.77,25.5,25.78],[0,0,.45,.45,.57,1.41,1.25,1.28,1.39,1.05,.86,1.38,1.42,.91,0])[:,None]
mix[:len(speech)]+=speech[:,None]*1.32
mix[:round(.12*sr)]*=np.linspace(0,1,round(.12*sr))[:,None]
mix[-round(.12*sr):]*=np.linspace(1,0,round(.12*sr))[:,None]
mix=.957*np.tanh(mix*1.27)
sf.write(take/'Spillway.wav',mix,sr,subtype='PCM_16')
print('Low Water',count/fps,'s, rms',round(float(np.sqrt((mix**2).mean())),4),'peak',round(float(np.abs(mix).max()),4))
ff=get_ffmpeg_exe()
dest=take/'HollowAcre-LowWater.mp4'
if stream.is_file():
    subprocess.run([ff,'-v','error','-y','-i',str(stream),'-i',str(take/'Spillway.wav'),'-c:v','copy','-c:a','aac','-b:a','196k','-movflags','+faststart','-metadata','title=Hollow Acre | Low Water | In-engine preview',str(dest)],check=True)
else:
    subprocess.run([ff,'-loglevel','error','-y','-f','rawvideo','-video_size',f'{w}x{h}','-framerate',str(fps),'-pixel_format','rgb24','-i',str(take/'station.rgb'),
    '-i',str(take/'Spillway.wav'),'-vf','vflip,fade=t=in:st=0:d=0.148,fade=t=out:st=25.59:d=0.119,scale=in_range=full:out_range=tv:out_color_matrix=bt709,format=yuv420p',
    '-c:v','libx264','-preset','veryfast','-crf','17','-threads','6','-pix_fmt','yuv420p','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709',
    '-c:a','aac','-b:a','196k','-movflags','+faststart','-metadata','title=Hollow Acre | Low Water | In-engine preview',str(dest)],check=True)
subprocess.run([ff,'-v','error','-i',str(dest),'-f','null','-'],check=True)
print(dest.name,dest.stat().st_size,'bytes')
