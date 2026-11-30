$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$sdk = 'C:\Program Files (x86)\Android\android-sdk'
$env:ANDROID_HOME = $sdk
$env:ANDROID_SDK_ROOT = $sdk
$project = Join-Path $root 'src\ConfTech.Mobile.Android\ConfTech.Mobile.Android.csproj'
$adb = Join-Path $sdk 'platform-tools\adb.exe'
$apk = Join-Path $root 'src\ConfTech.Mobile.Android\bin\Release\net10.0-android\com.conftech.pedidos-Signed.apk'
dotnet publish $project -c Release -f net10.0-android -p:AndroidSdkDirectory=$sdk --verbosity minimal
if ($LASTEXITCODE -ne 0) { throw 'A publicação Android falhou.' }
if (-not (Test-Path -LiteralPath $apk)) { throw "APK não encontrado: $apk" }
$device = & $adb devices
if (-not ($device | Select-String 'emulator-\d+\s+device')) { throw 'Inicie a tarefa ConfTech: Abrir emulador Pixel 9 antes de instalar.' }
& $adb install --no-incremental -r $apk
if ($LASTEXITCODE -ne 0) { throw 'A instalação do APK no emulador falhou.' }
& $adb shell input keyevent 224
& $adb shell wm dismiss-keyguard
& $adb shell am force-stop com.conftech.pedidos
& $adb shell am start -W -n com.conftech.pedidos/crc6448bc1180963f0de4.MainActivity
if ($LASTEXITCODE -ne 0) { throw 'Não foi possível abrir ConfTech Pedidos.' }
