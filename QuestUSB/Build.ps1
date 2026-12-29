param(
 [string]$Apk=(Join-Path $PSScriptRoot '..\apk\HollowAcre.apk'),
 [string]$Version='1.2.0',
 [switch]$Verify
)
$ErrorActionPreference='Stop'
if ($Version -notmatch '^[0-9]+\.[0-9]+\.[0-9]+$'){ throw 'Use a numeric release version.' }
$csc=Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$output=(New-Item -Path (Join-Path $PSScriptRoot build) -ItemType Directory -Force).FullName
$test=(New-Item -Path (Join-Path $PSScriptRoot obj) -ItemType Directory -Force).FullName
$hash=(Get-FileHash -LiteralPath $Apk -Algorithm SHA256).Hash
$generated='namespace HollowAcre.Usb { internal static class Release { public const string Digest="'+$hash+'"; public const string Version="'+$Version+'"; } }'
Set-Content -LiteralPath "$test\Release.cs" -Value $generated -Encoding UTF8
$flags=@('/nologo','/langversion:5','/platform:anycpu','/warnaserror+','/optimize+','/reference:System.Windows.Forms.dll','/reference:System.Drawing.dll')
$icons=Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot '..\CoopServer') -Filter '*.cs' -File | Where-Object {$_.Name -ne 'Program.cs'} | ForEach-Object {$_.FullName}
& $csc @flags /target:exe "/out:$test\IconBuilder.exe" @icons
if ($LASTEXITCODE) {throw 'Icon builder failed.'}
& "$test\IconBuilder.exe" "$test\HollowAcre.ico"
if ($LASTEXITCODE) {throw 'Icon generation failed.'}
$src=@("/win32icon:$test\HollowAcre.ico","$test\Release.cs","$PSScriptRoot\Quest.cs","$PSScriptRoot\Main.cs")
& $csc @flags /target:winexe "/out:$output\HollowAcre-USB.exe" @src
if ($LASTEXITCODE) {throw 'USB installer compilation failed.'}
if($Verify){
 & $csc @flags /target:exe /define:VERIFY "/out:$test\Check.exe" @src "$PSScriptRoot\Check.cs"
 if ($LASTEXITCODE) {throw 'USB checks could not be compiled.'}
 & "$test\Check.exe" (Resolve-Path -LiteralPath $Apk)
 if ($LASTEXITCODE) {throw 'USB checks failed.'}
}
Get-Item -LiteralPath "$output\HollowAcre-USB.exe" | Select-Object Name,Length
