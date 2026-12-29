# Optional Internet helper

The server package includes an unchanged copy of [cloudflared 2026.12.2 for Windows x64](https://github.com/cloudflare/cloudflared/releases/download/2026.12.2/cloudflared-windows-amd64.exe) and its [Apache 2.0 license](https://github.com/cloudflare/cloudflared/blob/2026.12.2/LICENSE). The dashboard checks the [official release](https://github.com/cloudflare/cloudflared/releases/tag/2026.12.2) SHA-256 checksum before each use.

If you have the source-only bundle, download the **cloudflared-windows-amd64.exe** asset from that release. Put it in this directory as **cloudflared.exe**. In PowerShell, verify the file and signature before running the build.

~~~powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\vendor\cloudflared.exe
Get-AuthenticodeSignature -LiteralPath .\vendor\cloudflared.exe
~~~

The expected digest is **6957105acaf646bd45a85f651057bde93738a7124dc41d6324f8abfe530a7264**. The Windows signature should be valid for Cloudflare, Inc. The shared app does not install, update or register this helper as a service.
