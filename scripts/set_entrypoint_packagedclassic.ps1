$path = 'WinUIMvvmApp1\Package.appxmanifest'
if (-not (Test-Path $path)) { Write-Error "manifest not found"; exit 1 }
$text = Get-Content $path -Raw
$text = $text -replace 'EntryPoint="\$targetentrypoint\$"\s+uap18:RuntimeBehavior="windowsApp"','EntryPoint="Windows.FullTrustApplication" uap18:RuntimeBehavior="packagedClassicApp"'
Set-Content -Path $path -Value $text -Encoding UTF8
Write-Host 'Updated manifest entrypoint to Windows.FullTrustApplication and runtime to packagedClassicApp'