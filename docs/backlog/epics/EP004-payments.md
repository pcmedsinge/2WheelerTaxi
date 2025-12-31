# EP004 - Payments

## Overview
Handles fare calculation, payment processing, and financial transactions.

## Business Context
Commuters pay per ride with flat rate pricing initially. System needs to calculate fares and process payments (mock initially, real gateway later).

---

## User Stories

### US-004-001: Calculate Fare 🟡 Phase 1
**As a** System  
**I want to** calculate ride fare based on distance  
**So that** commuter knows the cost before booking  

**Acceptance Criteria:**
- [ ] Fare = Base fare + (Rate per km × Distance)
- [ ] Initial flat rate: ₹6 per kilometer
- [ ] Initial base fare: ₹20 (configurable)
- [ ] Return estimated fare in booking response

**Configuration:**
```
Base Fare: ₹20
Rate per KM: ₹6
Example: 10 km ride = ₹20 + (₹6 × 10) = ₹80
```

---

### US-004-002: Mock Payment Processing 🟡 Phase 1
**As a** System  
**I want to** simulate payment processing  
**So that** the complete flow works without real money  

**Acceptance Criteria:**
- [ ] Payment record is created when ride is completed
- [ ] Payment status: Pending → Success (simulated)
- [ ] Payment linked to booking ID
- [ ] Mock delay to simulate real payment (optional)

**Technical Notes:**
- No actual payment gateway integration
- All payments auto-succeed after mock processing
- Structure ready for real gateway integration later

---

### US-004-003: Multiple Payment Methods ⚪ Phase 4
**As a** Commuter  
**I want to** choose my payment method  
**So that** I can pay conveniently  

**Acceptance Criteria:**
- [ ] Support Cash payment
- [ ] Support UPI payment
- [ ] Support Wallet payment
- [ ] Save preferred payment method

**Status:** ⚪ Deferred

---

### US-004-004: Dynamic Pricing (Surge) ⚪ Phase 4+
**As a** System  
**I want to** apply surge pricing during high demand  
**So that** more riders are incentivized to come online  

**Acceptance Criteria:**
- [ ] Detect high demand areas/times
- [ ] Apply surge multiplier (1.2x, 1.5x, 2x)
- [ ] Show surge pricing clearly to commuter before booking
- [ ] Commuter can choose to wait for normal pricing

**Status:** ⚪ Deferred

---

### US-004-005: Subscription Plans ⚪ Phase 5+
**As a** Commuter  
**I want to** subscribe to monthly ride plans  
**So that** I can save money on regular commutes  

**Acceptance Criteria:**
- [ ] View available subscription plans
- [ ] Purchase subscription
- [ ] Track remaining rides/amount
- [ ] Auto-apply subscription benefits during booking

**Status:** ⚪ Deferred

---

## Technical Considerations
- Payment entity linked to Booking
- Pricing configuration should be externalized (not hardcoded)
- Prepare interface for payment gateway (easy to swap implementations)
- Consider refund scenarios in future

---
*Last Updated: December 23, 2025*
