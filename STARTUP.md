# 2Wheeler Taxi - Startup Guide

## Prerequisites

Before running the application, ensure you have:

- [x] **.NET 10 SDK** - [Download](https://dotnet.microsoft.com/download)
- [x] **Node.js 18+** - [Download](https://nodejs.org/)
- [x] **PostgreSQL** - Running on port 5433
- [x] **VS Code** (recommended)

---

## Quick Start (All Apps)

### Step 1: Start PostgreSQL
Make sure PostgreSQL is running on port 5433.

### Step 2: Start Backend API
```powershell
cd d:\PracticeApps\SideProjects\2WheerlerTaxi
dotnet run --project src\TwoWheelerTaxi.Api\TwoWheelerTaxi.Api.csproj
```
Wait for: `Now listening on: http://localhost:5235`

### Step 3: Start Commuter App (New Terminal)
```powershell
cd d:\PracticeApps\SideProjects\2WheerlerTaxi\client\commuter-app
npm run dev
```
Wait for: `Local: http://localhost:5173/`

### Step 4: Start Rider App (New Terminal)
```powershell
cd d:\PracticeApps\SideProjects\2WheerlerTaxi\client\rider-app
npm run dev
```
Wait for: `Local: http://localhost:5174/`

---

## Application URLs

| Application | URL | Description |
|-------------|-----|-------------|
| **Backend API** | http://localhost:5235 | Swagger UI for API testing |
| **Commuter App** | http://localhost:5173 | Book rides as a commuter |
| **Rider App** | http://localhost:5174 | Accept rides as a rider |

---

## Test Credentials

### Seeded Users (Auto-created)

| Role | ID | Name |
|------|-----|------|
| **Rider** | `11111111-1111-1111-1111-111111111111` | Test Rider (Approved) |
| **Commuter** | `22222222-2222-2222-2222-222222222222` | Test Commuter |

---

## Complete Test Flow

### 1. Login to Both Apps
- **Commuter App** (5173): Login with commuter ID `22222222-2222-2222-2222-222222222222`
- **Rider App** (5174): Login with rider ID `11111111-1111-1111-1111-111111111111`

### 2. Book a Ride (Commuter App)
- Click "Book Ride" button
- You'll see "Finding Rider..." status

### 3. Accept the Ride (Rider App)
- Go Online
- When booking appears, click "Accept Ride"

### 4. Complete the Ride (Rider App)
- Click "Start Ride" (when at pickup)
- Click "Complete Ride" (when at dropoff)

### 5. View Payment (Commuter App)
- See the final fare and payment details

---

## Troubleshooting

### Database Connection Failed
```
Check: Is PostgreSQL running on port 5433?
Check: Is password correct in appsettings.json?

Connection string location:
src\TwoWheelerTaxi.Api\appsettings.json
```

### API Not Starting
```powershell
# Rebuild the solution
cd d:\PracticeApps\SideProjects\2WheerlerTaxi
dotnet build
```

### Frontend Not Starting
```powershell
# Reinstall dependencies
cd client\commuter-app
npm install

cd ..\rider-app
npm install
```

### Port Already in Use
```powershell
# Find and kill process on port (example: 5235)
netstat -ano | findstr :5235
taskkill /PID <PID> /F
```

---

## Project Structure

```
2WheerlerTaxi/
├── src/                          # Backend (.NET)
│   ├── TwoWheelerTaxi.Api/       # REST API (port 5235)
│   ├── TwoWheelerTaxi.Application/
│   ├── TwoWheelerTaxi.Domain/
│   └── TwoWheelerTaxi.Infrastructure/
├── client/                       # Frontend (React)
│   ├── commuter-app/             # Commuter UI (port 5173)
│   └── rider-app/                # Rider UI (port 5174)
├── docs/                         # Documentation
│   ├── backlog/                  # User stories & epics
│   └── architecture/             # Technical docs
└── STARTUP.md                    # This file
```

---

## Useful Commands

### Backend
```powershell
# Build
dotnet build

# Run
dotnet run --project src\TwoWheelerTaxi.Api\TwoWheelerTaxi.Api.csproj

# Run with watch (auto-reload)
dotnet watch --project src\TwoWheelerTaxi.Api\TwoWheelerTaxi.Api.csproj

# Apply migrations
dotnet ef database update --project src\TwoWheelerTaxi.Infrastructure --startup-project src\TwoWheelerTaxi.Api
```

### Frontend
```powershell
# Install dependencies
npm install

# Run dev server
npm run dev

# Build for production
npm run build
```

---

## One-Click Start Script (Optional)

Create a `start-all.ps1` file in root:

```powershell
# start-all.ps1
Write-Host "Starting 2Wheeler Taxi System..." -ForegroundColor Green

# Start API in new window
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD'; dotnet run --project src\TwoWheelerTaxi.Api\TwoWheelerTaxi.Api.csproj"

# Wait for API to start
Start-Sleep -Seconds 5

# Start Commuter App in new window
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD\client\commuter-app'; npm run dev"

# Start Rider App in new window
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD\client\rider-app'; npm run dev"

Write-Host "All apps starting! Check the terminal windows." -ForegroundColor Green
Write-Host ""
Write-Host "URLs:" -ForegroundColor Yellow
Write-Host "  API:      http://localhost:5235" 
Write-Host "  Commuter: http://localhost:5173"
Write-Host "  Rider:    http://localhost:5174"
```

Run with: `.\start-all.ps1`

---

*Last Updated: December 29, 2025*
