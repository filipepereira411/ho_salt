# Compila o hosaltpersonagens_rato.exe com o compilador do .NET Framework 4.
# Uso: powershell -ExecutionPolicy Bypass -File build.ps1

$ErrorActionPreference = "Stop"
$aqui = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc  = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { $csc = "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe" }
if (-not (Test-Path $csc)) { throw "csc.exe do .NET Framework nao encontrado." }

$exe = Join-Path $aqui "hosaltpersonagens_rato.exe"

& $csc /nologo /target:winexe /platform:anycpu /optimize+ `
    /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
    /out:$exe (Join-Path $aqui "Programa.cs")

if ($LASTEXITCODE -ne 0) { throw "Falha na compilacao (codigo $LASTEXITCODE)." }
Write-Host "OK -> $exe" -ForegroundColor Green
