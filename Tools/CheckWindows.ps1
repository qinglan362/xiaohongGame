param([string]$LogName='proof-player',[int]$Timeout=180)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$exe=Join-Path $root 'Builds/Proof/SameWayProof.exe'
$log=Join-Path $root "Local/Logs/$LogName.log"
if(!(Test-Path -LiteralPath $exe)){throw 'Build the Proof target first.'}
$arguments="-batchmode -force-d3d11 -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -logFile `"$log`""
$player=Start-Process -FilePath $exe -WindowStyle Hidden -WorkingDirectory (Split-Path $exe) -ArgumentList $arguments -RedirectStandardOutput "$log.out" -RedirectStandardError "$log.err" -PassThru
Write-Output "Checking Windows player $($player.Id)"
if(!$player.WaitForExit($Timeout*1000)){
    Stop-Process -Id $player.Id
    throw "Player check timed out. See $log"
}
Get-Content -LiteralPath $log -Encoding utf8 | Select-String 'PROOF |Exception|Failed|Warning|error|Renderer:|unavailable|Unreachable|Stand too far'
if($player.ExitCode -ne 0 -or !(Select-String -Quiet -LiteralPath $log -Pattern 'PROOF OK')){throw "Player check failed. See $log"}
$images=Get-ChildItem -LiteralPath (Join-Path $root 'Local/QA/WinProof') -Filter 'world-*.png'
if($images.Count -ne 14 -or ($images | Where-Object Length -lt 17000)){throw 'Missing location render.'}
