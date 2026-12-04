<#
  Boleta Nova – arma la carpeta de entrega "Boleta Nova" (US19 y US20).

  Uso (PowerShell, desde la carpeta del repositorio):
      powershell -ExecutionPolicy Bypass -File .\scripts\Organizar-Entrega.ps1
      powershell -ExecutionPolicy Bypass -File .\scripts\Organizar-Entrega.ps1 -Usb E:

  Antes de ejecutarlo:
    1. Compila en Release (BoletaNova\bin\Release\BoletaNova.exe).
    2. Publica con ClickOnce en BoletaNova\bin\Release\app.publish\ (o en BoletaNova\publish\).
#>
param(
    [string]$Usb = ""
)

$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
$escritorio = [Environment]::GetFolderPath("Desktop")
$destino = Join-Path $escritorio "Boleta Nova"

Write-Host "Armando la carpeta de entrega en $destino" -ForegroundColor Cyan
if (Test-Path $destino) { Remove-Item $destino -Recurse -Force }
$carpetas = "Documentacion", "Instalador", "Codigo fuente", "Capturas", "Logos"
foreach ($c in $carpetas) { New-Item -ItemType Directory -Path (Join-Path $destino $c) | Out-Null }

# Documentación, capturas y logos
Copy-Item (Join-Path $repo "Documentacion\*.pdf") (Join-Path $destino "Documentacion")
Copy-Item (Join-Path $repo "Capturas\*") (Join-Path $destino "Capturas") -Recurse
Copy-Item (Join-Path $repo "Logos\*") (Join-Path $destino "Logos") -Recurse

# Código fuente (sin bin, obj ni .vs)
$codigo = Join-Path $destino "Codigo fuente"
robocopy $repo $codigo /E /XD bin obj .vs .git publish /XF *.user *.suo | Out-Null
Remove-Item (Join-Path $codigo "Capturas"), (Join-Path $codigo "Documentacion") -Recurse -Force -ErrorAction SilentlyContinue

# Instalador ClickOnce
$publicaciones = @(
    (Join-Path $repo "BoletaNova\bin\Release\app.publish"),
    (Join-Path $repo "BoletaNova\publish")
)
$publish = $publicaciones | Where-Object { Test-Path (Join-Path $_ "setup.exe") } | Select-Object -First 1
if ($publish) {
    Copy-Item (Join-Path $publish "*") (Join-Path $destino "Instalador") -Recurse
    Write-Host "Instalador copiado desde $publish" -ForegroundColor Green
} else {
    Write-Warning "No se encontró setup.exe. Publica con ClickOnce y vuelve a ejecutar el script."
}

# ZIP del instalador y del código
Compress-Archive -Path (Join-Path $destino "Instalador\*") -DestinationPath (Join-Path $destino "BoletaNova_Instalador.zip") -Force -ErrorAction SilentlyContinue
Compress-Archive -Path (Join-Path $destino "Codigo fuente\*") -DestinationPath (Join-Path $destino "BoletaNova_CodigoFuente.zip") -Force

# Copia a la memoria USB
if ($Usb -ne "") {
    $usbDestino = Join-Path ($Usb.TrimEnd('\') + "\") "Boleta Nova"
    if (Test-Path $usbDestino) { Remove-Item $usbDestino -Recurse -Force }
    Copy-Item $destino $usbDestino -Recurse
    Write-Host "Copiado a la USB: $usbDestino" -ForegroundColor Green
}

Write-Host "Listo. Carpeta de entrega: $destino" -ForegroundColor Green
