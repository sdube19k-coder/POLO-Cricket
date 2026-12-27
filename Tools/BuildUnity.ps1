param(
    [string]$Editor = 'E:\POLO\Editor\6000.3.31f1\Editor\Unity.exe',
    [switch]$Android
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot/..").Path
$project = Join-Path $root 'Unity'
$log = Join-Path $root 'unity-build.log'
$method = if ($Android) { 'Android' } else { 'Verify' }
$arguments = @('-batchmode','-nographics','-quit','-projectPath',('"' + $project + '"'),
    '-logFile',('"' + $log + '"'),'-executeMethod',"Polo.Cricket.Editor.MatchBuild.$method")
if ($Android) { $arguments += @('-buildTarget','Android') }
$previous = $env:UPM_CACHE_ROOT
try {
    if (!$previous) { $env:UPM_CACHE_ROOT = Join-Path (Split-Path $root) 'PackageCache' }
    $process = Start-Process -FilePath $Editor -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
    if ($process.ExitCode -ne 0) {
        if (Select-String -Path $log -Quiet -SimpleMatch 'No valid Unity Editor license') {
            throw 'Activate an eligible editor license in Unity Hub, then run this script again.'
        }
        throw "Unity returned $($process.ExitCode). See $log"
    }
    if (!(Select-String -Path $log -Quiet -SimpleMatch 'POLO match scene, rig bindings')) {
        throw "Unity did not report scene validation. See $log"
    }
    Write-Output 'Scene validation passed.'
    if ($Android) { Get-Item "$project/Builds/PoloCricket-dev.apk" }
} finally {
    $env:UPM_CACHE_ROOT = $previous
}
