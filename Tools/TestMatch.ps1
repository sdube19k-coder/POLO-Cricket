$ErrorActionPreference = 'Stop'
$compiler = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe'
$test = Join-Path $env:TEMP 'PoloQuickOverTests.exe'
& $compiler /nologo "/out:$test" "$PSScriptRoot/../Unity/Assets/Scorebook.cs" "$PSScriptRoot/../Unity/Assets/FieldSetting.cs" "$PSScriptRoot/../Unity/Assets/FieldPlay.cs" "$PSScriptRoot/../Unity/Assets/Delivery.cs" "$PSScriptRoot/../Unity/Assets/QuickOver.cs" "$PSScriptRoot/../Unity/Assets/MatchSession.cs" "$PSScriptRoot/../Unity/Assets/DriveFlight.cs" "$PSScriptRoot/QuickOverTests.cs"
if ($LASTEXITCODE) { throw 'Compilation failed' }
& $test
if ($LASTEXITCODE) { throw 'Tests failed' }
