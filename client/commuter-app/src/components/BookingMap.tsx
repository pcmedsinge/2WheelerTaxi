import { useEffect, useRef } from 'react';
import L from 'leaflet';
import 'leaflet/dist/leaflet.css';
import type { Location } from '../types';

interface BookingMapProps {
  pickup: Location | null;
  dropoff: Location | null;
  onMapClick: (location: Location) => void;
  selectingFor: 'pickup' | 'dropoff';
}

// Custom marker icons using div icons (no image imports needed)
const createIcon = (color: 'green' | 'red') => {
  return L.divIcon({
    className: 'custom-marker',
    html: `
      <div style="
        background-color: ${color === 'green' ? '#22c55e' : '#ef4444'};
        width: 24px;
        height: 24px;
        border-radius: 50%;
        border: 3px solid white;
        box-shadow: 0 2px 5px rgba(0,0,0,0.3);
      "></div>
    `,
    iconSize: [24, 24],
    iconAnchor: [12, 12],
  });
};

// Hyderabad center coordinates
const HYDERABAD_CENTER: [number, number] = [17.385, 78.4867];

export default function BookingMap({ pickup, dropoff, onMapClick, selectingFor }: BookingMapProps) {
  const mapRef = useRef<L.Map | null>(null);
  const mapContainerRef = useRef<HTMLDivElement>(null);
  const pickupMarkerRef = useRef<L.Marker | null>(null);
  const dropoffMarkerRef = useRef<L.Marker | null>(null);
  const routeLineRef = useRef<L.Polyline | null>(null);

  // Initialize map
  useEffect(() => {
    if (!mapContainerRef.current || mapRef.current) return;

    mapRef.current = L.map(mapContainerRef.current).setView(HYDERABAD_CENTER, 12);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© OpenStreetMap contributors',
    }).addTo(mapRef.current);

    // Handle map clicks
    mapRef.current.on('click', async (e: L.LeafletMouseEvent) => {
      const { lat, lng } = e.latlng;
      
      // Reverse geocode to get address
      try {
        const response = await fetch(
          `https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lng}`
        );
        const data = await response.json();
        
        const location: Location = {
          address: data.display_name?.split(',').slice(0, 3).join(', ') || `${lat.toFixed(4)}, ${lng.toFixed(4)}`,
          latitude: lat,
          longitude: lng,
        };
        
        onMapClick(location);
      } catch {
        // Fallback if reverse geocoding fails
        onMapClick({
          address: `${lat.toFixed(4)}, ${lng.toFixed(4)}`,
          latitude: lat,
          longitude: lng,
        });
      }
    });

    return () => {
      if (mapRef.current) {
        mapRef.current.remove();
        mapRef.current = null;
      }
    };
  }, []);

  // Update pickup marker
  useEffect(() => {
    if (!mapRef.current) return;

    if (pickupMarkerRef.current) {
      mapRef.current.removeLayer(pickupMarkerRef.current);
      pickupMarkerRef.current = null;
    }

    if (pickup) {
      pickupMarkerRef.current = L.marker([pickup.latitude, pickup.longitude], {
        icon: createIcon('green'),
      })
        .addTo(mapRef.current)
        .bindPopup(`<b>Pickup</b><br>${pickup.address}`);
    }
  }, [pickup]);

  // Update dropoff marker
  useEffect(() => {
    if (!mapRef.current) return;

    if (dropoffMarkerRef.current) {
      mapRef.current.removeLayer(dropoffMarkerRef.current);
      dropoffMarkerRef.current = null;
    }

    if (dropoff) {
      dropoffMarkerRef.current = L.marker([dropoff.latitude, dropoff.longitude], {
        icon: createIcon('red'),
      })
        .addTo(mapRef.current)
        .bindPopup(`<b>Dropoff</b><br>${dropoff.address}`);
    }
  }, [dropoff]);

  // Draw route line between pickup and dropoff
  useEffect(() => {
    if (!mapRef.current) return;

    if (routeLineRef.current) {
      mapRef.current.removeLayer(routeLineRef.current);
      routeLineRef.current = null;
    }

    if (pickup && dropoff) {
      routeLineRef.current = L.polyline(
        [
          [pickup.latitude, pickup.longitude],
          [dropoff.latitude, dropoff.longitude],
        ],
        {
          color: '#3b82f6',
          weight: 4,
          opacity: 0.7,
          dashArray: '10, 10',
        }
      ).addTo(mapRef.current);

      // Fit map to show both markers
      const bounds = L.latLngBounds([
        [pickup.latitude, pickup.longitude],
        [dropoff.latitude, dropoff.longitude],
      ]);
      mapRef.current.fitBounds(bounds, { padding: [50, 50] });
    }
  }, [pickup, dropoff]);

  return (
    <div className="relative">
      <div
        ref={mapContainerRef}
        style={{ width: '100%', height: '256px' }}
        className="rounded-xl overflow-hidden border border-gray-200"
      />
      
      {/* Selection indicator */}
      <div className="absolute top-2 left-2 z-[1000] bg-white px-3 py-1.5 rounded-full shadow-md text-sm">
        <span className={`inline-block w-2 h-2 rounded-full mr-2 ${
          selectingFor === 'pickup' ? 'bg-green-500' : 'bg-red-500'
        }`}></span>
        Tap to set {selectingFor}
      </div>

      {/* Legend */}
      <div className="absolute bottom-2 right-2 z-[1000] bg-white px-3 py-2 rounded-lg shadow-md text-xs">
        <div className="flex items-center gap-2 mb-1">
          <span className="w-3 h-3 rounded-full bg-green-500"></span>
          <span>Pickup</span>
        </div>
        <div className="flex items-center gap-2">
          <span className="w-3 h-3 rounded-full bg-red-500"></span>
          <span>Dropoff</span>
        </div>
      </div>
    </div>
  );
}
