# EP006 - Admin Portal

## Overview
Administrative functions for managing riders, monitoring operations, and handling support.

## Business Context
Admin users need to approve riders, monitor system health, handle disputes, and manage overall operations of the taxi service.

---

## User Stories

### US-006-001: Approve/Reject Rider 🟡 Phase 1
**As an** Admin  
**I want to** approve or reject rider registrations  
**So that** only verified riders can offer services  

**Acceptance Criteria:**
- [ ] View list of riders pending approval
- [ ] View rider details (name, phone, email)
- [ ] Approve rider (status → Approved)
- [ ] Reject rider with reason (status → Rejected)
- [ ] Only approved riders can be matched for bookings

**Technical Notes:**
- Phase 1: Simple API endpoints
- Future: Admin UI dashboard

---

### US-006-002: View All Riders ⚪ Phase 2
**As an** Admin  
**I want to** view all registered riders  
**So that** I can monitor the rider base  

**Acceptance Criteria:**
- [ ] List all riders with pagination
- [ ] Filter by status (Pending, Approved, Rejected)
- [ ] Search by name, phone, email
- [ ] View rider's total rides and rating

**Status:** ⚪ Deferred

---

### US-006-003: View All Bookings ⚪ Phase 2
**As an** Admin  
**I want to** view all bookings  
**So that** I can monitor operations  

**Acceptance Criteria:**
- [ ] List all bookings with pagination
- [ ] Filter by status, date range
- [ ] View booking details
- [ ] See daily/weekly booking counts

**Status:** ⚪ Deferred

---

### US-006-004: Dashboard Analytics ⚪ Phase 5
**As an** Admin  
**I want to** see key metrics on a dashboard  
**So that** I can understand business performance  

**Acceptance Criteria:**
- [ ] Total active riders
- [ ] Total registered commuters
- [ ] Today's bookings count
- [ ] Revenue summary
- [ ] Popular pickup/drop locations
- [ ] Peak hours analysis

**Status:** ⚪ Deferred

---

### US-006-005: Handle Disputes ⚪ Phase 5+
**As an** Admin  
**I want to** manage complaints and disputes  
**So that** customer issues are resolved  

**Acceptance Criteria:**
- [ ] View reported issues from commuters/riders
- [ ] Review ride details for disputed trips
- [ ] Issue refunds if necessary
- [ ] Warn/suspend riders for violations
- [ ] Track dispute resolution status

**Status:** ⚪ Deferred

---

## Technical Considerations
- Admin APIs should be separate from public APIs
- Consider role-based access (Super Admin, Support Staff) in future
- Audit logging for admin actions
- Admin authentication will be needed (Phase 2+)

---
*Last Updated: December 23, 2025*
