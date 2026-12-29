# Hollow Acre arms

The **Kestrel A9** service pistol and **Harrier C4** carbine are original game props. The Blender files contain editable meshes, modifiers, material studies, a studio camera and a lighting rig.

## Source and exports

| Blender scene | Unity resource | Rigid meshes | Triangles | Split vertices |
| --- | --- | ---: | ---: | ---: |
| Pistol.blend | Pistol.bytes | 5 | 22,160 | 27,470 |
| Carbine.blend | Carbine.bytes | 6 | 34,425 | 43,447 |

The studio uses Blender 5.2.3. The source folder sits beside the Unity project folder **HollowAcre** and **Authoring/acre_mesh.py**. The exporter stores each part as one HAC2 mesh with sRGB vertex colors, surface roughness, normals and UVs. The game supplies lighting, highlights, the illuminated reflex reticle, motion, interaction and sound.

## Edit a saved prop

Open the final .blend file and expand the part collections. The origin matches the dominant controller center. Blender uses meters with +X right, +Y forward and +Z up. Unity uses +X right, +Y up and +Z forward. The exporter swaps the last two axes.

Parent new cosmetic pieces to the relevant **PIVOT** empty and copy a neighboring mesh’s **part** property. Keep all empty **anchor** names intact. Each top cartridge and the brass visible through the side windows belong to **Round**, parented to **Magazine**. Both disappear when that magazine is empty. **Slide** moves on the A9. The C4 uses separate **Bolt** and **ChargingHandle** objects. Each model has its own **Trigger**.

From PowerShell in this source folder, set the path to Blender and use the saved scene to refresh an export.

~~~powershell
$blender = 'C:\Program Files (x86)\Steam\steamapps\common\Blender\blender.exe'
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python .\build.py -- Pistol --stage final --reopen --write --views hero,aim,well,mag,empty
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python .\build.py -- Carbine --stage final --reopen --write --views hero,aim,well,mag,empty
python -B .\verify_exports.py
~~~

Omit **--write** to leave the active Unity resources untouched. Omit **--reopen** to regenerate the .blend file from **surface.py**, **pistol.py** or **carbine.py**. Regenerating a file replaces edits made by hand, so save a separate copy first.

## Review views

**hero**, **left**, **right**, **top** and **reverse** show the exterior. **aim** and **pov** check the player’s sightline. **muzzle**, **port**, **slide**, **well**, **load**, **mag** and **empty** show the moving parts and internal openings. The carbine also has **optic** and **stock**. Use **--neutral** for clay shading.

The **checks** folder records evaluated part counts, issues and socket positions in Blender space. The resource verifier reads the files Unity consumes, checks the transforms, indices, finite values, normals and triangle areas, then writes Unity-space bounds and counts. The Blender previews use studio lighting and show the reticle aperture without the game’s dynamic dot.
