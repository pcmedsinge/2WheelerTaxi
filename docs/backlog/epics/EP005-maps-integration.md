# EP005 - Maps Integration

## Overview
Handles location services including geocoding, distance calculation, and address suggestions.

## Business Context
Maps are essential for the taxi experience - users need address autocomplete, system needs distance calculation, and future features need real-time tracking.

## Design Decision
**Abstraction Layer:** All map operations will go through `IMapService` interface, allowing easy swap between providers (OpenStreetMap → Google Maps).

---

## User Stories

### US-005-001: Distance Calculation 🟡 Phase 1
**As a** System  
**I want to** calculate distance between two points  
**So that** fare can be calculated accurately  

**Acceptance Criteria:**
- [ ] API accepts source and destination coordinates
- [ ] Returns distance in kilometers
- [ ] Uses map service abstraction (IMapService)
- [ ] Phase 1: Works with hardcoded coordinates

**Technical Notes:**
- Start with OpenStreetMap/OSRM (free)
- Haversine formula as fallback for straight-line distance

---

### US-005-002: Address Autocomplete ⚪ Phase 3
**As a** Commuter  
**I want to** get address suggestions as I type  
**So that** I can quickly enter locations like Ola/Uber  

**Acceptance Criteria:**
- [ ] Suggestions appear after 3 characters typed
- [ ] Results prioritized by proximity to user's location
- [ ] Results limited to the city (configurable boundary)
- [ ] Selecting suggestion fills complete address + coordinates

**Status:** ⚪ Deferred

**Technical Notes:**
- Use Nominatim (OpenStreetMap) for free geocoding
- Rate limiting required (1 request/second for free tier)

---

### US-005-003: Geocoding (Address → Coordinates) ⚪ Phase 3
**As a** System  
**I want to** convert addresses to coordinates  
**So that** locations can be stored and processed  

**Acceptance Criteria:**
- [ ] API accepts address string
- [ ] Returns latitude and longitude
- [ ] Handles ambiguous addresses gracefully
- [ ] Caches results to reduce API calls

**Status:** ⚪ Deferred

---

### US-005-004: Real-Time Tracking ⚪ Phase 4+
**As a** Commuter  
**I want to** track my rider's location in real-time  
**So that** I know when they'll arrive  

**Acceptance Criteria:**
- [ ] Rider's location updates every few seconds
- [ ] Commuter sees rider moving on map
- [ ] ETA updates based on real-time position
- [ ] Works from booking acceptance to ride completion

**Status:** ⚪ Deferred

**Technical Notes:**
- Requires WebSocket/SignalR for real-time updates
- Consider battery impact on rider's device

---

## Map Service Abstraction

```csharp
public interface IMapService
{
    Task<double> CalculateDistanceAsync(Coordinates source, Coordinates destination);
    Task<IEnumerable<AddressSuggestion>> GetAddressSuggestionsAsync(string query);
    Task<Coordinates> GeocodeAsync(string address);
    Task<string> ReverseGeocodeAsync(Coordinates coordinates);
}
```

## Provider Options

| Provider | Cost | Pros | Cons |
|----------|------|------|------|
| OpenStreetMap + Nominatim | Free | No cost, decent coverage | Rate limited, less accurate |
| Google Maps | Paid | Best accuracy, features | Expensive at scale |
| Mapbox | Freemium | Good balance | Limited free tier |
| HERE Maps | Freemium | Good for routing | Less popular |

**Phase 1-3:** OpenStreetMap (free)  
**Phase 4+:** Evaluate based on scale and budget

---
*Last Updated: December 23, 2025*
