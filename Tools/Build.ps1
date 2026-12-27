param(
    [ValidateSet('Web','Windows','Setup','Proof')] [string]$Target='Web',
    [string]$Unity=$env:UNITY_EDITOR,
    [string]$LogName='build'
)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
if(-not $Unity) {
    $version=((Get-Content (Join-Path $root 'ProjectSettings/ProjectVersion.txt') -TotalCount 1) -split ' ')[-1]
    $Unity=Join-Path "$env:ProgramFiles\Unity\Hub\Editor" "$version\Editor\Unity.exe"
}
if (-not (Test-Path -LiteralPath $Unity)) { throw 'Set UNITY_EDITOR to the path of Unity.exe or use -Unity.' }
$null=New-Item -Path (Join-Path $root 'Local\Logs') -ItemType Directory -Force
$logPath=Join-Path $root "Local\Logs\$LogName.log"
$platform=if ($Target -in 'Windows','Proof') {'Win64'} else {'WebGL'}
$argsUnity="-batchmode -nographics -quit -projectPath `"$root`" -buildTarget $platform -executeMethod PlayerBuilder.$Target -logFile `"$logPath`""
$process=Start-Process -FilePath $Unity -ArgumentList $argsUnity -WindowStyle Hidden -Wait -PassThru
if ($process.ExitCode -ne 0) {
    Get-Content -Path $logPath | Select-String 'error CS|Exception:|BuildFailed|Build failed|error:|failed with|Failed to' | Select-Object -Last 16
    throw "Unity exited with $($process.ExitCode). See $logPath"
}
Select-String -LiteralPath $logPath -Pattern 'SAMEWAY BUILD OK|Exiting batchmode successfully'
if ($Target -eq 'Web' -and (Get-Command node.exe -ErrorAction SilentlyContinue)) {
    node (Join-Path $PSScriptRoot 'Offline.cjs')
    if ($LASTEXITCODE -ne 0) {throw 'Offline packaging failed.'}
}
