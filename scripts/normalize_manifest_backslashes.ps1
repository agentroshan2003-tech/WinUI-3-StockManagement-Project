$path = 'WinUIMvvmApp1\Package.appxmanifest'
if (-not (Test-Path $path)) { Write-Error "Manifest not found: $path"; exit 1 }
$text = Get-Content $path -Raw
# Replace double backslashes with single backslash
$text = $text -replace '\\\\','\\'
Set-Content -Path $path -Value $text -Encoding UTF8
Write-Host "Normalized manifest backslashes: $path"