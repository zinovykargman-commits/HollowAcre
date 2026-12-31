# Build Hollow Acre

Open **HollowAcre/** with Unity **6000.7.0f1** and Android Build Support, including its SDK, NDK and OpenJDK. Use a short path such as D:\HA to stay within the path limits of native Android tools. Windows Build Support with Mono is used for the optional desktop checks.

## Android

The single startup scene is **Assets/HollowAcre/Operation.unity**. **Scripts/Type.cs** creates the operation at runtime. The farm, armory and characters appear on entering play. **Editor/Build.cs** configures the build, OpenXR and the Touch and Touch Plus profiles. Use a separate clone if you have another Unity editor open on the project.

Run in PowerShell from the folder containing this file. Set the Unity path if you use another install location.

~~~powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe'
$env:HA_WORK = (Get-Location).Path
$project = (Resolve-Path '.\HollowAcre').Path
& $unity -batchmode -quit -projectPath $project -buildTarget Android -executeMethod HollowAcre.EditorTools.Build.Android -logFile "$env:HA_WORK\android.log"
~~~

The APK is written to **apk/HollowAcre.apk**. The project uses ARM64, IL2CPP, Vulkan, single-pass stereo and Unity OpenXR. The release build excludes the test harness.

The private release keystore and its password are deliberately excluded. With a fresh checkout, use Unity’s local development signature or configure your own keystore. The optional local build hook uses **signing/hollow-acre.keystore**, alias **hollowacre**, and **signing/key.txt** for a local key and alias with matching passwords. Keep the signing directory private. A differently signed build cannot upgrade the published app in place. For independent releases, change the Android package ID, repository and update URLs as well as the version and Android version code.

## Windows host and USB tool

1. Follow the [pinned helper instructions](CoopServer/vendor/README.md) to supply **CoopServer/vendor/cloudflared.exe**, or use the unmodified helper from the corresponding server release.
2. Run **.\CoopServer\Build.ps1**. The output is the five-file folder **CoopServer/build**. Distribute all five together.
3. After building the APK, run **.\QuestUSB\Build.ps1 -Verify**. This embeds a hash of that APK into the installer, then runs simulated device checks. The Windows utilities use .NET Framework, Windows Forms and the system C# compiler. No Android SDK files are bundled.

## Desktop verification

Using the same Unity command above, change **Android** after **-buildTarget** to **Win64**, set the method to **HollowAcre.EditorTools.Build.Qa** and choose a fresh log file. Wait for **HA_BUILD result=Succeeded**. Run the resulting player from the repository root, for example:

~~~powershell
$env:ACRE_SHOTS = (New-Item -Force -ItemType Directory -Path '.\qa\gallery').FullName
& .\playtest\HollowAcre.exe -gallery -screen-fullscreen 0 -logFile "$env:ACRE_SHOTS\player.log"
~~~

- **-gallery** captures the scene, weapon and creature poses and runs the range, body fit and mission checks. Look for **HA_BENCH**, **HA_MISSION_PROOF** and **HA_GALLERY_DONE**.
- **-flow** exercises selection, briefing, firing, reloading, navigable routes, all three nest interactions, containment, extraction and replay. Add **-blackout** for the darker variant. Check **HA_TOUR_END**.
- **-handling** checks grip, stow, throws, wall contact, recovery, support-hand alignment, body fit and downward views. **-practiceproof** checks a manual magazine swap with each hand, partial recovery, chambering, the physical switches and 256 magazine throws across uneven terrain.
- **-drainproof** tests Low Water pump operation, treatment, guiding both workers to the lift, extraction, and switching back to the farm. Add **-survival** for live pack AI, **-blackout** for hard mode, **-figures** for injury treatment with tracked hands, dressing closure and kneeling views, or **-fatal** for the unarmed defeat check. Check the **HA_LOW_END**, **HA_CAST_END** or **HA_DEEP_DEATH_END** result as appropriate.
- **-serviceproof** checks the physical grips, secondary button input, persistent state and stance calculations at the farm. **-practiceproof** also samples both terrain and the cargo deck and drops magazines on each.
- **-exitproof** tests the folding gate, hands at the threshold, aborted extraction, the truck, replay and personal records. Check **HA_EGRESS_END**. Desktop QA keeps record times in memory so tests cannot overwrite a player's saved results.
- **-wetproof** checks impacts and ejected cases over the drainage channel, flood water and drained concrete. Check **HA_WET_END**.
- **-beamproof** compares blocked and open helmet beams on both sites and rapidly switches glove and shell detail while rendering. Check **HA_BEAM_END**.
- **-glassproof** captures the reflection probes used on the operators’ lenses. This writes `GlassLight.bytes` to the QA output folder. To rebake, copy the result to `Assets/HollowAcre/Resources/Art` before rebuilding.
- **-briefproof** records the briefing gestures. **-horrorproof** checks creature motion, contact with the ground and the one-shot close attack when the player goes down.
- **-drill -rushes** captures first-person handling in the armory. Omit **-rushes** for the 22-second range clip. Run **python Authoring/drill_sound.py** followed by the name of the capture directory under **qa/** to mux the synced game sounds.
- **-depthproof** exercises the two stagger outcomes, nearby target priority, hatch warning, wrist rescue legibility, pressure sharing, lure rules, worker orders, guide transfer and quiet magazine refills. Check **HA_DEPTH_END**.
- **-ragproof**, **-crabfall** and **-fluidproof** exercise articulated falls, floor contact, hit effects and cleanup.
- **-paddockrun**, **-spillrun** and **-reliefrun** record continuous first-person takes. Add **-rushes** to save selected frames. For full recordings, point **ACRE_CAPTURE_ENCODER** at FFmpeg to stream frames during capture. Use **python DrainLab/EncodeRun.py** with the capture folder and output MP4 path to mux game audio. Install Pillow, NumPy and imageio-ffmpeg for the media tools.
- **-updateproof** requests the latest public release through the game panel. The assertion expects the installed version to be current. To use an older build to verify a newer stable release, set **ACRE_EXPECT_UPDATE** to its three-part version number without the leading v.
- **-multiplayer** expects three test players with distinct **ACRE_NAME** and **ACRE_SHOTS** values and the same **ACRE_LOCALPORT**. Use a loopback server on that port. Set **ACRE_BLACKOUT=1** on all players to test the shared power constraint. Set **ACRE_AID=1** on all three to include an incapacitation and rescue. The test uses simulated Touch input to drop, retrieve and reload each player's own equipment while both teammates observe. With **ACRE_HANDOVER=1**, start a fourth client with another name and folder. The first will disconnect in the field. The remaining three have to finish the same mission, extract and ready up again.
- **ACRE_ROTATE=1** keeps the same three remaining operators in the room and completes the other mission at the opposite difficulty. Allow up to three minutes for both deployments.
- **ACRE_LOW=1** selects the station in the multiplayer test. With four players, **ACRE_ESCAPE=1** and **ACRE_HANDOVER=1** defer the leader's departure until an escort is underway. Add **ACRE_TREAT=1** to use left and right tracked hands to dress both wounds while the remaining two clients watch. For either site, **ACRE_TOW=1** adds a drag to **ACRE_AID=1**. **ACRE_BATCH=1** tests shots arriving together, an old run, a duplicate and loss of tracking during a drag. **ACRE_FIXTURE=1** operates a shared switch on the farm. For a local WebSocket exercise set **ACRE_BRIDGE=1**, use the bridge port for **ACRE_LOCALPORT**, and put its eight-digit code in **ACRE_ROOMCODE**.
- **-waterreel -rushes** samples the station preview. Omit **-rushes** to record the engine mix, timing and 60 fps RGB frames. Set the output directory to **qa/take** and run **python Authoring/water_sound.py take** to encode. The two previews show staged runs with scripted operator and camera paths.
- **-paceproof** moves through nine views including three posed teammates. It logs Windows simulation time, frame intervals, managed allocations on the main thread and upper bounds on visible geometry. These counters exclude network processing and the geometry figures do not measure rasterized triangles. They are intended to compare changes on the same machine.
- **-reel -rushes** exports selected frames. The full **-reel** writes about 8.2 GB of raw video at 1600 × 900. Use **Authoring/dub.py** with the QA folder name under **qa/** to render the edited preview. The script imports NumPy, SciPy, SoundFile and imageio-ffmpeg.

The automated players drive simulated controls. Multiplayer fixtures position operators at the test sites and advance the briefing. Desktop captures and simulated XR input do not measure frame rate, comfort or tracking on a physical headset.

## Models and environment

The playable meshes, surfaces and audio are already in **HollowAcre/Assets/HollowAcre/Resources**. Rebuilding those assets is optional. **Authoring/Counter.blend**, **Authoring/Gloves.blend**, **Authoring/Officer.blend**, **Authoring/Works.blend**, **Authoring/Surgeon.blend**, **Authoring/Specimen3199.blend** and the two [armory scenes](ArmsArt/README.md) can be edited in Blender 5.2.3. Character posing, eye movement, gait, inertia and controller response run in Unity.

**Authoring/acre_mesh.py** defines the HAC2 export. To regenerate a complete set from scratch, use Blender background mode to run **cradles.py**, **operator_kit.py**, **cinder_worker.py**, **glove.py**, **surgeon.py** and **specimen.py**, then export the full [A9 and C4](ArmsArt/README.md), run **distance.py**, and finally run **patina.py** once on the fresh outputs to bake ambient occlusion. These generator scripts overwrite the corresponding working assets. Work on copies to preserve hand edits. **ground.py** uses NumPy and SciPy to generate the contact and stain atlas from the fixture list. **Counter.blend** contains the two stamped and rubber-lined rests. Their contact shapes and placement live in **GunView.SetOnStand**.

**kit_forms.py** supplies garment construction tools for the officer and workers. **crab_scale.py** generates the chitin maps with NumPy and SciPy. The game computes the surgeon crab’s gait and leg placements in **SurgeonPose.cs** and **SurgeonRig.cs**. The station and its lighting, reflections, instrument graphics and water are documented in [Authoring/LowWater.txt](Authoring/LowWater.txt).

For the optional creature animation reference, set **ACRE_MOTION=1** for a **-horrorproof** run. Copy **Motion3199.bin** from the capture to **Authoring**. In that directory run `blender -b Specimen3199.blend --python-exit-code 1 --python action3199.py` to attach nine editable actions sampled at 36 fps to the rig. The game drives the creature at runtime. **histology.py** builds its packed skin texture. **textile.py** builds the fabric detail map and requires Pillow, NumPy and SciPy.

## Lighting and printed materials

The room and farm ship with their baked lighting under **Resources/Art**. No baking is needed to build the game. If you change static geometry or lamp placement, set **ACRE_BAKE** to **1** in a desktop QA process and run **-gallery**. In the directory set by **ACRE_SHOTS**, the player writes **Depot.dat**, **Grounds.dat** and **lamps.txt**. From the repository root, with NumPy, SciPy and embreex installed, run the following.

~~~powershell
python Authoring/relight.py $env:ACRE_SHOTS
python Authoring/ground.py (Join-Path $env:ACRE_SHOTS 'lamps.txt')
~~~

Rebuild after the bake. Look for both **HA_BAKE** lines in the player log to confirm all surface charts bound. Set **ACRE_REDUCED** to **1** to exercise the Quest 2 foliage and anti-aliasing settings in desktop QA. This does not measure headset performance.

Compile the Windows art generators separately with the .NET Framework C# compiler and **/r:System.Drawing.dll**. **Survey.cs**, **Canopy.cs** and **Thicket.cs** each take the path to their own output PNG as the first argument. Run **Survey.exe Survey.png** for the farm board and **Survey.exe Spillway.png deep** for the station board, using the respective output paths under **Resources/Art**. **FieldKit.cs** takes three paths in order, **FieldKit.png**, the project’s font directory and **Workshop.png**. The generated textures are already in the project.

