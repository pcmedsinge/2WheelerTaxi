# EP001 - Rider Management

## Overview
Handles rider registration, profile management, verification, and availability.

## Business Context
Riders are the service providers who own 2-wheelers and offer rides to commuters. They need to be registered, verified by admin, and manage their availability.

---

## User Stories

### US-001-001: Rider Registration (Basic) 🟡 Phase 1
**As a** Rider  
**I want to** register with my basic details  
**So that** I can start offering rides  

**Acceptance Criteria:**
- [ ] Rider can provide name, phone number, email
- [ ] System creates rider record with "Pending Approval" status
- [ ] Rider receives a unique rider ID

**Technical Notes:**
- Phase 1: Use hardcoded/seeded data, API structure ready
- No authentication required initially

---

### US-001-002: Get Rider Profile 🟡 Phase 1
**As a** System  
**I want to** retrieve rider details by ID  
**So that** booking service can access rider information  

**Acceptance Criteria:**
- [ ] API returns rider details for valid ID
- [ ] API returns appropriate error for invalid ID

---

### US-001-003: Rider Document Upload ⚪ Phase 4+
**As a** Rider  
**I want to** upload my driving license and vehicle documents  
**So that** admin can verify my eligibility  

**Acceptance Criteria:**
- [ ] Rider can upload driving license image
- [ ] Rider can upload vehicle registration document
- [ ] Rider can upload vehicle insurance document
- [ ] Documents are stored securely
- [ ] Admin can view uploaded documents

**Status:** ⚪ Deferred

---

### US-001-004: Rider Availability Toggle ⚪ Phase 2
**As a** Rider  
**I want to** mark myself as available or unavailable  
**So that** I only receive ride requests when I'm ready  

**Acceptance Criteria:**
- [ ] Rider can toggle availability status (Online/Offline)
- [ ] Only online riders receive ride requests
- [ ] System tracks rider's last known location when online

**Status:** ⚪ Deferred

---

### US-001-005: Rider Vehicle Details ⚪ Phase 2
**As a** Rider  
**I want to** add my vehicle details  
**So that** commuters know what vehicle to expect  

**Acceptance Criteria:**
- [ ] Rider can add vehicle type (Bike/Scooter)
- [ ] Rider can add vehicle number
- [ ] Rider can add vehicle model/color
- [ ] Details visible to commuter after booking

**Status:** ⚪ Deferred

---

### US-001-006: Rider Earnings Dashboard ⚪ Phase 4+
**As a** Rider  
**I want to** view my earnings summary  
**So that** I can track my income  

**Acceptance Criteria:**
- [ ] View daily/weekly/monthly earnings
- [ ] View total rides completed
- [ ] View payment history

**Status:** ⚪ Deferred

---

## Technical Considerations
- Rider entity will have `ApprovalStatus` (Pending, Approved, Rejected)
- Location tracking will be added in Phase 3 with maps integration
- Document storage will need cloud storage (Azure Blob/S3) in Phase 4+

---
*Last Updated: December 23, 2025*
