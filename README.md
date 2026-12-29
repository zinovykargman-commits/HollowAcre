# Hollow Acre

**Two co-op horror missions for Quest 2 and 3**  ·  1–4 players  ·  Standalone VR

At Hollow Acre, a missing operator is calling from the barn. At the spillway, a stranded worker wants you to open the lift. The same voice is coming from a pipe.

![Hollow Acre under moonlight, seen from the extraction lane](Guide/yard.jpg)

[**Download the Quest APK**](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre.apk)  ·  [**Windows room server**](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre-Server.zip)  ·  [USB installer for Windows](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre-USB.exe)  ·  [Watch the in-engine preview](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre-Preview.mp4)  ·  [Watch the 22-second range drill](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre-Handling.mp4)

**Use the 1.3.1 APK on every headset in the room.** The 1.3.0 Windows server still works. If your host is running 1.2 or earlier, extract the new server ZIP into a fresh folder.

[West intake · 24 s](https://github.com/zinovykargman-commits/HollowAcre/releases/download/v1.3.1/HollowAcre-WestIntake.mp4) · [Treat and escort Voss · 22 s](https://github.com/zinovykargman-commits/HollowAcre/releases/download/v1.3.1/HollowAcre-Relief.mp4) · [Paddock firefight · 11 s](https://github.com/zinovykargman-commits/HollowAcre/releases/download/v1.3.1/HollowAcre-Paddock.mp4)

These are single takes from the desktop player with staged starting positions and simulated controller inputs. The sound comes from the game.

Both missions include gunfire, sudden sounds and a brief close-range scare when your operator goes down.

## First deployment

Install the [signed APK](https://github.com/zinovykargman-commits/HollowAcre/releases/latest) on each headset. This is a sideload build for Quest 2 and 3 with Touch controllers. For a USB install, enable developer mode on the headset and approve USB debugging on a trusted computer. See [Meta's ADB guide](https://developers.meta.com/vr/documentation/native/android/ts-adb/).

On Windows, **HollowAcre-USB.exe** looks for Android Platform Tools, checks the connected Quest model and verifies the APK against the release hash before it installs. It uses the corresponding APK beside the installer or retrieves it from this GitHub release. If needed, extract [Google's Platform Tools](https://developer.android.com/tools/releases/platform-tools) and choose **adb.exe** in the installer. The [manual install](Guide/INSTALL.md) works without the Windows helper.

Open **Hollow Acre** from the headset's **Unknown Sources** library. Stand upright, face forward and choose **Fit First** or **Body Fit**. Extend both hands straight ahead at shoulder height, shoulder-width apart. Keep your thumbs up and wrists straight until the fit saves. Looking down lets you inspect your vest. Lower your head and torso physically to crouch. The body estimates elbows, hips and feet from the headset and two controllers.

- **Play Solo** starts offline. Pick **3199 / Hollow Acre** or **098 / Low Water**, select a weapon and choose **Begin Briefing**.
- **Explore** opens the armory for practice. Face the three targets opposite the weapons bench and press **X** to reset and refill. Press **Y** to bring back the panel.
- **Join a Squad** connects to a Windows room. Only the host needs a PC during multiplayer.

## Playing from different houses

1. On the host PC, extract the **entire** [server ZIP](https://github.com/zinovykargman-commits/HollowAcre/releases/latest/download/HollowAcre-Server.zip). Run **HollowAcre-Server.exe** and leave the dashboard open.
2. Select **Start Internet playtest**. When it says **ONLINE**, choose **Copy invite** and share it privately with the group. Use a fresh invite each session.
3. On every headset, including the host's, choose **Join a Squad**. Paste the invite, or enter the room words with hyphens and the eight-digit PIN in their separate fields. Press **Connect**.
4. The first headset to join leads the squad and selects the site and difficulty. Pick a weapon and **Ready Up**. Once everyone is ready, the leader can select **Begin Briefing**.
5. After the mission, choose **Regroup at Armory** for another run. Close Internet play on the PC to expire the invite. **Stop server** also closes the local room.

The PC hosts the room, forwards gameplay traffic and retains the latest mission snapshot. The lead headset simulates the encounter. Leadership transfers if it disconnects. Internet play uses a temporary [Cloudflare Quick Tunnel](https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/) with no uptime guarantee. Anyone with the full invite can use an open slot. Use a separate party call for voice chat. [Host instructions and privacy details](CoopServer/README.md)

![Squad at the deployment terminal](Guide/room.jpg)

## Pick a mission

Your headset remembers your fastest extraction for each site, difficulty and crew size. The farm records live captures and tagged kills separately. Low Water tracks clean evacuations separately from runs with downs or resupplies. Only successful runs with the same squad from start to finish count.

![The armory with both weapons at the issue counter](Guide/station.jpg)

Officer Mercer briefs the squad at the counter. Captions are available in **Controls**. Raise your free wrist to see the local map, objective, health and remaining ammunition.

### SCP-3199 · Hollow Acre

Freeze the pump house, hatchery and barn nests. Press each control with a free hand or hold **X** beside it until the indicator turns blue. Listen for a loose egg tapping faster. Grip the shell or hold **X** as frost spreads across it.

Stop firing when the adult staggers to buy time for a reload. If you keep hitting it, watch for the shoulder turn and a sudden charge across your sight. The adult can withstand 29 carbine or 22 pistol body hits.

- For a live capture, activate the lure, keep the squad outside the pen, then close the gate with the adult inside.
- If the adult falls, finish freezing all three nests. Approach the remains and grip the torso or hold **X** to tag it.

Bring every surviving operator back to the truck and hold the extraction switch.

The leader can switch **Standard** to **Blackout** before deployment. In Blackout, the farm loses most of its lighting, hatchlings arrive sooner and the generator can run only one cryo unit at a time. Work the same switch together while someone watches the door.

Explore the workshop and the runoff ditch. Grip a handle to move nearby doors and drawers, or face it and tap **X**. Closing a locker or crouching behind solid cover can break the creature’s line of sight. Dropped equipment can give your position away. Toss a loose magazine toward a patch of hard ground and listen for the adult to change direction before you move.

### SCP-098 · Low Water

![View from the freight lift into the flooded station](Guide/wetwell.jpg)

Start the west intake and east relay pumps. Hold each red button until its gauge rises and the motor starts. You can split up to run them at the same time. Once the water recedes, find Voss in the change room and Hale at the clarifier. Grip the bandaged forearm until the fresh dressing locks in place. A grip on the worker’s shoulder or holding **X** beside him also gives aid. Stay close and lead both men back to the lift. Get everyone onto the deck, keep your hands clear of the folding gate and hold the lift switch. If someone steps through the doorway, the gate reopens.

Once a running pump shows **HOLD TO VENT**, release the starter and press it again. Its discharge can draw the pack for a few seconds. Switch off your lamp and slip away. Firing, aiming a light directly at a crab or getting too close can spoil the diversion. Watch the gauge as pressure recovers over 24 seconds.

After a worker gets up, grip his shoulder or face him and hold **X** to make him wait quietly for nine seconds. He raises his palm to confirm. Repeat to resume early. A teammate can use the same gesture to take the lead.

Watch the overhead pipes and vents. The surgeon crabs hunt in packs and imitate voices. Two ordinary hits or one critical hit can drop a crab. Green marks reveal where a wounded one has gone. In **Blackout**, the pumps take longer to start and the pack moves sooner.

| Kestrel A9 · 15 rounds · semi-auto | Harrier C4 · 30 rounds · automatic |
| --- | --- |
| ![Service pistol](Guide/a9.jpg) | ![Patrol carbine](Guide/c4.jpg) |

## Touch controls

| Action | Control |
| --- | --- |
| Select a menu item | Right trigger |
| Move, sprint, turn | Left stick, click left stick while moving, right stick |
| Pick up a weapon | Reach for the handle on the workbench and keep holding either grip |
| Draw or stow | Hold a grip at your right hip to draw. Release there to stow. A panel selection starts here. |
| Drop and recover | Release the grip away from your hip. Reach down and grip again. In the field, **Y → Return Gun to Hip** recovers an unreachable weapon. |
| Change hands | Grip the handle with both hands and let go with the first hand |
| Fire or brace | Squeeze the trigger on your gun hand. Hold the other grip against the weapon to support it. |
| Remove a magazine | Press **A**, or grip the baseplate with your free hand and pull it clear |
| Reload | Grip one of the three amber tabs on your vest. Align the top of the magazine below the well and push up. |
| Chamber | Grip the slide or charging handle, pull fully back, then release |
| Release a locked action | Click the stick on your gun hand after seating a fresh magazine |
| Headlamp | **B** |
| Use equipment, treat or extract | Hold **X** near the target. You can also press a switch with your free hand. |
| Drag and revive | Grip a downed teammate’s shoulder, move back, then stay still and hold to revive. Hold **X** nearby to revive in place. |
| Check map, health and ammunition | Raise your free wrist into view during the mission. Use your left wrist when the weapon is stowed. |
| Open or close the panel | **Y**. The mission keeps running. |

Both optics use a red dot. Raise the sight to one eye until you can see the dot through the glass. Moving outside the window hides it.

At a supply case you can hold a partial magazine against the tray until it clicks. This quietly fills that magazine. Press the case switch or use **X** to refill all three pouches and restore up to 16 health. Opening the case can attract nearby enemies. Both methods count as resupplies.

The raised wrist shows the casualty with the least time left by operator number, compass bearing, distance and seconds remaining. The compass is north-up. **CLOSE** means the casualty is within reach of a short step.

A tactical reload keeps a chambered round. Cycling a loaded weapon ejects that round. Return a partial magazine to an empty pouch or pick it up from the floor. Equipment belongs to its operator. Teammates can see your magazine land and see you recover it.

Choose **Explore** or **Walk the Armory**, turn around at the counter and use the three practice plates. Face the plates and press **X** to reset and refill. The **Controls** panel has 30° and 45° snap turns, smooth turning, tips and caption settings.

## Updates and status

**v1.3.1** adds the recovery route, a stagger response, articulated creature falls, red blood and green fluid, pump diversions, worker signals, quiet refills and route records. The preview camera and the operators’ head movement are steadier. The game still uses tracked head motion in VR.

Open **Updates → Check / Download** in the game. The first press checks this repository's latest stable version. A second press on a new release opens the signed APK link in the Quest browser. Horizon OS controls installation. If the browser only downloads the file, use the USB route with the matching installer. Keep all players on the same version.

Both missions have been completed in desktop tests. Scripted OpenXR tests cover Touch interactions, body fit, sight alignment and both close-range attacks. Four local clients exercised the PC server with simulated delay, including a leader change during the escort. Quest 2 and 3 frame rates, hand fit on real headsets and a live session between households remain unverified. Screens and preview footage were captured in Unity.

[Build and test the source](BUILD.md)  ·  [Credits and license](LICENSE.md)  ·  [All releases](https://github.com/zinovykargman-commits/HollowAcre/releases)

Adapted from [SCP-3199, “Humans, Refuted”](https://scp-wiki.wikidot.com/scp-3199) by bittermixin and [SCP-098, “Surgeon Crabs”](https://scp-wiki.wikidot.com/scp-098) by DrEverettMann, under [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/).
