$path = 'WinUIMvvmApp1\Package.appxmanifest'
if (-not (Test-Path $path)) { Write-Error "Manifest not found: $path"; exit 1 }
$text = Get-Content $path -Raw
$text = $text -replace 'Square150x150Logo="Assets\\Square150x150Logo.png"','Square150x150Logo="Assets\\Square150x150Logo.scale-200.png"'
$text = $text -replace 'Square44x44Logo="Assets\\Square44x44Logo.png"','Square44x44Logo="Assets\\Square44x44Logo.scale-200.png"'
$text = $text -replace 'Wide310x150Logo="Assets\\Wide310x150Logo.png"','Wide310x150Logo="Assets\\Wide310x150Logo.scale-200.png"'
$text = $text -replace 'Image="Assets\\SplashScreen.png"','Image="Assets\\SplashScreen.scale-200.png"'
Set-Content -Path $path -Value $text -Encoding UTF8
Write-Host "Updated manifest: $path"