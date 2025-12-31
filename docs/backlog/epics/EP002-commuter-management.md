# EP002 - Commuter Management

## Overview
Handles commuter registration, profile management, and saved locations.

## Business Context
Commuters are the customers who book rides. They need a simple registration process and ability to manage their profile and favorite locations.

---

## User Stories

### US-002-001: Commuter Registration (Basic) 🟡 Phase 1
**As a** Commuter  
**I want to** register with my basic details  
**So that** I can book rides  

**Acceptance Criteria:**
- [ ] Commuter can provide name, phone number, email
- [ ] System creates commuter record
- [ ] Commuter receives a unique commuter ID

**Technical Notes:**
- Phase 1: Use hardcoded/seeded data, API structure ready
- No authentication required initially

---

### US-002-002: Get Commuter Profile 🟡 Phase 1
**As a** System  
**I want to** retrieve commuter details by ID  
**So that** booking service can access commuter information  

**Acceptance Criteria:**
- [ ] API returns commuter details for valid ID
- [ ] API returns appropriate error for invalid ID

---

### US-002-003: Update Commuter Profile ⚪ Phase 2
**As a** Commuter  
**I want to** update my profile information  
**So that** my details are always current  

**Acceptance Criteria:**
- [ ] Commuter can update name
- [ ] Commuter can update phone number
- [ ] Commuter can update email
- [ ] Commuter can add/update profile photo

**Status:** ⚪ Deferred

---

### US-002-004: Saved Locations ⚪ Phase 3
**As a** Commuter  
**I want to** save frequently used locations (Home, Work, etc.)  
**So that** I can quickly book rides to common destinations  

**Acceptance Criteria:**
- [ ] Commuter can save location with a label (Home, Work, Custom)
- [ ] Commuter can edit saved locations
- [ ] Commuter can delete saved locations
- [ ] Saved locations appear in booking source/destination dropdown

**Status:** ⚪ Deferred

---

### US-002-005: Ride History ⚪ Phase 2
**As a** Commuter  
**I want to** view my past rides  
**So that** I can track my travel history and expenses  

**Acceptance Criteria:**
- [ ] View list of past rides with date, route, fare
- [ ] View detailed information for a specific ride
- [ ] Filter rides by date range

**Status:** ⚪ Deferred

---

## Technical Considerations
- Commuter entity will be simpler than Rider (no approval workflow)
- Saved locations feature depends on Maps Integration (EP005)
- Consider adding emergency contact feature in future

---
*Last Updated: December 23, 2025*
