param([int]$Width=960, [int]$Height=540, [switch]$Visible)
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/..").Path
$exe=Join-Path $root 'Unity/Builds/Windows/PoloCricket.exe'
$log=Join-Path $root 'player-check.log'
$argsList=@('--polo-check','-force-d3d11','-screen-fullscreen','0','-screen-width',$Width,
    '-screen-height',$Height,'-logFile',('"' + $log + '"'))
$started=Get-Date
$style=if ($Visible) { "Normal" } else { "Hidden" }
$player=Start-Process -FilePath $exe -ArgumentList $argsList -WindowStyle $style -PassThru
if (!$player.WaitForExit(240000)) {
    $player.Kill()
    throw "Test player timed out. Check $log"
}
if ($player.ExitCode -ne 0 -or !(Select-String -Path $log -SimpleMatch 'POLO player check passed' -Quiet) -or
    (Select-String -Path $log -Pattern 'Exception:|Shader error|is not supported on this GPU' -Quiet)) {
    throw "Player verification failed. Check $log"
}
Add-Type -AssemblyName System.Drawing
foreach ($name in 'Home','Selection','Bowler','Celebration','Batting','Return','Scorecard','DeepField','Chase','Impact','Cover','Drive','Pull','Six','Running','Dive','Drop','Recovery','Takeoff','Landing','Keeper','RunOut','FieldResult','Stands','Result') {
    $path=Get-Item "$root/Review/Player/$name.png"
    if ($path.LastWriteTime -lt $started) { throw "Missing new capture for $name" }
    $bitmap=[Drawing.Bitmap]::new($path.FullName)
    try {
        $colors=[Collections.Generic.HashSet[int]]::new()
        for ($x=0; $x -lt $bitmap.Width; $x+=23) {
            for ($y=0; $y -lt $bitmap.Height; $y+=23) {
                [void]$colors.Add($bitmap.GetPixel($x,$y).ToArgb())
            }
        }
        if ($colors.Count -lt 8) { throw "Blank frame for $name" }
    } finally { $bitmap.Dispose() }
}
Write-Output 'Windows game and rendered frames passed. See Review/Player.'
