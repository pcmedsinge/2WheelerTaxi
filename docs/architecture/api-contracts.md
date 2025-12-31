# API Contracts - 2Wheeler Taxi

## Overview
RESTful API design for the 2Wheeler Taxi application. All APIs return JSON.

## Base URL
```
Development: https://localhost:5001/api
Production: https://api.2wheelertaxi.com/api (future)
```

## Common Response Format
```json
{
  "success": true,
  "data": { },
  "message": "Operation successful",
  "errors": []
}
```

## Error Response Format
```json
{
  "success": false,
  "data": null,
  "message": "Validation failed",
  "errors": [
    { "field": "Phone", "message": "Phone number is required" }
  ]
}
```

---

## Phase 1 API Endpoints

### Rider APIs

#### POST /api/riders
Create a new rider registration.

**Request:**
```json
{
  "name": "Rajesh Kumar",
  "phone": "9876543210",
  "email": "rajesh@email.com"
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Rajesh Kumar",
    "phone": "9876543210",
    "email": "rajesh@email.com",
    "approvalStatus": "Pending",
    "createdAt": "2025-12-23T10:00:00Z"
  },
  "message": "Rider registered successfully. Pending admin approval."
}
```

---

#### GET /api/riders/{id}
Get rider details by ID.

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Rajesh Kumar",
    "phone": "9876543210",
    "email": "rajesh@email.com",
    "approvalStatus": "Approved",
    "createdAt": "2025-12-23T10:00:00Z"
  }
}
```

---

### Commuter APIs

#### POST /api/commuters
Create a new commuter registration.

**Request:**
```json
{
  "name": "Priya Sharma",
  "phone": "9123456780",
  "email": "priya@email.com"
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "data": {
    "id": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
    "name": "Priya Sharma",
    "phone": "9123456780",
    "email": "priya@email.com",
    "createdAt": "2025-12-23T10:00:00Z"
  },
  "message": "Commuter registered successfully."
}
```

---

#### GET /api/commuters/{id}
Get commuter details by ID.

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "id": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
    "name": "Priya Sharma",
    "phone": "9123456780",
    "email": "priya@email.com",
    "createdAt": "2025-12-23T10:00:00Z"
  }
}
```

---

### Booking APIs

#### POST /api/bookings
Create a new ride booking request.

**Request:**
```json
{
  "commuterId": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
  "source": {
    "address": "MG Road Metro Station, Bangalore",
    "latitude": 12.9716,
    "longitude": 77.5946
  },
  "destination": {
    "address": "Koramangala 4th Block, Bangalore",
    "latitude": 12.9352,
    "longitude": 77.6245
  }
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "data": {
    "id": "5fa85f64-5717-4562-b3fc-2c963f66afa8",
    "commuterId": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
    "riderId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "source": {
      "address": "MG Road Metro Station, Bangalore",
      "latitude": 12.9716,
      "longitude": 77.5946
    },
    "destination": {
      "address": "Koramangala 4th Block, Bangalore",
      "latitude": 12.9352,
      "longitude": 77.6245
    },
    "distanceKm": 5.2,
    "estimatedFare": 51.20,
    "status": "Assigned",
    "requestedAt": "2025-12-23T10:30:00Z",
    "rider": {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "name": "Rajesh Kumar",
      "phone": "9876543210"
    }
  },
  "message": "Ride booked successfully. Rider assigned."
}
```

---

#### GET /api/bookings/{id}
Get booking details.

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "id": "5fa85f64-5717-4562-b3fc-2c963f66afa8",
    "commuterId": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
    "riderId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "source": {
      "address": "MG Road Metro Station, Bangalore",
      "latitude": 12.9716,
      "longitude": 77.5946
    },
    "destination": {
      "address": "Koramangala 4th Block, Bangalore",
      "latitude": 12.9352,
      "longitude": 77.6245
    },
    "distanceKm": 5.2,
    "estimatedFare": 51.20,
    "finalFare": null,
    "status": "Assigned",
    "requestedAt": "2025-12-23T10:30:00Z",
    "assignedAt": "2025-12-23T10:30:05Z",
    "startedAt": null,
    "completedAt": null,
    "commuter": {
      "id": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
      "name": "Priya Sharma",
      "phone": "9123456780"
    },
    "rider": {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "name": "Rajesh Kumar",
      "phone": "9876543210"
    }
  }
}
```

---

#### PATCH /api/bookings/{id}/status
Update booking status.

**Request:**
```json
{
  "status": "Completed",
  "reason": null
}
```

**Valid Status Transitions:**
- `Requested` → `Assigned`, `Cancelled`
- `Assigned` → `Accepted`, `Rejected`, `Cancelled`
- `Accepted` → `InProgress`, `Cancelled`
- `InProgress` → `Completed`

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "id": "5fa85f64-5717-4562-b3fc-2c963f66afa8",
    "status": "Completed",
    "completedAt": "2025-12-23T11:00:00Z",
    "finalFare": 51.20
  },
  "message": "Booking status updated to Completed."
}
```

---

### Admin APIs

#### GET /api/admin/riders/pending
Get list of riders pending approval.

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "riders": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "name": "Rajesh Kumar",
        "phone": "9876543210",
        "email": "rajesh@email.com",
        "createdAt": "2025-12-23T10:00:00Z"
      }
    ],
    "totalCount": 1
  }
}
```

---

#### PATCH /api/admin/riders/{id}/approve
Approve a rider.

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "approvalStatus": "Approved"
  },
  "message": "Rider approved successfully."
}
```

---

#### PATCH /api/admin/riders/{id}/reject
Reject a rider.

**Request:**
```json
{
  "reason": "Incomplete documentation"
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "approvalStatus": "Rejected",
    "rejectionReason": "Incomplete documentation"
  },
  "message": "Rider rejected."
}
```

---

### Payment APIs

#### GET /api/bookings/{bookingId}/payment
Get payment details for a booking.

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "id": "6fa85f64-5717-4562-b3fc-2c963f66afa9",
    "bookingId": "5fa85f64-5717-4562-b3fc-2c963f66afa8",
    "amount": 51.20,
    "paymentMethod": "Cash",
    "status": "Success",
    "processedAt": "2025-12-23T11:00:30Z"
  }
}
```

---

## HTTP Status Codes

| Code | Usage |
|------|-------|
| 200 | Success (GET, PATCH) |
| 201 | Created (POST) |
| 400 | Bad Request (validation errors) |
| 404 | Not Found |
| 409 | Conflict (e.g., invalid status transition) |
| 500 | Internal Server Error |

---

## Future API Endpoints (Not in Phase 1)

### Authentication (Phase 2+)
- `POST /api/auth/send-otp`
- `POST /api/auth/verify-otp`
- `POST /api/auth/refresh-token`

### Maps (Phase 3)
- `GET /api/maps/suggestions?query=MG+Road`
- `GET /api/maps/geocode?address=MG+Road+Bangalore`
- `GET /api/maps/distance?from=lat,lng&to=lat,lng`

### Ratings (Phase 5)
- `POST /api/bookings/{id}/rating`
- `GET /api/riders/{id}/ratings`

---
*Last Updated: December 23, 2025*
