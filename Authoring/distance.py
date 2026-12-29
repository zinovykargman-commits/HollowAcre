"""Author inexpensive world and teammate versions without changing the original .blends."""
import bpy, sys, json, math, os, pathlib
here=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(here))
from acre_mesh import export
art=here.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'
pistol_only = '--pistol-only' in sys.argv
for name in (['Pistol'] if pistol_only else ['Pistol','Carbine']):
    bpy.ops.wm.open_mainfile(filepath=str(here.parent/'ArmsArt'/(name+'.blend')),load_ui=False,use_scripts=False)
    scene=bpy.context.scene
    coords=json.loads(scene['anchors'])
    for ob in scene.objects:
        if ob.type!='MESH':
            if ob.type in ['FONT','CURVE']:ob['noexport']=True
            continue
        if ob.hide_render or ob.get('noexport'):continue
        if max(ob.dimensions)<.017 and ob.get('part') not in ['Round','Trigger']:
            ob['noexport']=True
            continue
        for mod in ob.modifiers:
            if mod.type=='BEVEL':mod.show_viewport=False
        if len(ob.data.polygons)>12:
            red=ob.modifiers.new("Distance silhouette",'DECIMATE')
            red.ratio=.39
    bpy.context.view_layer.update()
    export(art/'Arms'/('World'+name+'.bytes'),coords)
if pistol_only: sys.exit(0)
bpy.ops.wm.open_mainfile(filepath=str(here/'Specimen3199.blend'),load_ui=False,use_scripts=False)
bones=bpy.data.armatures[0].bones
coords={'Skin':(0,0,0)}
for b in bones:coords[b.name]=tuple(b.head_local)
# Keep indices in the same order as the full rig.
import struct
with (art/'Art'/'Specimen.bytes').open('rb') as f:
    sig,parts,nb=struct.unpack('<4sii',f.read(12))
    names=[f.read(struct.unpack('<H',f.read(2))[0]).decode('utf-8') for _ in range(nb)]
for ob in bpy.context.scene.objects:
    if ob.type!='MESH':continue
    if ob.name.startswith(('Cheek incision','Neck cord','Ear recess','Lid fold','Nose ridge')):ob['noexport']=True;continue
    if len(ob.data.polygons)<18:continue
    red=ob.modifiers.new("Distance skin",'DECIMATE')
    red.ratio=.63 if ob.name.startswith(('Tapetum','Pearl')) else .288 if ob.name.startswith(('Cranium','Digit','Upper limb','Haunch')) else .207
bpy.context.view_layer.update()
export(art/'Art'/'WorldSpecimen.bytes',coords,names)
