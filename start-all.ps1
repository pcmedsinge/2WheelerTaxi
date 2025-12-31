# start-all.ps1 - Start all 2Wheeler Taxi applications
# Usage: .\start-all.ps1

$rootPath = $PSScriptRoot

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "   2Wheeler Taxi - Starting All Apps   " -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Start API
Write-Host "[1/3] Starting Backend API..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$rootPath'; Write-Host 'Backend API' -ForegroundColor Green; dotnet run --project src\TwoWheelerTaxi.Api\TwoWheelerTaxi.Api.csproj"

# Wait for API to initialize
Write-Host "      Waiting for API to start..." -ForegroundColor Gray
Start-Sleep -Seconds 5

# Start Commuter App
Write-Host "[2/3] Starting Commuter App..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$rootPath\client\commuter-app'; Write-Host 'Commuter App' -ForegroundColor Green; npm run dev"

Start-Sleep -Seconds 2

# Start Rider App
Write-Host "[3/3] Starting Rider App..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$rootPath\client\rider-app'; Write-Host 'Rider App' -ForegroundColor Blue; npm run dev"

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "   All applications are starting!      " -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Application URLs:" -ForegroundColor White
Write-Host "  Backend API (Swagger): " -NoNewline; Write-Host "http://localhost:5235" -ForegroundColor Cyan
Write-Host "  Commuter App:          " -NoNewline; Write-Host "http://localhost:5173" -ForegroundColor Cyan
Write-Host "  Rider App:             " -NoNewline; Write-Host "http://localhost:5174" -ForegroundColor Cyan
Write-Host ""
Write-Host "Test Credentials:" -ForegroundColor White
Write-Host "  Rider ID:    11111111-1111-1111-1111-111111111111"
Write-Host "  Commuter ID: 22222222-2222-2222-2222-222222222222"
Write-Host ""
Write-Host "Press any key to open apps in browser..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

# Open browsers
Start-Process "http://localhost:5173"
Start-Process "http://localhost:5174"
