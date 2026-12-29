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
- **-updateproof** requests the latest public release through the game panel. The assertion expects the installed version to be current. To use an older build to verify a newer stable release, set **ACRE_EXPECT_UPDATE** to its three-part version number without the leading v.
- **-multiplayer** expects three test players with distinct **ACRE_NAME** and **ACRE_SHOTS** values and the same **ACRE_LOCALPORT**. Use a loopback server on that port. Set **ACRE_BLACKOUT=1** on all players to test the shared power constraint.
- **-reel -rushes** exports selected frames. The full **-reel** writes about 8.2 GB of raw video at 1600 × 900. Use **Authoring/dub.py** with the QA folder name under **qa/** to render the edited preview. The script imports NumPy, SciPy, SoundFile and imageio-ffmpeg.

The automated players drive simulated controls. Multiplayer fixtures position operators at the test sites and advance the briefing. Desktop captures and simulated XR input do not measure frame rate, comfort or tracking on a physical headset.

## Models and environment

The playable meshes, surfaces and audio are already in **HollowAcre/Assets/HollowAcre/Resources**. Rebuilding those assets is optional. **Authoring/Officer.blend**, **Authoring/Specimen3199.blend** and the two [armory scenes](ArmsArt/README.md) can be edited in Blender 5.2.3. Character posing, eye movement, gait, inertia and controller response run in Unity.

**Authoring/acre_mesh.py** defines the HAC2 export. To regenerate a complete set from scratch, use Blender background mode to run **operator_kit.py** and **specimen.py**, then export the full [A9 and C4](ArmsArt/README.md), run **distance.py**, and finally run **patina.py** once on the fresh outputs to bake ambient occlusion. These generator scripts overwrite the corresponding working assets. Work on copies to preserve hand edits. **ground.py** uses NumPy and SciPy to generate the contact and stain atlas from the fixture list.

## Lighting and printed materials

The room and farm ship with their baked lighting under **Resources/Art**. No baking is needed to build the game. If you change static geometry or lamp placement, set **ACRE_BAKE** to **1** in a desktop QA process and run **-gallery**. In the directory set by **ACRE_SHOTS**, the player writes **Depot.dat**, **Grounds.dat** and **lamps.txt**. From the repository root, with NumPy, SciPy and embreex installed, run the following.

~~~powershell
python Authoring/relight.py $env:ACRE_SHOTS
python Authoring/ground.py (Join-Path $env:ACRE_SHOTS 'lamps.txt')
~~~

Rebuild after the bake. Look for both **HA_BAKE** lines in the player log to confirm all surface charts bound. Set **ACRE_REDUCED** to **1** to exercise the Quest 2 foliage and anti-aliasing settings in desktop QA. This does not measure headset performance.

**Authoring/Survey.cs** and **Authoring/Canopy.cs** are separate Windows print and foliage generators. Each takes the path of its output PNG as the only argument. Compile each separately with the .NET Framework C# compiler and System.Drawing. Their outputs are already included as **Survey.png** and **Canopy.png**.

See the [art, sound and license credits](LICENSE.md).
