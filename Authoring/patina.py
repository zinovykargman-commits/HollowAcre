"""Bake short-range cosine-weighted ambient occlusion into fresh HAC2 exports.
Run in Blender after exporting the source art and the reduced meshes, once per export.
The reference pose uses isolated hands and detachable magazines, so a moving part
doesn't leave the darkness of its previous position on a different part.
"""
import math, struct, io, sys, time
from pathlib import Path
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from collections import defaultdict
here=Path(__file__).resolve().parent
root=here.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'
args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
source=Path(args[0]) if args and not args[0].startswith('--') else None
N=40
samples=[Vector((math.sqrt((i+.5)/N)*math.cos(2.39996323*i),math.sqrt((i+.5)/N)*math.sin(2.39996323*i),math.sqrt(1-(i+.5)/N))) for i in range(N)]
Z=Vector((0,0,1))
def bake(dest):
    data=bytearray(((source/dest.name) if source else dest).read_bytes())
    f=io.BytesIO(data)
    sig,pc,bc=struct.unpack('<4sII',f.read(12))
    assert sig==b'HAC2'
    def name():return f.read(struct.unpack('<H',f.read(2))[0]).decode()
    for _ in range(bc):name()
    stride=36 if not bc else 56
    faces=[];v=[];n=[];attrs=[];joints=defaultdict(list)
    works=dest.stem in ('Works','WorldWorks')
    gear=dest.stem=='Operator' or works;organic=bc>0
    for _ in range(pc):
        tag=name();x,y,z,nv,ni=struct.unpack('<3fII',f.read(20))
        offset=Vector((x,y,z))
        if works:
            if tag in ('Head1','Coat1'):offset.x+=2.1
            if tag.startswith(('Bicep.','Hand.','Arm.')):offset.x+=.36 if tag[-1]=='R' else -.36
        if tag.startswith(('Index.','Grip.','Glove.')):offset.x+=1.5 if tag[-1]=='R' else -1.5
        if tag in ('Magazine','Round'):offset.x+=1
        if tag.startswith(('Upper.','Fore.')):offset.x+=.38 if tag[-1]=='R' else -.38
        start=len(v)
        for j in range(nv):
            cur=f.tell()
            xyz=struct.unpack_from('<6f',data,cur)
            f.seek(stride,1)
            pt=Vector(xyz[:3])+offset
            v.append(pt);n.append(Vector(xyz[3:6]).normalized());attrs.append(cur+32)
            if not gear and not organic:joints[tuple(int(round(c*50000)) for c in pt)].append(len(v)-1)
        idx=struct.unpack('<%dI'%ni,f.read(4*ni))
        faces.extend((start+idx[i],start+idx[i+1],start+idx[i+2]) for i in range(0,ni,3))
    assert f.tell()==len(data)
    tree=BVHTree.FromPolygons(v,faces,all_triangles=True)
    radius=.194 if organic else .091 if gear else .024
    bias=.00165 if organic else .00086 if gear else .00026
    strength=.58 if organic else .673 if gear else .569
    edge=[0.]*len(v)
    for ids in joints.values():
        if len(ids)<2:continue
        mean=sum((n[i] for i in ids),Vector())/len(ids)
        for i in ids:edge[i]=min(1.,max(0.,(1-mean.length)*4.7))
    shadow=[];neighbours=[set() for _ in v]
    for i,j,k in faces:
        neighbours[i].update((j,k));neighbours[j].update((i,k));neighbours[k].update((i,j))
    for i,pt in enumerate(v):
        normal=n[i];ref=pt+normal*bias
        rot=Z.rotation_difference(normal).to_matrix()
        value=0.
        for direction in samples:
            hit=tree.ray_cast(ref,rot@direction,radius)[3]
            if hit is not None:value+=1.-.93*hit/radius
        shadow.append(value/N)
    for i,ofs in enumerate(attrs):
        rough=data[ofs+3]
        if rough>=251:continue
        adj=neighbours[i]
        ao=shadow[i]
        if adj:ao=.763*ao+.237*sum(shadow[k] for k in adj)/len(adj)
        # The same vertex colors feed direct and indirect lights. Raise the floor
        # so the player's headlamp can still find small features in deep creases.
        value=math.sqrt(max(.16,1-strength*ao*1.38))
        if edge[i] and rough<184:
            value+=.137*edge[i]*max(0.,1-ao*2.5)
        for c in range(3):
            data[ofs+c]=min(255,round(data[ofs+c]*value))
    dest.write_bytes(data)
    print(dest.name,'mean occlusion',round(sum(shadow)/len(shadow),3),'vertices',len(v),flush=True)
for obj in ['Art/Operator','Art/Works','Art/WorldWorks','Art/Specimen','Art/WorldSpecimen','Arms/Pistol','Arms/Carbine','Arms/WorldPistol','Arms/WorldCarbine']:
    if '--works-only' in sys.argv and obj not in ('Art/Works','Art/WorldWorks'):continue
    if '--pistol-only' in sys.argv and obj not in ('Arms/Pistol','Arms/WorldPistol'):continue
    if '--operator-only' in sys.argv and obj!='Art/Operator':continue
    bake(root/(obj+'.bytes'))
