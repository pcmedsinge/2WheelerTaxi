# Architecture Decision Records (ADR)

## Overview
This document tracks key architectural decisions made for the 2Wheeler Taxi project.

---

## ADR-001: API-First Development Approach

**Date:** December 23, 2025  
**Status:** Accepted

### Context
We need to build a taxi booking platform that will eventually have multiple clients (mobile apps, web app, admin portal).

### Decision
Adopt API-first development approach using ASP.NET Core Web API. Focus on building robust APIs with JSON responses before any UI development.

### Consequences
- **Positive:** Flexibility to add any UI later (React, Flutter, etc.)
- **Positive:** Clear contract between frontend and backend
- **Positive:** Easier testing and documentation
- **Negative:** No visual interface initially

---

## ADR-002: PostgreSQL as Primary Database

**Date:** December 23, 2025  
**Status:** Accepted

### Context
Need a reliable, scalable database that supports complex queries and geospatial data (for future location features).

### Decision
Use PostgreSQL with Entity Framework Core as ORM.

### Consequences
- **Positive:** Excellent support for geospatial queries (PostGIS)
- **Positive:** Strong ACID compliance
- **Positive:** Good EF Core support
- **Negative:** Team has limited PostgreSQL experience (learning curve)

---

## ADR-003: Map Service Abstraction Layer

**Date:** December 23, 2025  
**Status:** Accepted

### Context
Maps are essential for the application, but we want to start with free services and potentially migrate to paid services (Google Maps) later.

### Decision
Create an `IMapService` interface with implementations:
1. `OpenStreetMapService` - Initial free implementation
2. `GoogleMapService` - Future paid implementation

### Interface Design
```csharp
public interface IMapService
{
    Task<double> CalculateDistanceAsync(Coordinates source, Coordinates destination);
    Task<IEnumerable<AddressSuggestion>> GetAddressSuggestionsAsync(string query);
    Task<Coordinates> GeocodeAsync(string address);
    Task<string> ReverseGeocodeAsync(Coordinates coordinates);
}
```

### Consequences
- **Positive:** Easy to swap map providers
- **Positive:** Start with free tier, upgrade when needed
- **Positive:** Testable with mock implementations
- **Negative:** Additional abstraction layer to maintain

---

## ADR-004: Separate Rider and Commuter Entities

**Date:** December 23, 2025  
**Status:** Accepted

### Context
Initially considered a single `Person` table with a `Type` column. However, riders and commuters will have significantly different attributes.

### Decision
Maintain separate `Rider` and `Commuter` tables from the start.

### Rationale
- Riders need: Vehicle info, documents, approval status, online/offline status, earnings
- Commuters need: Saved locations, ride history, payment methods
- Separate tables allow independent evolution without complex migrations

### Consequences
- **Positive:** Cleaner data model
- **Positive:** Easier to extend each entity
- **Negative:** Cannot have a single person be both rider and commuter (acceptable for MVP)

---

## ADR-005: Mock Payment Gateway for Phase 1

**Date:** December 23, 2025  
**Status:** Accepted

### Context
Payment integration is complex and requires compliance considerations. We want to complete the booking flow without real payments initially.

### Decision
Implement a mock payment service that:
1. Creates payment records
2. Automatically marks payments as successful
3. Has the same interface as a real payment gateway

### Interface Design
```csharp
public interface IPaymentService
{
    Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request);
    Task<PaymentStatus> GetPaymentStatusAsync(Guid paymentId);
}
```

### Consequences
- **Positive:** Complete end-to-end flow testable
- **Positive:** Easy to swap with real gateway later
- **Positive:** No compliance concerns during development
- **Negative:** Not suitable for production without real integration

---

## ADR-006: Booking Status State Machine

**Date:** December 23, 2025  
**Status:** Accepted

### Context
Booking status transitions need to be controlled to maintain data integrity.

### Decision
Implement status transitions as a state machine:

```
                                  ┌──────────┐
                                  │ Rejected │
                                  └──────────┘
                                       ▲
                                       │
┌───────────┐    ┌──────────┐    ┌──────────┐    ┌────────────┐    ┌───────────┐
│ Requested │───▶│ Assigned │───▶│ Accepted │───▶│ InProgress │───▶│ Completed │
└───────────┘    └──────────┘    └──────────┘    └────────────┘    └───────────┘
      │               │               │
      │               │               │
      └───────────────┴───────────────┘
                      │
                      ▼
                ┌───────────┐
                │ Cancelled │
                └───────────┘
```

### Valid Transitions
| From | To |
|------|-----|
| Requested | Assigned, Cancelled |
| Assigned | Accepted, Rejected, Cancelled |
| Accepted | InProgress, Cancelled |
| InProgress | Completed |

### Consequences
- **Positive:** Prevents invalid state transitions
- **Positive:** Clear audit trail
- **Positive:** Business rules enforced at domain level
- **Negative:** Slightly more complex implementation

---

## ADR-007: Flat Rate Pricing Initially

**Date:** December 23, 2025  
**Status:** Accepted

### Context
Need a simple pricing model for Phase 1. Complex pricing (surge, time-based) can come later.

### Decision
Implement flat rate pricing:
```
Fare = Base Fare + (Rate per KM × Distance)
```

Initial values:
- Base Fare: ₹20
- Rate per KM: ₹6

Store in `PricingConfig` table for easy modification.

### Consequences
- **Positive:** Simple to implement and understand
- **Positive:** Configurable without code changes
- **Negative:** Doesn't account for traffic, time, demand

---

## ADR-008: Skip Authentication for Phase 1

**Date:** December 23, 2025  
**Status:** Accepted

### Context
Authentication adds complexity. For Phase 1, we want to focus on core booking functionality.

### Decision
Skip authentication in Phase 1. Use entity IDs directly in API requests.

### Mitigation
- APIs will be ready for authentication headers
- Add authentication in Phase 2 before any real deployment

### Consequences
- **Positive:** Faster development
- **Positive:** Easier testing
- **Negative:** Not production-ready without auth
- **Negative:** No user context in requests

---

## Future ADRs (To Be Decided)

- ADR-009: Real-time Communication (WebSocket vs SignalR)
- ADR-010: Notification Service Architecture
- ADR-011: Cloud Deployment Strategy
- ADR-012: Caching Strategy

---
*Last Updated: December 23, 2025*
