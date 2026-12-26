$ErrorActionPreference='Stop'
$r=$PSScriptRoot
$framework=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc=Join-Path $framework 'csc.exe'
if(!(Test-Path -LiteralPath $csc)){throw '64-bit .NET Framework compiler not found.'}
$bin=Join-Path $r 'bin'
[void](New-Item -ItemType Directory -Path $bin -Force)
$exe=Join-Path $bin 'AirPods_Wake_v0.5.3.exe'
$ico=Join-Path $bin 'AirPodsWake.ico'
$common=@('/nologo','/target:winexe','/main:TrayProgram','/platform:x64','/optimize+','/codepage:65001','/reference:System.Windows.Forms.dll','/reference:System.Drawing.dll',("/out:"+$exe),(Join-Path $r 'src\AudioCore.cs'),(Join-Path $r 'src\TraySwitch.cs'),(Join-Path $r 'src\Localization.cs'),(Join-Path $r 'src\AssemblyInfo.cs'),(Join-Path $r 'src\StartupLink.cs'))
& $csc @common
if($LASTEXITCODE -ne 0){throw 'Initial build failed'}
$p=Start-Process -FilePath $exe -ArgumentList @('--icon',('"'+$ico+'"')) -WindowStyle Hidden -Wait -PassThru
if($p.ExitCode -ne 0 -or !(Test-Path -LiteralPath $ico)){throw 'Icon generation failed'}
& $csc @common ("/win32icon:"+$ico)
if($LASTEXITCODE -ne 0){throw 'Icon build failed'}
$probe=Join-Path $bin 'probe.txt'
$p=Start-Process -FilePath $exe -ArgumentList @('--probe',('"'+$probe+'"')) -WindowStyle Hidden -Wait -PassThru
Get-Content -LiteralPath $probe
if($p.ExitCode -ne 0){throw 'Read-only probe failed'}
Get-Item -LiteralPath $exe | Select-Object Name,Length
Get-FileHash -LiteralPath $exe -Algorithm SHA256

$sp=Join-Path $bin 'startup-probe.txt'
$p=Start-Process -FilePath $exe -ArgumentList @('--startup-probe',('"'+$sp+'"')) -WindowStyle Hidden -Wait -PassThru
Get-Content -LiteralPath $sp
if($p.ExitCode -ne 0){throw 'Startup shortcut probe failed'}