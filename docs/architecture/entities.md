# Entity Design - 2Wheeler Taxi

## Overview
This document describes the core entities for the 2Wheeler Taxi application. Entities will evolve as features are added.

---

## Phase 1 Entities

### Rider
The service provider who owns a 2-wheeler and offers rides.

```
Rider
├── Id (Guid) - Primary Key
├── Name (string) - Required
├── Phone (string) - Required, Unique
├── Email (string) - Optional
├── ApprovalStatus (enum) - Pending, Approved, Rejected
├── CreatedAt (DateTime)
├── UpdatedAt (DateTime)
└── IsActive (bool) - Soft delete flag
```

**Future Fields (Phase 2+):**
- VehicleNumber, VehicleType, VehicleModel
- LicenseNumber, LicenseExpiryDate
- CurrentLatitude, CurrentLongitude
- IsOnline (availability)
- AverageRating, TotalRides
- ProfilePhotoUrl
- DocumentUrls (JSON)

---

### Commuter
The customer who books rides.

```
Commuter
├── Id (Guid) - Primary Key
├── Name (string) - Required
├── Phone (string) - Required, Unique
├── Email (string) - Optional
├── CreatedAt (DateTime)
├── UpdatedAt (DateTime)
└── IsActive (bool) - Soft delete flag
```

**Future Fields (Phase 2+):**
- ProfilePhotoUrl
- SavedLocations (separate table)
- AverageRating
- TotalRides

---

### Booking
The core entity representing a ride request and its lifecycle.

```
Booking
├── Id (Guid) - Primary Key
├── CommuterId (Guid) - Foreign Key → Commuter
├── RiderId (Guid?) - Foreign Key → Rider (nullable until assigned)
├── SourceAddress (string)
├── SourceLatitude (decimal)
├── SourceLongitude (decimal)
├── DestinationAddress (string)
├── DestinationLatitude (decimal)
├── DestinationLongitude (decimal)
├── DistanceKm (decimal)
├── EstimatedFare (decimal)
├── FinalFare (decimal?) - Set on completion
├── Status (enum) - See status values below
├── RequestedAt (DateTime)
├── AssignedAt (DateTime?)
├── StartedAt (DateTime?)
├── CompletedAt (DateTime?)
├── CancelledAt (DateTime?)
├── CancellationReason (string?)
└── CreatedAt (DateTime)
```

**Booking Status Values:**
```
Requested   → Initial state when commuter requests ride
Assigned    → Rider has been matched by system
Accepted    → Rider has accepted the ride
InProgress  → Ride has started (pickup done)
Completed   → Ride finished successfully
Rejected    → Rider rejected the assignment
Cancelled   → Cancelled by commuter or system
```

---

### Payment
Tracks payment for completed rides.

```
Payment
├── Id (Guid) - Primary Key
├── BookingId (Guid) - Foreign Key → Booking
├── Amount (decimal)
├── PaymentMethod (enum) - Cash, UPI, Wallet, Card
├── Status (enum) - Pending, Success, Failed
├── TransactionId (string?) - For gateway reference
├── ProcessedAt (DateTime?)
└── CreatedAt (DateTime)
```

**Phase 1 Note:** All payments will be mock (auto-success, no real gateway).

---

### PricingConfig
Stores pricing configuration (allows changes without code deployment).

```
PricingConfig
├── Id (Guid) - Primary Key
├── BaseFare (decimal) - e.g., ₹20
├── RatePerKm (decimal) - e.g., ₹6
├── SurgeMultiplier (decimal) - Default 1.0
├── IsActive (bool)
├── EffectiveFrom (DateTime)
└── EffectiveTo (DateTime?)
```

**Phase 1:** Single active config with flat rate.

---

## Entity Relationships

```
                    ┌─────────────┐
                    │   Commuter  │
                    └──────┬──────┘
                           │
                           │ 1:N
                           ▼
┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│    Rider    │────▶│   Booking   │────▶│   Payment   │
└─────────────┘ 1:N └─────────────┘ 1:1 └─────────────┘
                           │
                           │ uses
                           ▼
                    ┌─────────────┐
                    │PricingConfig│
                    └─────────────┘
```

---

## Future Entities (Not in Phase 1)

### SavedLocation (Phase 3)
```
SavedLocation
├── Id (Guid)
├── CommuterId (Guid)
├── Label (string) - Home, Work, Custom
├── Address (string)
├── Latitude (decimal)
├── Longitude (decimal)
└── CreatedAt (DateTime)
```

### Rating (Phase 5)
```
Rating
├── Id (Guid)
├── BookingId (Guid)
├── RaterId (Guid) - Who gave the rating
├── RaterType (enum) - Rider, Commuter
├── RateeId (Guid) - Who received the rating
├── RateeType (enum) - Rider, Commuter
├── Stars (int) - 1-5
├── Review (string?)
└── CreatedAt (DateTime)
```

### AdminUser (Phase 2)
```
AdminUser
├── Id (Guid)
├── Name (string)
├── Email (string)
├── PasswordHash (string)
├── Role (enum) - SuperAdmin, Support
├── IsActive (bool)
└── CreatedAt (DateTime)
```

---

## Database Considerations

### PostgreSQL Specifics
- Use `uuid` for primary keys
- Use `timestamp with time zone` for dates
- Consider `jsonb` for flexible fields (vehicle documents, metadata)
- Use enums as string columns (easier migrations)

### Indexing Strategy
- Index on `Rider.ApprovalStatus` (for admin queries)
- Index on `Booking.Status` (frequent filtering)
- Index on `Booking.CommuterId` and `Booking.RiderId` (lookups)
- Composite index on `Booking.Status, Booking.RequestedAt` (recent bookings)

---
*Last Updated: December 23, 2025*
