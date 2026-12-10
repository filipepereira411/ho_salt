# Compila o APK do "Ho salt no telefone" sem Gradle.
# Usa apenas o Android SDK (aapt2, d8, zipalign, apksigner) e o JDK.
#   powershell -ExecutionPolicy Bypass -File .\build.ps1

$ErrorActionPreference = "Stop"

$raiz = Split-Path -Parent $MyInvocation.MyCommand.Path
$sdk = if ($env:ANDROID_HOME) { $env:ANDROID_HOME } else { "$env:LOCALAPPDATA\Android\Sdk" }
$bt = "$sdk\build-tools\36.0.0"
$jar = "$sdk\platforms\android-36\android.jar"
$saida = Join-Path (Split-Path -Parent $raiz) "hosaltpersonagens_telefone.apk"
$tmp = Join-Path $env:TEMP "hosalt-apk"

if (-not (Test-Path $bt)) { throw "build-tools nao encontrado em $bt" }
if (-not (Test-Path $jar)) { throw "android.jar nao encontrado em $jar" }

if (Test-Path $tmp) { Remove-Item $tmp -Recurse -Force }
New-Item -ItemType Directory -Force "$tmp\gen", "$tmp\classes", "$tmp\dex" | Out-Null

Write-Host "1/6 aapt2 compile"
& "$bt\aapt2.exe" compile --dir "$raiz\res" -o "$tmp\res.zip"
if ($LASTEXITCODE -ne 0) { throw "aapt2 compile falhou" }

Write-Host "2/6 aapt2 link"
& "$bt\aapt2.exe" link -o "$tmp\base.apk" -I $jar `
    --manifest "$raiz\AndroidManifest.xml" `
    -R "$tmp\res.zip" `
    --java "$tmp\gen" `
    --min-sdk-version 21 --target-sdk-version 34 `
    --auto-add-overlay
if ($LASTEXITCODE -ne 0) { throw "aapt2 link falhou" }

Write-Host "3/6 javac"
$fontes = @(Get-ChildItem "$raiz\src" -Recurse -Filter *.java | ForEach-Object { $_.FullName })
$fontes += (Get-ChildItem "$tmp\gen" -Recurse -Filter *.java | ForEach-Object { $_.FullName })
& javac -source 8 -target 8 -nowarn -bootclasspath $jar -classpath $jar -d "$tmp\classes" $fontes
if ($LASTEXITCODE -ne 0) { throw "javac falhou" }

Write-Host "4/6 d8"
$classes = @(Get-ChildItem "$tmp\classes" -Recurse -Filter *.class | ForEach-Object { $_.FullName })
& "$bt\d8.bat" --release --min-api 21 --lib $jar --output "$tmp\dex" $classes
if ($LASTEXITCODE -ne 0) { throw "d8 falhou" }

Write-Host "5/6 empacotar e alinhar"
Push-Location "$tmp\dex"
& "$bt\aapt.exe" add "$tmp\base.apk" "classes.dex" | Out-Null
Pop-Location
if ($LASTEXITCODE -ne 0) { throw "aapt add falhou" }

& "$bt\zipalign.exe" -f -p 4 "$tmp\base.apk" "$tmp\alinhado.apk"
if ($LASTEXITCODE -ne 0) { throw "zipalign falhou" }

Write-Host "6/6 assinar"
$chave = Join-Path $raiz "hosalt.keystore"
if (-not (Test-Path $chave)) {
    & keytool -genkeypair -v -keystore $chave -alias hosalt `
        -keyalg RSA -keysize 2048 -validity 10000 `
        -storepass hosalt123 -keypass hosalt123 `
        -dname "CN=Ho salt, OU=Fas, O=Ho salt, L=Braga, C=PT" | Out-Null
}

& "$bt\apksigner.bat" sign --ks $chave --ks-key-alias hosalt `
    --ks-pass pass:hosalt123 --key-pass pass:hosalt123 `
    --min-sdk-version 21 --v4-signing-enabled false --out $saida "$tmp\alinhado.apk"
if ($LASTEXITCODE -ne 0) { throw "apksigner falhou" }

& "$bt\apksigner.bat" verify --min-sdk-version 21 $saida
if ($LASTEXITCODE -ne 0) { throw "assinatura invalida" }

Write-Host ""
Write-Host ("APK: {0} ({1:N0} KB)" -f $saida, ((Get-Item $saida).Length / 1KB))
