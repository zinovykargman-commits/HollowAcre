"""Verify the exact HAC2 resources that Unity loads. Uses only Python's standard library."""
from pathlib import Path
import json
import math
import struct

ROOT=Path(__file__).resolve().parent
SOURCE=ROOT.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Arms'

def parse(name):
    asset=SOURCE/(name+'.bytes')
    check=json.loads((ROOT/'checks'/(name+'.json')).read_text(encoding='utf8'))
    assert check['issues']==[],check['issues']
    expected=check['anchors']
    parts={}
    total=vertices=0
    with asset.open('rb') as f:
        def unpack(fmt):
            record=struct.Struct('<'+fmt)
            return record.unpack(f.read(record.size))
        assert f.read(4)==b'HAC2'
        count,bones=unpack('II')
        assert bones==0 and count==len(expected)
        for part in range(count):
            n,=unpack('H')
            key=f.read(n).decode()
            pivot=unpack('3f')
            assert key in expected and key not in parts
            x,y,z=expected[key]
            assert math.dist(pivot,(x,z,y))<1e-6,(name,key,pivot)
            nv,ni=unpack('II')
            assert 0<=nv<65535 and ni%3==0
            assert bool(nv)==bool(ni)
            assert ni==check['parts'].get(key,{}).get('tris',0)*3,(name,key,ni)
            xyz=[]
            swatches=set()
            for i in range(nv):
                row=unpack('8f4B')
                assert all(map(math.isfinite,row[:8]))
                assert .999<math.sqrt(sum(t*t for t in row[3:6]))<1.001,(key,i,row[3:6])
                assert row[-1]>0
                swatches.add(row[-4:])
                xyz.append(tuple(v+w for v,w in zip(row[:3],pivot)))
            triangles=unpack(str(ni)+'I')
            assert all(i<nv for i in triangles)
            if triangles:
                for offset in range(0,ni,3):
                    i,j,k=triangles[offset:offset+3]
                    assert len({i,j,k})==3
                    a,b,c=xyz[i],xyz[j],xyz[k]
                    x1,y1,z1=(v-w for v,w in zip(b,a))
                    x2,y2,z2=(v-w for v,w in zip(c,a))
                    squared=(y1*z2-y2*z1)**2+(z1*x2-z2*x1)**2+(x1*y2-x2*y1)**2
                    assert squared>1e-30,(name,key,'zero triangle',offset//3)
            parts[key]={'pivot':pivot,'triangles':ni//3,'vertices':nv,'colors':len(swatches)}
            if xyz:
                parts[key]['bounds']=[[min(axis),max(axis)] for axis in zip(*xyz)]
            total+=ni//3
            vertices+=nv
        assert f.read(1)==b''
    assert total==check['triangles'] and total<35000
    assert parts['Magazine']['pivot']==parts['MagWell']['pivot']
    assert parts['Grip']['pivot']==(0,0,0)
    assert parts['RearSight']['pivot'][0:2]==parts['Sight']['pivot'][0:2]
    assert parts['Muzzle']['pivot'][2]>parts['Sight']['pivot'][2]
    for key in ('Magazine','Round','Trigger','Frame')+ (('Bolt','ChargingHandle') if name=='Carbine' else ('Slide',)):
        assert parts[key]['triangles']>0
    report={'name':name,'count':count,'vertexCount':vertices,'triangles':total,'parts':parts}
    (ROOT/'checks'/(name+'-resource.json')).write_text(json.dumps(report,indent=2))
    print('PASS',name,total,'triangles,',vertices,'vertices,',sum(1 for k in parts if parts[k]['triangles']),'moving or static meshes,',len(parts),'pivots')
for name in ('Pistol','Carbine'): parse(name)
