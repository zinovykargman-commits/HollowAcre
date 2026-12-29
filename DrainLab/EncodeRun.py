"""Encode the uninterrupted west intake capture and its Unity PCM mix."""
from pathlib import Path
import argparse
import subprocess as sp
import sys

work = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(work / 'ArtTools'))
import numpy as np
from imageio_ffmpeg import get_ffmpeg_exe, count_frames_and_secs

def encode(folder, dest):
    folder = Path(folder).resolve()
    rgb, pcm, info = (folder / ('spillrun.' + ext) for ext in ('rgb', 'pcm', 'info'))
    width, height, fps, frames, rate, nc, n = map(int, info.read_text(encoding='utf-8-sig').split())
    duration = frames / fps
    stream=folder/'spillrun.video.mp4'
    if (width, height, fps) != (1280, 720, 30) or (not stream.is_file() and rgb.stat().st_size != width * height * frames * 3):
        raise RuntimeError('Incomplete raw camera recording')
    if nc not in (1, 2) or pcm.stat().st_size != 4 * n or abs(n / rate / nc - duration) > .105:
        raise RuntimeError(f'Field mix length disagrees with the camera duration ({n} samples at {rate} Hz)')
    samples = np.memmap(pcm, mode='r', dtype='<f4').reshape(-1, nc)
    peak = float(np.abs(samples).max())
    if not np.isfinite(peak) or peak < .001:
        raise RuntimeError('Silent or invalid Unity capture')
    # One gain for both channels preserves spatial balance. The short sample
    # fades only de-click the first and last audio blocks.
    gain = min(1.5, .889 / peak)
    audio = f'volume={gain:.7f},apad,atrim=duration={duration},afade=t=in:d=0.014,afade=t=out:st={duration-.149}:d=0.149'
    ff = get_ffmpeg_exe()
    dest = Path(dest).resolve() if dest else folder / 'HollowAcre-WestIntake.mp4'
    if dest.suffix.lower() != '.mp4':
        raise ValueError('The output must be an MP4')
    args = [ff,'-hide_banner','-loglevel','error','-nostdin','-y',
            '-f','rawvideo','-pix_fmt','rgb24','-video_size',f'{width}x{height}',
            '-framerate',str(fps),'-i',str(rgb),'-f','f32le','-ar',str(rate),'-ac',str(nc),'-i',str(pcm),
            '-map','0:v:0','-map','1:a:0','-vf','vflip,scale=out_color_matrix=bt709:out_range=tv,format=yuv420p',
            '-c:v','libx264','-preset','veryfast','-threads','5','-crf','17',
            '-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709',
            '-af',audio,'-c:a','aac','-b:a','192k','-ar','48000',
            '-metadata',('title=Hollow Acre | Farm, paddock' if "Paddock" in str(dest) else 'title=Hollow Acre | Low Water, west intake'),'-movflags','+faststart',str(dest)]
    if stream.is_file():
        title='Hollow Acre | Farm, paddock' if 'Paddock' in str(dest) else 'Hollow Acre | Low Water, west intake'
        if 'Relief' in str(dest):
            title='Hollow Acre | Low Water, north bay rescue'
        args=[ff,'-v','error','-nostdin','-y','-i',str(stream),'-f','f32le','-ar',str(rate),'-ac',str(nc),'-i',str(pcm),
              '-map','0:v:0','-map','1:a:0','-c:v','copy','-af',audio,'-c:a','aac','-b:a','192k','-ar','48000',
              '-metadata','title='+title,'-movflags','+faststart',str(dest)]
    sp.run(args,check=True)
    count, seconds = count_frames_and_secs(str(dest))
    if count != frames or abs(seconds-duration) > .04:
        raise RuntimeError(f'Video timing changed: {count} frames, {seconds} seconds')
    sp.run([ff,'-v','error','-nostdin','-xerror','-i',str(dest),'-map','0:v','-map','0:a','-f','null','-'],check=True)
    print(f'{dest} {count} frames at {fps} fps, {seconds:.3f} s, {nc} channels, raw peak {peak:.3f}, gain {gain:.3f}, {dest.stat().st_size} bytes')

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('folder', help='ACRE_SHOTS path')
    parser.add_argument('dest', nargs='?', help='Optional output path ending in .mp4')
    args = parser.parse_args()
    encode(args.folder, args.dest)
