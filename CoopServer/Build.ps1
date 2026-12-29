param([string]$Destination=(Join-Path $PSScriptRoot 'build'))
$ErrorActionPreference='Stop'
$compiler=Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) {
    $compiler=Join-Path $env:SystemRoot 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (!(Test-Path -LiteralPath $compiler)) { throw 'Enable the Windows .NET Framework 4.x feature to build.' }
$protocol=Join-Path $PSScriptRoot '..\HollowAcre\Assets\HollowAcre\Scripts\Net\Wire.cs'
if (!(Test-Path -LiteralPath $protocol)) { $protocol=Join-Path $PSScriptRoot 'Wire.cs' }
if (!(Test-Path -LiteralPath $protocol)) { throw 'Shared Wire.cs source was not found.' }
$temp=Join-Path $PSScriptRoot 'obj'
New-Item -ItemType Directory -Force -Path $Destination,$temp | Out-Null
$sources=@($protocol,"$(Split-Path -Parent $protocol)\WsChannel.cs","$PSScriptRoot\InternetBridge.cs","$PSScriptRoot\QuickTunnel.cs","$PSScriptRoot\Relay.cs","$PSScriptRoot\Dashboard.cs","$PSScriptRoot\ConfigureRoom.cs")
$common=@('/nologo','/langversion:5','/platform:anycpu','/warnaserror+','/optimize+','/reference:System.Windows.Forms.dll','/reference:System.Drawing.dll')
& $compiler @common /target:exe "/out:$temp\IconBuilder.exe" @sources "$PSScriptRoot\IconBuilder.cs"
if ($LASTEXITCODE -ne 0) { throw 'Icon helper build failed.' }
& "$temp\IconBuilder.exe" "$temp\HollowAcre.ico"
if ($LASTEXITCODE -ne 0) { throw 'Icon drawing failed.' }
& $compiler @common /target:winexe "/win32icon:$temp\HollowAcre.ico" "/out:$Destination\HollowAcre-Server.exe" @sources "$PSScriptRoot\Program.cs"
if ($LASTEXITCODE -ne 0) { throw 'Server build failed.' }
$helper=Join-Path $PSScriptRoot 'vendor\cloudflared.exe'
if (!(Test-Path -LiteralPath $helper)) { throw 'See vendor\README.md for the pinned cloudflared dependency.' }
if ((Get-FileHash -LiteralPath $helper -Algorithm SHA256).Hash -ne '6957105acaf646bd45a85f651057bde93738a7124dc41d6324f8abfe530a7264') {
    throw 'Cloudflare helper hash differs from the pinned release.'
}
Copy-Item -LiteralPath $helper,"$PSScriptRoot\vendor\LICENSE-cloudflared.txt","$PSScriptRoot\THIRD-PARTY-NOTICES.txt","$PSScriptRoot\README.md" -Destination $Destination -Force
Get-Item -LiteralPath "$Destination\HollowAcre-Server.exe" | Select-Object FullName,Length
