# Hollow Acre • PC server 1.3.0

Use the 1.3.1 APK on every headset. The 1.3.0 Windows server supports this release. Keep everyone on the same APK so their pump, creature and escort states agree. If the PC runs an older server, extract the full server ZIP to a fresh folder before joining.

Host one room for up to four headsets from a Windows 10 or 11 PC. The PC adds no player slot. Keep the dashboard open while you play. You can minimize it.

## Play from different houses

1. Extract the **entire server folder** on the PC and open **HollowAcre-Server.exe**. A local room starts automatically.
2. Click **Start Internet playtest** once. Wait for **ONLINE**, then choose **Copy invite** and share it privately with your friends.
3. On each headset, enter the invite in the game’s address field. It consists of a few words separated by hyphens, a number sign and eight digits. If you use a separate code field, enter the words in the address field and all eight digits in the code field. Keep any leading zeros.
4. The dashboard fills one slot for each headset. The first player to join leads the squad. If the leader leaves, the longest-connected remaining player receives control with the latest mission snapshot.
5. Click **Close Internet** when finished. The invite expires, Internet players disconnect, and the local room stays open. **Stop server** ends the whole session.

Anyone with the full invite can join an available slot. Start a new Internet playtest to replace a shared invite. A fresh public hostname and random code are generated each time. Nearby players can join the same room through the LAN address. The **LAN code** setting applies only to direct connections.

Internet play uses the bundled 64-bit Windows Cloudflare helper. No account, headset VPN, port forwarding or administrator setup is needed. The host makes an outbound tunnel to a dedicated loopback game listener. The helper runs only after you choose **Start Internet playtest**. Neither program edits your firewall, router, services or startup configuration.

Cloudflare terminates the encrypted WebSocket connection and forwards the game traffic to the PC through its tunnel. This is a third-party [Quick Tunnel](https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/) for playtesting, with no uptime guarantee. Use it with friends you trust. See the [Cloudflare terms](https://www.cloudflare.com/website-terms/) and the included third-party notices.

## Play on one home network

Connect the PC and headsets to the same trusted network. The PC can use Ethernet. If Windows prompts for access, choose your trusted private network.

Use the in-game LAN finder or enter the **LAN address** on the dashboard, such as `192.168.1.20:27841`. Choose **Next IP** to see other network adapters. **Copy LAN address** copies the selected address. The default port is **27841**. TCP carries gameplay. UDP handles discovery.

**Room settings** lets you choose the port and an optional 4–8 digit LAN code. Enter that code separately or append it to the address with a number sign. Changing settings restarts the room, including any Internet session. When the last player disconnects, the mission resets.

## Troubleshooting

- **Internet play cannot start**. Extract all five files together and check that the bundled cloudflared.exe is present and unchanged. The server verifies it before launching. Some networks block outbound tunnels.
- **Room unavailable**. Check that the PC still shows **ONLINE**. Wait a few seconds for a new address to propagate. Check spelling, hyphens and the eight digits. A previous invite expires when the PC stops sharing.
- **Code rejected**. Use the code from the same invite. Repeated failures pause new attempts for 30 seconds.
- **No PC found**. Try the LAN address manually. Guest Wi-Fi, different subnets or device isolation can block discovery.
- **Host offline**. Another program may be using the port. Choose another port in **Room settings**.
- **Room full**. Four headsets are already connected. A disconnected or sleeping player may take about 15 seconds to release the slot.
- **Session interrupted**. Rejoin the active room to receive the latest player and mission state.

The server stores join and leave notices, room events and errors at `%LOCALAPPDATA%\Hollow Acre\Server\server.log`. It keeps game snapshots in memory and omits codes and tunnel addresses from the log.

## Advanced hosting

Direct connections accept a hostname or IPv4 address with an optional port. A hostname with several hyphens can be made explicit by including the port. The default room accepts loopback and private, link-local or carrier-grade IPv4 ranges. **Allow routed TCP connections (advanced)** enables routed direct addresses using a 6–8 digit code. Direct TCP is unencrypted. Keep it on trusted private networks. For friends on the Internet, use the encrypted playtest option above.

The executable supports `--headless`, `--port 27841`, `--code 123456`, `--loopback`, `--remote` and `--log "C:\path\server.log"`. Local users may be able to see command-line arguments. Use the dashboard for private codes. A headless server exits when its process is stopped.

If you operate your own HTTPS reverse proxy, use `--headless --loopback --port 27841 --bridge-port 27842 --code 12345678` with your own eight-digit code. Forward only WebSocket upgrades for `/hollow-acre/v1` to `127.0.0.1:27842` on that PC. Keep the plain TCP port private. Players can enter `wss://your-host.example` and the matching code. A valid public TLS certificate is required. This manual mode leaves Cloudflare off.

## Rebuild from source

Run `.\Build.ps1` in the server source directory with Windows PowerShell or PowerShell 7. The script uses the Windows .NET Framework compiler and writes the five files under `build`. Shared Wire.cs and WsChannel.cs come from the neighboring Unity project or the local server source copies. See `vendor/README.md` for the pinned helper if using a source-only download.
