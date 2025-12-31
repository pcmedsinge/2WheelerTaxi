# EP003 - Booking Service

## Overview
Core service handling the ride booking lifecycle from request to completion.

## Business Context
This is the heart of the application. Commuters request rides, system matches with nearest available rider, and manages the entire ride lifecycle.

---

## User Stories

### US-003-001: Request a Ride 🟡 Phase 1
**As a** Commuter  
**I want to** enter pickup and drop locations  
**So that** I can book a ride  

**Acceptance Criteria:**
- [ ] Commuter can enter/select source address
- [ ] Commuter can enter/select destination address
- [ ] System calculates estimated fare (flat rate × distance)
- [ ] Booking request is created with status "Requested"
- [ ] Response includes booking ID, estimated fare, estimated distance

**Technical Notes:**
- Phase 1: Hardcoded coordinates for source/destination
- Distance calculation via map service abstraction

---

### US-003-002: Auto-Match Rider 🟡 Phase 1
**As a** System  
**I want to** automatically assign the nearest available rider  
**So that** commuter gets quick service  

**Acceptance Criteria:**
- [ ] System finds available riders near pickup location
- [ ] System selects the nearest rider
- [ ] Booking is updated with assigned rider ID
- [ ] Booking status changes to "Assigned"

**Technical Notes:**
- Phase 1: Return the single hardcoded rider (no actual distance calculation)
- Phase 3: Real location-based matching

---

### US-003-003: Get Booking Details 🟡 Phase 1
**As a** Commuter/Rider  
**I want to** view booking details  
**So that** I can see ride information  

**Acceptance Criteria:**
- [ ] API returns booking details by booking ID
- [ ] Details include: source, destination, fare, status, rider info, commuter info
- [ ] Appropriate error for invalid booking ID

---

### US-003-004: Update Booking Status 🟡 Phase 1
**As a** System  
**I want to** update booking status through its lifecycle  
**So that** all parties know the current state  

**Acceptance Criteria:**
- [ ] Status can be updated: Requested → Assigned → Accepted → InProgress → Completed
- [ ] Status can be updated to: Rejected (from Assigned)
- [ ] Status can be updated to: Cancelled (from Requested/Assigned/Accepted)
- [ ] Invalid status transitions are rejected

**Status Lifecycle:**
```
Requested → Assigned → Accepted → InProgress → Completed
              ↓          ↓
           Rejected   Cancelled
```

---

### US-003-005: Rider Accepts/Rejects Ride ⚪ Phase 2
**As a** Rider  
**I want to** accept or reject an assigned ride  
**So that** I have control over rides I take  

**Acceptance Criteria:**
- [ ] Rider can accept an assigned booking
- [ ] Rider can reject an assigned booking with reason
- [ ] On rejection, system attempts to find another rider
- [ ] Booking status updates accordingly

**Status:** ⚪ Deferred

---

### US-003-006: Start Ride ⚪ Phase 2
**As a** Rider  
**I want to** mark when I've picked up the commuter  
**So that** the ride officially starts  

**Acceptance Criteria:**
- [ ] Rider can mark "Ride Started" when commuter is picked up
- [ ] Status changes from Accepted to InProgress
- [ ] Ride start time is recorded

**Status:** ⚪ Deferred

---

### US-003-007: Complete Ride ⚪ Phase 2
**As a** Rider  
**I want to** mark ride as completed  
**So that** payment can be processed  

**Acceptance Criteria:**
- [ ] Rider can mark ride as completed at destination
- [ ] Final fare is calculated
- [ ] Status changes to Completed
- [ ] Ride end time is recorded
- [ ] Payment flow is triggered

**Status:** ⚪ Deferred

---

### US-003-008: Scheduled Rides ⚪ Phase 4+
**As a** Commuter  
**I want to** book a ride for a future date/time  
**So that** I can plan my travel in advance  

**Acceptance Criteria:**
- [ ] Commuter can select future date and time
- [ ] System validates minimum advance booking time
- [ ] Rider matching happens closer to scheduled time
- [ ] Notifications sent to both parties before ride time

**Status:** ⚪ Deferred

---

## Technical Considerations
- Booking entity is central, links Rider and Commuter
- Status transitions should be validated (state machine pattern)
- Consider adding OTP verification for ride start in future
- Real-time tracking will be added in Phase 3

---
*Last Updated: December 23, 2025*
