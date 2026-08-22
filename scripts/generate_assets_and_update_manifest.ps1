<#
Generate scaled assets from negative_helmet source files and update Package.appxmanifest VisualElements.
Run this from any location; the script uses its own directory to locate the WinUIMvvmApp1 project.

What it does (steps 1-3):
 - Back up selected existing Assets into Assets\backup-timestamp
 - Generate scaled PNG variants from negative_helmet (prefer SVG if available, else PNG)
 - Create AppIcon.ico (copy provided icon if present or generate from PNG)
 - Update WinUIMvvmApp1\Package.appxmanifest VisualElements block and top-level Logo element

Prerequisites: ImageMagick 'magick' on PATH (or 'convert' on older installs), PowerShell 7+ recommended.
#>

set-StrictMode -Version Latest

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition
# script is in scripts\; repo root is parent of script dir
$repoRoot = Split-Path -Parent $scriptDir
$projectDir = Join-Path $repoRoot 'WinUIMvvmApp1'
$assetsDir = Join-Path $projectDir 'Assets'
$manifestPath = Join-Path $projectDir 'Package.appxmanifest'

if (-not (Test-Path $projectDir)) {
	Write-Error "Project folder not found: $projectDir"
	exit 2
}

if (-not (Test-Path $assetsDir)) {
	Write-Error "Assets folder not found: $assetsDir"
	exit 2
}

# Find ImageMagick: prefer magick on PATH, else try common install path
$magickCmd = Get-Command magick -ErrorAction SilentlyContinue
$magickExe = $null
if ($magickCmd) {
	$magickExe = $magickCmd.Path
}
else {
	$candidate = 'C:\Program Files\ImageMagick-7.1.2-Q16\magick.exe'
	if (Test-Path $candidate) { $magickExe = $candidate }
}

if (-not $magickExe) {
	Write-Error "ImageMagick 'magick' not found on PATH and default install path not found. Install ImageMagick or update the script to point to magick.exe." 
	exit 2
}

Write-Host "Using project: $projectDir" -ForegroundColor Cyan
Write-Host "Assets dir: $assetsDir" -ForegroundColor Cyan

# Source files (support names with spaces)
$srcSvg = Join-Path $assetsDir 'negative_helmet.svg'
$srcPngA = Join-Path $assetsDir 'negative_helmet png.png'
$srcPngB = Join-Path $assetsDir 'negative_helmet.png'
$srcIco = Join-Path $assetsDir 'negative_helmet icon.ico'

$sourceImage = $null
if (Test-Path $srcSvg) { $sourceImage = $srcSvg }
elseif (Test-Path $srcPngA) { $sourceImage = $srcPngA }
elseif (Test-Path $srcPngB) { $sourceImage = $srcPngB }
else {
	Write-Error "No source image found. Expected one of: negative_helmet.svg, 'negative_helmet png.png', negative_helmet.png in $assetsDir"
	exit 3
}

Write-Host "Using source image: $sourceImage" -ForegroundColor Green

# Backup existing canonical assets
$timestamp = Get-Date -Format "yyyyMMdd-HHmmss"
$backupDir = Join-Path $assetsDir "backup-$timestamp"
New-Item -ItemType Directory -Path $backupDir -Force | Out-Null

$canonicalFiles = @('StoreLogo.png','AppIcon.ico','Square150x150Logo.scale-200.png','Square44x44Logo.scale-200.png','Wide310x150Logo.scale-200.png','SplashScreen.scale-200.png','LockScreenLogo.scale-200.png')
foreach ($f in $canonicalFiles) {
	$path = Join-Path $assetsDir $f
	if (Test-Path $path) { Copy-Item $path -Destination $backupDir -Force }
}

Write-Host "Backed up existing canonical assets to: $backupDir" -ForegroundColor Yellow

# Generate scaled assets
function Run-Magick([string[]]$args) {
	$cmd = @($magickExe) + $args
	Write-Host "Running: $($cmd -join ' ')" -ForegroundColor DarkCyan
	& $magickExe @args
	if ($LASTEXITCODE -ne 0) { throw "magick returned exit code $LASTEXITCODE" }
}

