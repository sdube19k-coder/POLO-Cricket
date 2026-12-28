param([string]$Editor = 'E:\POLO\Editor\6000.3.31f1\Editor')
$ErrorActionPreference = 'Stop'
$root = Join-Path $Editor 'Data/PlaybackEngines/AndroidPlayer'
$bin = Join-Path $root 'SDK/build-tools/36.0.0'
$apk = (Resolve-Path "$PSScriptRoot/../Unity/Builds/PoloCricket-dev.apk").Path
$previous = $env:JAVA_HOME
try {
    $env:JAVA_HOME = Join-Path $root 'OpenJDK'
    & "$bin/apksigner.bat" verify --verbose $apk
    if ($LASTEXITCODE) { throw 'APK signature verification failed' }
    $manifest = & "$bin/aapt.exe" dump badging $apk
    if ($LASTEXITCODE -or !($manifest -match "^package: name='com.pologames.polocricket.dev'") -or
        !($manifest -match "^launchable-activity:") -or !($manifest -match "native-code:.*arm64-v8a")) {
        throw 'Missing package, launcher or ARM64 native libraries.'
    }
    $manifest | Select-String '^(package:|sdkVersion:|targetSdkVersion:|launchable-activity:|native-code:)'
} finally {
    $env:JAVA_HOME = $previous
}