## Dead Air checks

In the desktop QA player, set **ACRE_SHOTS** to the destination for each test. Use a fresh process per option. Look for a final **failed=0** in its player log.

| Argument | Coverage |
| --- | --- |
| `-noteproof` | All six sites, copy, interruption, loss, archive and playback. Uses a temporary in-memory collection. |
| `-signalproof` | Both hands, cancellation, throw, floor contact, expiry and creature response. |
| `-windrun -rushes` | The cryo timer, abandoned pull, delayed start, power queue and simulated authority transfer. |
| `-paddockrun -discipline -rushes` | A controlled stagger, reload, physical fall and recovery seal. Omit `-discipline` for continuous fire. Add `-single` for the isolated hit check. |
| `-spillrun -rushes` | West intake, including the loud pressure branch. Add `-feather` for the quiet start. |
| `-reliefrun -answer -rushes` | An assisted rescue with a listening crab. Add `-ignore` to leave its call uninterrupted. |
| `-wardrun -rushes` | Physical key contact at the workshop recorder. |
| `-fuserun -rushes` | A tracked throw in the yard. Add `-wet` to move to the spillway. |

For the four-client escort handoff scenario, set **ACRE_GEAR**, **ACRE_AID**, **ACRE_HANDOVER**, **ACRE_TOW**, **ACRE_TREAT**, **ACRE_LOW**, **ACRE_ESCAPE**, **ACRE_BATCH** and **ACRE_ROTATE** to `1`. Set **ACRE_FEATHER** to `1` on all clients for a shared quiet start. Leave it unset for the grille reaction. Both variants have the departing leader leave immediately after the second dressing. Inspect **HA_MULTI_END** on all four clients and **HA_SHARED** on the three remaining clients in the quiet variant.

The runs use simulated controller movement. Some set up actors in advance, suppress unrelated spawns or supply aim assistance. They check the interaction and simulation in repeatable conditions. The `-rushes` option saves stills instead of a full capture. All QA entry points are excluded from the release APK.

See the [art, sound and license credits](LICENSE.md).
