# Install and update Hollow Acre

## On a Quest 2 or 3

Use the [latest stable release](https://github.com/zinovykargman-commits/HollowAcre/releases/latest). Each player needs the same game version on their headset. The room host also needs the PC server. Air Link is separate from a standalone APK install.

### USB install on Windows

1. Enable developer mode on the headset and connect it by USB with a data cable. Put it on long enough to approve USB debugging on the trusted computer. Follow [Meta’s setup guide](https://developers.meta.com/vr/documentation/native/android/ts-adb/) if the prompt is missing.
2. Open **HollowAcre-USB.exe**. If it asks for Platform Tools, use **Get Platform Tools** to open [Google’s download page](https://developer.android.com/tools/releases/platform-tools), extract the Windows ZIP and use **Choose ADB** to select **adb.exe**.
3. Confirm that the app shows your headset model, then choose **Install Hollow Acre**. Keep USB connected until the installer reports the installed version. It checks the release hash, targets a single recognized Quest by its device ID and keeps existing game data. No other Android device is an installation target.
4. Open the headset's app library, find **Unknown Sources** and launch **Hollow Acre**. Once installed, the game runs on the headset. No cable is needed to play.

If you have the original v1.0.0 Windows installer, get the latest one to avoid an older .NET connection error when fetching the APK. The installer expects the APK from the same release. It uses **HollowAcre.apk** in its folder if present, otherwise it downloads that release's APK from GitHub. If an older copy is sitting next to the installer, replace the old file before updating. The Windows utilities are unsigned. Download them only from the intended release and compare their SHA-256 values with **SHA256SUMS.txt**.

### Manual ADB install

Use [Android Platform Tools](https://developer.android.com/tools/adb). In a terminal with adb on your path, run the first command to identify the authorized Quest. In the second command, replace QUEST_SERIAL with its specific serial and give the path to the signed APK.

~~~text
adb devices -l
adb -s QUEST_SERIAL install -r HollowAcre.apk
~~~

On Windows you can run these from the extracted Platform Tools directory using **.\adb.exe** in place of **adb**. A charging icon alone does not indicate an authorized USB connection. An empty list means the PC cannot see a debugging device. If the status is **unauthorized**, check the prompt inside the headset.

## New releases

**Moving to 1.3.0** requires an update on every headset. Close the earlier PC server, extract the new ZIP to a fresh folder, and start the server from there. Version 1.3 uses a new room protocol for the shared fixtures, rescues and second mission. The server rejects older clients before a slot is assigned.

The game’s **Updates → Check / Download** button checks GitHub when pressed. If a later stable release contains **HollowAcre.apk**, press again to open its download link. Installation depends on Horizon OS permissions. Downloading an APK alone may leave it in the browser’s downloads. Use the USB instructions above if required.

For an in-place update, use a newer build signed with the same key. Do not remove an installed copy to fix a signature mismatch without first considering its saved settings.

## Host a squad

See the [server guide](../CoopServer/README.md) for Internet and LAN rooms. Only the PC running the room needs the extracted server folder. All players, including that PC's owner, join from the Quest game.

[Return to controls and mission guide](../README.md)
