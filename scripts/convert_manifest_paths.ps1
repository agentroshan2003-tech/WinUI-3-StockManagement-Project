$path = 'WinUIMvvmApp1\Package.appxmanifest'
if (-not (Test-Path $path)) { Write-Error "Manifest not found: $path"; exit 1 }
$text = Get-Content $path -Raw
# Replace backslashes with forward slashes in asset paths
$text = $text -replace '\\\\','/'
Set-Content -Path $path -Value $text -Encoding UTF8
Write-Host "Converted manifest paths to forward slashes: $path"