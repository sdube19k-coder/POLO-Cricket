$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot/..").Path
$build = Join-Path $root 'Unity/Builds/Windows'
$output = Join-Path $root 'Unity/Builds/PoloCricket-Windows.zip'
$files = @('PoloCricket.exe','PoloCricket_Data','UnityPlayer.dll','UnityCrashHandler64.exe',
    'MonoBleedingEdge','D3D12') | ForEach-Object { (Resolve-Path (Join-Path $build $_)).Path }
Compress-Archive -LiteralPath $files -DestinationPath $output -CompressionLevel Fastest -Force
$zip = [IO.Compression.ZipFile]::OpenRead($output)
try {
    foreach ($entry in 'PoloCricket.exe','UnityPlayer.dll','PoloCricket_Data/level0',
        'PoloCricket_Data/Managed/Assembly-CSharp.dll') {
        if (!$zip.GetEntry($entry)) { throw "Missing $entry" }
    }
    Write-Output "Packaged $($zip.Entries.Count) entries in $output"
} finally { $zip.Dispose() }
