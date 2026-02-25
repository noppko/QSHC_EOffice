# Download Kanit font files from Google Fonts
# Run this script from the QSHC_EOffice directory

$fontDir = "wwwroot\fonts\kanit"

# Create directory if not exists
if (!(Test-Path $fontDir)) {
    New-Item -ItemType Directory -Path $fontDir -Force
}

Write-Host "Downloading Kanit font files..." -ForegroundColor Cyan

# Font weights to download
$weights = @{
    "300" = "Light"
    "400" = "Regular"
    "500" = "Medium"
    "600" = "SemiBold"
    "700" = "Bold"
}

# Base URL for Google Fonts (using raw github from fontsource)
$baseUrl = "https://cdn.jsdelivr.net/fontsource/fonts/kanit@latest"

foreach ($weight in $weights.GetEnumerator()) {
    $weightNum = $weight.Key
    $weightName = $weight.Value
    
    # Download woff2
    $woff2Url = "$baseUrl/latin-$weightNum-normal.woff2"
    $woff2File = "$fontDir\Kanit-$weightName.woff2"
    
    try {
        Write-Host "Downloading Kanit-$weightName.woff2..." -ForegroundColor Yellow
        Invoke-WebRequest -Uri $woff2Url -OutFile $woff2File -ErrorAction Stop
        Write-Host "  Downloaded: $woff2File" -ForegroundColor Green
    }
    catch {
        Write-Host "  Failed to download $woff2Url" -ForegroundColor Red
    }
    
    # Download woff
    $woffUrl = "$baseUrl/latin-$weightNum-normal.woff"
    $woffFile = "$fontDir\Kanit-$weightName.woff"
    
    try {
        Write-Host "Downloading Kanit-$weightName.woff..." -ForegroundColor Yellow
        Invoke-WebRequest -Uri $woffUrl -OutFile $woffFile -ErrorAction Stop
        Write-Host "  Downloaded: $woffFile" -ForegroundColor Green
    }
    catch {
        Write-Host "  Failed to download $woffUrl" -ForegroundColor Red
    }
}

# Download italic
$italicWoff2 = "$baseUrl/latin-400-italic.woff2"
$italicWoff = "$baseUrl/latin-400-italic.woff"

try {
    Write-Host "Downloading Kanit-Italic.woff2..." -ForegroundColor Yellow
    Invoke-WebRequest -Uri $italicWoff2 -OutFile "$fontDir\Kanit-Italic.woff2" -ErrorAction Stop
    Write-Host "  Downloaded: Kanit-Italic.woff2" -ForegroundColor Green
}
catch {
    Write-Host "  Italic woff2 not available" -ForegroundColor Yellow
}

try {
    Write-Host "Downloading Kanit-Italic.woff..." -ForegroundColor Yellow
    Invoke-WebRequest -Uri $italicWoff -OutFile "$fontDir\Kanit-Italic.woff" -ErrorAction Stop
    Write-Host "  Downloaded: Kanit-Italic.woff" -ForegroundColor Green
}
catch {
    Write-Host "  Italic woff not available" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Font download complete!" -ForegroundColor Green
Write-Host "Now run 'npm run css:build' to compile Tailwind CSS" -ForegroundColor Cyan
