import { useState, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { useCommuter } from '../context/CommuterContext';
import { bookingApi } from '../api/client';
import LocationSearch from '../components/LocationSearch';
import BookingMap from '../components/BookingMap';
import type { Location } from '../types';

// Calculate distance using Haversine formula (same as backend)
function calculateDistance(lat1: number, lon1: number, lat2: number, lon2: number): number {
  const R = 6371; // Earth's radius in km
  const dLat = (lat2 - lat1) * Math.PI / 180;
  const dLon = (lon2 - lon1) * Math.PI / 180;
  const a =
    Math.sin(dLat / 2) * Math.sin(dLat / 2) +
    Math.cos(lat1 * Math.PI / 180) * Math.cos(lat2 * Math.PI / 180) *
    Math.sin(dLon / 2) * Math.sin(dLon / 2);
  const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
  return R * c;
}

// Pricing constants (matching backend)
const BASE_FARE = 20;
const RATE_PER_KM = 6;

export default function HomePage() {
  const navigate = useNavigate();
  const { commuter, logout } = useCommuter();
  const [pickup, setPickup] = useState<Location | null>(null);
  const [dropoff, setDropoff] = useState<Location | null>(null);
  const [selectingFor, setSelectingFor] = useState<'pickup' | 'dropoff'>('pickup');
  const [isBooking, setIsBooking] = useState(false);
  const [error, setError] = useState('');

  // Calculate distance and fare
  const { distance, estimatedFare } = useMemo(() => {
    if (!pickup || !dropoff) {
      return { distance: null, estimatedFare: null };
    }
    const dist = calculateDistance(
      pickup.latitude, pickup.longitude,
      dropoff.latitude, dropoff.longitude
    );
    const fare = BASE_FARE + (dist * RATE_PER_KM);
    return { distance: dist, estimatedFare: fare };
  }, [pickup, dropoff]);

  const handleMapClick = (location: Location) => {
    if (selectingFor === 'pickup') {
      setPickup(location);
      setSelectingFor('dropoff'); // Auto-switch to dropoff after setting pickup
    } else {
      setDropoff(location);
    }
  };

  const handleBookRide = async () => {
    if (!commuter || !pickup || !dropoff) return;
    
    setError('');
    setIsBooking(true);
    
    try {
      const response = await bookingApi.create({
        commuterId: commuter.id,
        pickup,
        dropoff,
      });
      
      if (response.success && response.data) {
        navigate(`/booking/${response.data.id}`);
      } else {
        setError(response.message || 'Failed to create booking');
      }
    } catch (err) {
      setError('Failed to create booking. Please try again.');
    } finally {
      setIsBooking(false);
    }
  };

  const canBook = pickup && dropoff && !isBooking;

  return (
    <div className="min-h-screen bg-gray-100">
      {/* Header */}
      <header className="bg-green-500 text-white p-4 shadow-md">
        <div className="flex justify-between items-center">
          <h1 className="text-xl font-bold">🛵 2Wheeler</h1>
          <div className="flex items-center gap-3">
            <span className="text-sm">{commuter?.name}</span>
            <button
              onClick={logout}
              className="text-sm bg-green-600 px-3 py-1 rounded-lg hover:bg-green-700 transition"
            >
              Logout
            </button>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="p-4 max-w-lg mx-auto">
        {/* Greeting */}
        <div className="mb-4">
          <h2 className="text-2xl font-bold text-gray-800">Hello, {commuter?.name?.split(' ')[0]}! 👋</h2>
          <p className="text-gray-600">Where would you like to go?</p>
        </div>

        {/* Booking Card */}
        <div className="bg-white rounded-2xl shadow-lg p-4 mb-4">
          {error && (
            <div className="mb-4 p-3 bg-red-50 text-red-600 rounded-lg text-sm">
              {error}
            </div>
          )}

          {/* Location Inputs */}
          <div className="space-y-3 mb-4">
            {/* Pickup */}
            <div 
              onClick={() => setSelectingFor('pickup')}
              className={`cursor-pointer ${selectingFor === 'pickup' ? 'ring-2 ring-green-500 rounded-lg' : ''}`}
            >
              <LocationSearch
                placeholder="Search pickup location..."
                value={pickup}
                onChange={(loc) => {
                  setPickup(loc);
                  setSelectingFor('dropoff');
                }}
                icon="pickup"
              />
            </div>

            {/* Dotted connector */}
            <div className="flex items-center gap-2 pl-1">
              <div className="w-0.5 h-4 bg-gray-300"></div>
            </div>

            {/* Dropoff */}
            <div 
              onClick={() => setSelectingFor('dropoff')}
              className={`cursor-pointer ${selectingFor === 'dropoff' ? 'ring-2 ring-red-500 rounded-lg' : ''}`}
            >
              <LocationSearch
                placeholder="Search dropoff location..."
                value={dropoff}
                onChange={setDropoff}
                icon="dropoff"
              />
            </div>
          </div>

          {/* Map */}
          <div className="mb-4">
            <BookingMap
              pickup={pickup}
              dropoff={dropoff}
              onMapClick={handleMapClick}
              selectingFor={selectingFor}
            />
          </div>

          {/* Fare Estimate */}
          {distance && estimatedFare && (
            <div className="bg-gray-50 rounded-lg p-4 mb-4">
              <div className="flex justify-between items-center mb-2">
                <span className="text-gray-600">Distance</span>
                <span className="font-medium">{distance.toFixed(2)} km</span>
              </div>
              <div className="flex justify-between items-center">
                <span className="text-gray-600">Estimated Fare</span>
                <span className="text-xl font-bold text-green-600">₹{estimatedFare.toFixed(2)}</span>
              </div>
              <p className="text-xs text-gray-500 mt-2">Base: ₹{BASE_FARE} + ₹{RATE_PER_KM}/km</p>
            </div>
          )}

          {/* Instructions when locations not set */}
          {(!pickup || !dropoff) && (
            <div className="bg-blue-50 rounded-lg p-4 mb-4 text-center">
              <p className="text-sm text-blue-600">
                {!pickup 
                  ? '👆 Search or tap on map to set pickup location' 
                  : '👆 Now set your dropoff location'}
              </p>
            </div>
          )}

          {/* Book Button */}
          <button
            onClick={handleBookRide}
            disabled={!canBook}
            className={`w-full py-4 font-bold rounded-xl transition text-lg ${
              canBook
                ? 'bg-green-500 text-white hover:bg-green-600'
                : 'bg-gray-300 text-gray-500 cursor-not-allowed'
            }`}
          >
            {isBooking ? 'Finding Rider...' : '🛵 Book Ride'}
          </button>
        </div>

        {/* Quick Tips */}
        <div className="text-center text-xs text-gray-500">
          <p>💡 Tip: Search for locations or tap directly on the map</p>
        </div>
      </main>
    </div>
  );
}
