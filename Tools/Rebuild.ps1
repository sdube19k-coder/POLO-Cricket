param(
    [string]$Blender = 'C:\Program Files\Blender Foundation\Blender 5.2\blender.exe',
    [switch]$CheckOnly
)
$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    function Invoke-BlenderStep([string]$Script) {
        & $Blender --background --factory-startup --python-exit-code 1 --python $Script
        if ($LASTEXITCODE -ne 0) { throw "Blender failed on $Script" }
    }
    Invoke-BlenderStep 'Art/check.py'
    if (!$CheckOnly) {
        Invoke-BlenderStep 'Art/build.py'
        Invoke-BlenderStep 'Art/variants.py'
        Invoke-BlenderStep 'Art/delivery.py'
        python Tools/preview.py
        if ($LASTEXITCODE -ne 0) { throw 'Preview encoding failed. Check Pillow.' }
    }
    Invoke-BlenderStep 'Art/roundtrip.py'
}
finally {
    Pop-Location
}
