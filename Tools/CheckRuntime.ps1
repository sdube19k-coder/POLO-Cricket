param([string]$Editor = 'E:\POLO\Editor\6000.3.31f1\Editor')
$ErrorActionPreference = 'Stop'
$compiler = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe'
$refs = Get-ChildItem "$Editor/Data/Managed/UnityEngine/UnityEngine*.dll",
    "$Editor/Data/NetStandard/ref/2.1.0/netstandard.dll" | ForEach-Object { '/reference:' + $_.FullName }
$files = Get-ChildItem "$PSScriptRoot/../Unity/Assets/*.cs"
$out = Join-Path $env:TEMP ("PoloRuntime-" + [guid]::NewGuid() + '.dll')
& $compiler /noconfig /nologo /warnaserror /nostdlib /target:library "/out:$out" $refs $files.FullName
if ($LASTEXITCODE -or !(Test-Path $out)) { throw 'Unity runtime compilation failed' }
Write-Output "Compiled $($files.Count) runtime scripts using $($refs.Count) Unity and .NET references."
Remove-Item -LiteralPath $out

# Check editor APIs separately. The URP partial requires Unity package import.
$editorRefs = Get-ChildItem "$Editor/Data/Managed/UnityEngine/UnityEditor*.dll" |
    ForEach-Object { '/reference:' + $_.FullName }
$tools = Get-ChildItem "$PSScriptRoot/../Unity/Assets/Editor/*.cs" -Exclude MobileRendering.cs
& $compiler /noconfig /nologo /nostdlib /target:library "/out:$out" $refs $editorRefs $files.FullName $tools.FullName
if ($LASTEXITCODE -or !(Test-Path $out)) { throw 'Editor API compilation failed' }
Write-Output 'Scene and build APIs compiled. URP setup still requires package import.'
Remove-Item -LiteralPath $out
