# EP007 - Ratings & Reviews

## Overview
Handles ratings and reviews for both riders and commuters after ride completion.

## Business Context
Two-way ratings help maintain service quality. Commuters rate riders to help future commuters, and riders rate commuters to flag problematic customers.

---

## User Stories

### US-007-001: Commuter Rates Rider ⚪ Phase 5
**As a** Commuter  
**I want to** rate my rider after the ride  
**So that** good riders are recognized and others can make informed choices  

**Acceptance Criteria:**
- [ ] Rating prompt appears after ride completion
- [ ] Star rating (1-5 stars)
- [ ] Optional text review
- [ ] Rating linked to booking
- [ ] Rider's average rating is updated

**Status:** ⚪ Deferred

---

### US-007-002: Rider Rates Commuter ⚪ Phase 5
**As a** Rider  
**I want to** rate my commuter after the ride  
**So that** I can flag problematic customers  

**Acceptance Criteria:**
- [ ] Rating prompt appears after ride completion
- [ ] Star rating (1-5 stars)
- [ ] Option to report issues (no-show, rude behavior, etc.)
- [ ] Commuter's rating is updated

**Status:** ⚪ Deferred

---

### US-007-003: View Rider Rating ⚪ Phase 5
**As a** Commuter  
**I want to** see the rider's rating when assigned  
**So that** I know what to expect  

**Acceptance Criteria:**
- [ ] Rider's average rating shown after assignment
- [ ] Total number of rides shown
- [ ] Option to view recent reviews (optional)

**Status:** ⚪ Deferred

---

### US-007-004: Low Rating Actions ⚪ Phase 5+
**As a** System  
**I want to** take action on consistently low-rated users  
**So that** service quality is maintained  

**Acceptance Criteria:**
- [ ] Alert admin when rider's rating drops below threshold
- [ ] Temporary suspension for very low ratings
- [ ] Warning notifications to user
- [ ] Rehabilitation path (training, etc.)

**Status:** ⚪ Deferred

---

## Technical Considerations
- Rating entity linked to Booking (one rating per completed booking)
- Calculate running average efficiently
- Consider weighted averages (recent rides matter more)
- Handle cases where user doesn't rate (timeout, default)

---
*Last Updated: December 23, 2025*
