# Phase 1 Plan - 2Wheeler Taxi

## Objective
Build the foundational APIs for core booking flow with hardcoded/seeded data.

## Duration Estimate
2-3 weeks (depending on available time)

---

## Scope Summary

### In Scope ✅
- Project structure setup
- Database setup with PostgreSQL
- Core entities (Rider, Commuter, Booking, Payment, PricingConfig)
- Seed data (1 rider, 1 commuter)
- Rider registration API (structure ready)
- Commuter registration API (structure ready)
- Booking creation with auto-assignment
- Booking status management
- Mock payment processing
- Flat rate fare calculation
- Admin rider approval APIs
- Map service abstraction (interface + mock implementation)

### Out of Scope ❌
- Authentication
- Real map integration
- Real payment gateway
- Real-time tracking
- Notifications
- Ratings/Reviews
- Subscription/dynamic pricing
- UI of any kind

---

## User Stories for Phase 1

| ID | Story | Priority |
|----|-------|----------|
| US-001-001 | Rider Registration (Basic) | High |
| US-001-002 | Get Rider Profile | High |
| US-002-001 | Commuter Registration (Basic) | High |
| US-002-002 | Get Commuter Profile | High |
| US-003-001 | Request a Ride | High |
| US-003-002 | Auto-Match Rider | High |
| US-003-003 | Get Booking Details | High |
| US-003-004 | Update Booking Status | High |
| US-004-001 | Calculate Fare | High |
| US-004-002 | Mock Payment Processing | Medium |
| US-005-001 | Distance Calculation (Mock) | Medium |
| US-006-001 | Approve/Reject Rider | Medium |

---

## Technical Tasks

### 1. Project Setup
- [ ] Create ASP.NET Core Web API project
- [ ] Set up solution structure (Clean Architecture)
- [ ] Configure PostgreSQL connection
- [ ] Set up Entity Framework Core
- [ ] Configure dependency injection
- [ ] Set up logging (Serilog recommended)
- [ ] Configure Swagger/OpenAPI

### 2. Domain Layer
- [ ] Create Rider entity
- [ ] Create Commuter entity
- [ ] Create Booking entity
- [ ] Create Payment entity
- [ ] Create PricingConfig entity
- [ ] Create enums (ApprovalStatus, BookingStatus, PaymentStatus)
- [ ] Create value objects (Coordinates, Location)

### 3. Infrastructure Layer
- [ ] Create DbContext
- [ ] Create entity configurations (Fluent API)
- [ ] Create migrations
- [ ] Create seed data
- [ ] Create repositories (if using repository pattern)

### 4. Application Layer
- [ ] Create DTOs (Request/Response)
- [ ] Create service interfaces
- [ ] Implement RiderService
- [ ] Implement CommuterService
- [ ] Implement BookingService
- [ ] Implement PaymentService
- [ ] Implement PricingService
- [ ] Create IMapService interface
- [ ] Implement MockMapService

### 5. API Layer
- [ ] Create RidersController
- [ ] Create CommutersController
- [ ] Create BookingsController
- [ ] Create AdminController
- [ ] Implement global error handling
- [ ] Implement response wrapper

### 6. Testing
- [ ] Unit tests for services
- [ ] Integration tests for APIs
- [ ] Test booking flow end-to-end

---

## Project Structure (Proposed)

```
TwoWheelerTaxi/
├── src/
│   ├── TwoWheelerTaxi.Api/              # Web API project
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── TwoWheelerTaxi.Application/      # Business logic
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   └── Validators/
│   │
│   ├── TwoWheelerTaxi.Domain/           # Entities & business rules
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── ValueObjects/
│   │
│   └── TwoWheelerTaxi.Infrastructure/   # Data access & external services
│       ├── Data/
│       │   ├── Configurations/
│       │   ├── Migrations/
│       │   └── AppDbContext.cs
│       ├── Services/
│       │   └── Maps/
│       └── Seed/
│
├── tests/
│   ├── TwoWheelerTaxi.UnitTests/
│   └── TwoWheelerTaxi.IntegrationTests/
│
├── docs/                                 # Documentation (already created)
│
└── TwoWheelerTaxi.sln
```

---

## Definition of Done (Phase 1)

- [ ] All Phase 1 APIs working via Swagger
- [ ] Booking flow works end-to-end: Request → Assign → Accept → InProgress → Complete → Payment
- [ ] Seed data loads on startup
- [ ] Admin can approve/reject riders
- [ ] Fare calculation works with flat rate
- [ ] All unit tests passing
- [ ] API documentation complete in Swagger
- [ ] Code reviewed and refactored

---

## Dependencies & Tools

| Tool | Purpose |
|------|---------|
| .NET 8 SDK | Runtime |
| PostgreSQL 15+ | Database |
| Entity Framework Core 8 | ORM |
| Swagger (Swashbuckle) | API Documentation |
| Serilog | Logging |
| FluentValidation | Input validation |
| AutoMapper | DTO mapping |

---

## Next Steps
1. Confirm this plan looks good
2. Set up development environment (PostgreSQL)
3. Create the solution structure
4. Start implementing entity by entity

---
*Last Updated: December 23, 2025*
