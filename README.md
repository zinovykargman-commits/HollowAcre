# Hollow Acre

**A standalone Quest horror mission for 1–4 players**  ·  SCP-3199  ·  Night operations

The night shift heard a missing operator calling from the barn. The operator was sitting beside them.

![Hollow Acre under moonlight, seen from the extraction lane](Guide/yard.jpg)

[**Download the Quest APK**](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre.apk)  ·  [**Windows room server**](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre-Server.zip)  ·  [USB installer for Windows](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre-USB.exe)  ·  [Watch the in-engine preview](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre-Preview.mp4)

## First deployment

Install the [signed APK](https://github.com/zinovykargman-commits/HollowAcre/releases/latest) on each headset. This is a sideload build for Quest 2 and 3 with Touch controllers. For a USB install, enable developer mode on the headset and approve USB debugging on a trusted computer. See [Meta's ADB guide](https://developers.meta.com/vr/documentation/native/android/ts-adb/).

On Windows, **HollowAcre-USB.exe** looks for Android Platform Tools, checks the connected Quest model and verifies the APK against the release hash before it installs. It uses the corresponding APK beside the installer or retrieves it from this GitHub release. If needed, extract [Google's Platform Tools](https://developer.android.com/tools/releases/platform-tools) and choose **adb.exe** in the installer. The [manual install](Guide/INSTALL.md) works without the Windows helper.

Open **Hollow Acre** from the headset's **Unknown Sources** library. Stand upright, face forward and choose **Body Fit**. Extend your arms at shoulder height and hold still. Looking down lets you inspect your vest. Lower your head and torso physically to crouch. The body estimates elbows, hips and feet from the headset and two controllers.

- **Play Solo** starts offline. Select a weapon, then **Begin Briefing**.
- **Explore** opens the armory for practice. Face the three targets opposite the weapons bench and press **X** to reset and refill. Press **Y** to bring back the panel.
- **Join a Squad** connects to a Windows room. Only the host needs a PC during multiplayer.

## Playing from different houses

1. On the host PC, extract the **entire** [server ZIP](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre-Server.zip). Run **HollowAcre-Server.exe** and leave the dashboard open.
2. Select **Start Internet playtest**. When it says **ONLINE**, choose **Copy invite** and share it privately with the group. Use a fresh invite each session.
3. On every headset, including the host's, choose **Join a Squad**. Paste the invite, or enter the room words with hyphens and the eight-digit PIN in their separate fields. Press **Connect**.
4. Choose weapons and **Ready Up**. The first headset to join leads the squad. Once everyone is ready, the leader can select **Begin Briefing**.
5. After the mission, choose **Regroup at Armory** for another run. Close Internet play on the PC to expire the invite. **Stop server** also closes the local room.

The PC hosts the room, forwards gameplay traffic and retains the latest mission snapshot. The lead headset simulates the encounter. Leadership transfers if it disconnects. Internet play uses a temporary [Cloudflare Quick Tunnel](https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/) with no uptime guarantee. Anyone with the full invite can use an open slot. Use a separate party call for voice chat. [Host instructions and privacy details](CoopServer/README.md)

![The deployment screen with three operators ready for Blackout](Guide/room.jpg)

## The assignment

![The armory with both weapons at the issue counter](Guide/station.jpg)

Officer Mercer gives a voiced, subtitled briefing. Freeze the pump house, hatchery and barn nests. Hold the cryo controls until their indicators turn blue. Freeze loose eggs before they hatch. Bullets can stagger the adult. To contain it, activate the lure, keep the squad outside the pen, then close the gate with the adult inside. Bring every surviving operator back to the truck.

The leader can switch **Standard** to **Blackout** before deployment. In Blackout, the farm loses most of its lighting, hatchlings arrive sooner and the generator can run only one cryo unit at a time. Work the same switch together while someone watches the door.

| Kestrel A9 · 15 rounds · semi-auto | Harrier C4 · 30 rounds · automatic |
| --- | --- |
| ![Service pistol](Guide/a9.jpg) | ![Patrol carbine](Guide/c4.jpg) |

## Touch controls

| Action | Control |
| --- | --- |
| Select a menu item or fire | Right trigger |
| Move, sprint, snap turn | Left stick, click left stick while moving, right stick |
| Armory pickup | Point at a weapon on the bench and squeeze right grip |
| Support the weapon | Left grip at the support position |
| Release a magazine | **A** or grip its base with your left hand and pull it clear |
| Reload | Left grip at a chest pouch, then push the magazine into the well |
| Chamber | Grip the pistol slide or carbine charging handle, pull fully back and release |
| Release a locked action | Click the right stick after seating a fresh magazine |
| Headlamp | **B** |
| Use equipment, revive, extract | Hold **X** near the target |
| Check health, ammunition and objective | Raise your left hand into view |
| Open or close the panel | **Y**. The mission keeps running. |

There are three spare magazines on the vest. Return a partially used one to an empty pouch or pick it up soon after dropping it. A round left in the chamber is retained during a tactical reload. Cycling a loaded weapon ejects the chambered round.

## Updates and status

**v1.1.0** rebuilds the armory around a workbench and a marked survey map. The farm has new landmarks, weathered buildings and baked lighting. Look for the tractor by the pump house and the bare elm near the hatchery. Read each cryo unit’s status on the machine itself. The PC server is unchanged.

Open **Updates → Check / Download** in the game. The first press checks this repository's latest stable version. A second press on a new release opens the signed APK link in the Quest browser. Horizon OS controls installation. If the browser only downloads the file, use the USB route with the matching installer. Keep all players on the same version.

The desktop test players and a simulated OpenXR runtime exercised the mission, controller inputs, reloads, co-op and replay. A temporary Internet session tested four client connections from one PC. Physical Quest 2 and 3 performance, fit and a session across different households remain unverified. Screens and the preview were captured in Unity.

[Build and test the source](BUILD.md)  ·  [Credits and license](LICENSE.md)  ·  [All releases](https://github.com/zinovykargman-commits/HollowAcre/releases)

Adapted from [SCP-3199, “Humans, Refuted”](https://scp-wiki.wikidot.com/scp-3199) by bittermixin, under [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/).