try {
	# sizes chosen for scale-200 (2x): 150*2=300, 44*2=88, 310*2=620, splash width ~1240x600
	$out150 = Join-Path $assetsDir 'Square150x150Logo.scale-200.png'
	$out44 = Join-Path $assetsDir 'Square44x44Logo.scale-200.png'
	$outWide = Join-Path $assetsDir 'Wide310x150Logo.scale-200.png'
	$outSplash = Join-Path $assetsDir 'SplashScreen.scale-200.png'
	$outStore = Join-Path $assetsDir 'StoreLogo.png'
	$outLock = Join-Path $assetsDir 'LockScreenLogo.scale-200.png'

	Run-Magick @($sourceImage, '-resize', '300x300', $out150)
	Run-Magick @($sourceImage, '-resize', '88x88', $out44)
	Run-Magick @($sourceImage, '-resize', '620x300', $outWide)
	Run-Magick @($sourceImage, '-resize', '1240x600', $outSplash)
	Run-Magick @($sourceImage, '-resize', '512x512', $outStore)
	Run-Magick @($sourceImage, '-resize', '200x200', $outLock)

	# Create targetsize small variants (optional but helpful)
	$out24 = Join-Path $assetsDir 'Square44x44Logo.targetsize-24_altform-unplated.png'
	$out48 = Join-Path $assetsDir 'Square44x44Logo.targetsize-48_altform-lightunplated.png'
	Run-Magick @($sourceImage, '-resize', '24x24', $out24)
	Run-Magick @($sourceImage, '-resize', '48x48', $out48)

	# AppIcon.ico: prefer provided .ico else generate from source image
	$outIco = Join-Path $assetsDir 'AppIcon.ico'
	if (Test-Path $srcIco) {
		Copy-Item $srcIco -Destination $outIco -Force
		Write-Host "Copied provided ICO to $outIco" -ForegroundColor Green
	}
	else {
		Run-Magick @($sourceImage, '-define', 'icon:auto-resize=256,128,96,64,48,32,16', $outIco)
	}

	Write-Host "Generated scaled assets in: $assetsDir" -ForegroundColor Green
}
catch {
	Write-Error "Failed to generate scaled assets: $_"
	exit 4
}

# Update manifest
if (-not (Test-Path $manifestPath)) {
	Write-Error "Manifest not found at: $manifestPath"
	exit 5
}

$manifestBak = "$manifestPath.bak-$timestamp"
Copy-Item $manifestPath $manifestBak -Force
Write-Host "Backed up manifest to: $manifestBak" -ForegroundColor Yellow

$manifestText = Get-Content $manifestPath -Raw -ErrorAction Stop

# New VisualElements block (uses the generated scaled files)
$newVisual = @"
	  <uap:VisualElements
		DisplayName="Construction Site Management"
		Description="Construction Stock Management"
		BackgroundColor="transparent"
		Square150x150Logo="Assets\Square150x150Logo.scale-200.png"
		Square44x44Logo="Assets\Square44x44Logo.scale-200.png">
		<uap:DefaultTile Wide310x150Logo="Assets\Wide310x150Logo.scale-200.png" />
		<uap:SplashScreen Image="Assets\SplashScreen.scale-200.png" />
	  </uap:VisualElements>
"@

# Replace existing <uap:VisualElements ...>...</uap:VisualElements>
$pattern = '(?s)<uap:VisualElements.*?</uap:VisualElements>'
if ($manifestText -match $pattern) {
	$newManifest = [regex]::Replace($manifestText, $pattern, [System.Text.RegularExpressions.Regex]::Escape($newVisual) -replace '\\n','`n')
	# The above escape approach is to preserve XML; easier to do a direct replace using -replace with inline (?s) regex
	$newManifest = [regex]::Replace($manifestText, $pattern, $newVisual, [System.Text.RegularExpressions.RegexOptions]::Singleline)
}
else {
	Write-Warning "VisualElements block not found in manifest; appending new VisualElements block into Applications/Application section."
	# Try to insert before </Application>
	$insertPoint = '</Application>'
	if ($manifestText -like "*`$insertPoint*") {
		$newManifest = $manifestText -replace [regex]::Escape($insertPoint), "$newVisual`n$insertPoint"
	}
	else {
		Write-Error "Could not find insertion point for VisualElements. Aborting manifest update."
		exit 6
	}
}

# Replace top-level Logo element
$newManifest = [regex]::Replace($newManifest, '(?s)<Logo>.*?</Logo>', '<Logo>Assets\StoreLogo.png</Logo>', [System.Text.RegularExpressions.RegexOptions]::Singleline)

# Save updated manifest
Set-Content -Path $manifestPath -Value $newManifest -Encoding UTF8
Write-Host "Updated manifest: $manifestPath" -ForegroundColor Green

Write-Host "Done. Please rebuild the project and test the app." -ForegroundColor Cyan
Write-Host "Recommended next steps: dotnet build, dotnet run, manual sign-up test, create package and run WACK." -ForegroundColor Cyan

exit 0
