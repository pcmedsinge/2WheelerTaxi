import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { bookingApi } from '../api/client';
import type { Booking, BookingStatus } from '../types';

const STATUS_CONFIG: Record<string, { label: string; color: string; icon: string; nextAction?: string; nextStatus?: BookingStatus }> = {
  Pending: { label: 'New Request', color: 'bg-yellow-500', icon: '🔔', nextAction: 'Accept Ride', nextStatus: 'Accepted' },
  Accepted: { label: 'Heading to Pickup', color: 'bg-blue-500', icon: '🛵', nextAction: 'Start Ride', nextStatus: 'InProgress' },
  InProgress: { label: 'Ride in Progress', color: 'bg-green-500', icon: '🚀', nextAction: 'Complete Ride', nextStatus: 'Completed' },
  Completed: { label: 'Ride Completed', color: 'bg-green-600', icon: '✅' },
  Cancelled: { label: 'Ride Cancelled', color: 'bg-red-500', icon: '❌' },
};

export default function BookingPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [booking, setBooking] = useState<Booking | null>(null);
  const [isUpdating, setIsUpdating] = useState(false);
  const [error, setError] = useState('');

  // Fetch booking details
  useEffect(() => {
    if (!id) return;

    const fetchBooking = async () => {
      try {
        const response = await bookingApi.getById(id);
        if (response.success && response.data) {
          setBooking(response.data);
        }
      } catch {
        setError('Failed to fetch booking details');
      }
    };

    fetchBooking();
    const interval = setInterval(fetchBooking, 5000);
    return () => clearInterval(interval);
  }, [id]);

  const handleUpdateStatus = async (newStatus: BookingStatus) => {
    if (!id) return;
    
    setIsUpdating(true);
    setError('');
    
    try {
      const response = await bookingApi.updateStatus(id, { newStatus });
      if (response.success && response.data) {
        setBooking(response.data);
        
        if (newStatus === 'Completed') {
          // Stay on page to show completion
        }
      } else {
        setError(response.message || 'Failed to update status');
      }
    } catch {
      setError('Failed to update booking status');
    } finally {
      setIsUpdating(false);
    }
  };

  const handleCancel = async () => {
    if (!id || !confirm('Are you sure you want to cancel this ride?')) return;
    await handleUpdateStatus('Cancelled');
  };

  if (error && !booking) {
    return (
      <div className="min-h-screen bg-gray-100 flex items-center justify-center p-4">
        <div className="bg-white rounded-2xl shadow-lg p-6 text-center max-w-sm">
          <p className="text-red-500 mb-4">{error}</p>
          <button onClick={() => navigate('/')} className="px-6 py-2 bg-blue-500 text-white rounded-lg">
            Go Home
          </button>
        </div>
      </div>
    );
  }

  if (!booking) {
    return (
      <div className="min-h-screen bg-gray-100 flex items-center justify-center">
        <div className="text-center">
          <div className="w-12 h-12 border-4 border-blue-500 border-t-transparent rounded-full animate-spin mx-auto mb-4"></div>
          <p className="text-gray-600">Loading booking...</p>
        </div>
      </div>
    );
  }

  const statusConfig = STATUS_CONFIG[booking.status] || STATUS_CONFIG.Pending;

  return (
    <div className="min-h-screen bg-gray-100">
      {/* Status Header */}
      <header className={`${statusConfig.color} text-white p-6`}>
        <button onClick={() => navigate('/')} className="mb-4 text-white/80 hover:text-white">
          ← Back to Home
        </button>
        <div className="text-center">
          <span className="text-4xl mb-2 block">{statusConfig.icon}</span>
          <h1 className="text-2xl font-bold">{statusConfig.label}</h1>
        </div>
      </header>

      {/* Main Content */}
      <main className="p-4 max-w-lg mx-auto -mt-4">
        {error && (
          <div className="bg-red-50 text-red-600 p-3 rounded-lg mb-4 text-sm">
            {error}
          </div>
        )}

        {/* Commuter Info */}
        <div className="bg-white rounded-2xl shadow-lg p-4 mb-4">
          <h3 className="text-sm font-medium text-gray-500 mb-3">Commuter</h3>
          <div className="flex items-center gap-4">
            <div className="w-14 h-14 bg-blue-100 rounded-full flex items-center justify-center text-2xl">
              🧑
            </div>
            <div className="flex-1">
              <p className="font-bold text-lg">{booking.commuterName || 'Commuter'}</p>
              <p className="text-gray-500">{booking.commuterPhone || 'Phone not available'}</p>
            </div>
            {booking.commuterPhone && (
              <a
                href={`tel:${booking.commuterPhone}`}
                className="w-12 h-12 bg-blue-500 rounded-full flex items-center justify-center text-white text-xl"
              >
                📞
              </a>
            )}
          </div>
        </div>

        {/* Ride Details */}
        <div className="bg-white rounded-2xl shadow-lg p-4 mb-4">
          <h3 className="text-sm font-medium text-gray-500 mb-3">Ride Details</h3>
          
          {/* Pickup */}
          <div className="flex gap-3 mb-3">
            <div className="flex flex-col items-center">
              <span className="w-3 h-3 bg-green-500 rounded-full"></span>
              <div className="w-0.5 h-8 bg-gray-300"></div>
            </div>
            <div>
              <p className="text-xs text-gray-500">Pickup</p>
              <p className="font-medium">{booking.pickupAddress}</p>
            </div>
          </div>
          
          {/* Dropoff */}
          <div className="flex gap-3">
            <span className="w-3 h-3 bg-red-500 rounded-full"></span>
            <div>
              <p className="text-xs text-gray-500">Dropoff</p>
              <p className="font-medium">{booking.dropoffAddress}</p>
            </div>
          </div>
        </div>

        {/* Fare Details */}
        <div className="bg-white rounded-2xl shadow-lg p-4 mb-4">
          <h3 className="text-sm font-medium text-gray-500 mb-3">Fare Details</h3>
          <div className="space-y-2">
            {booking.distanceKm && (
              <div className="flex justify-between">
                <span className="text-gray-600">Distance</span>
                <span className="font-medium">{booking.distanceKm.toFixed(2)} km</span>
              </div>
            )}
            {booking.estimatedFare && (
              <div className="flex justify-between">
                <span className="text-gray-600">Estimated Fare</span>
                <span className="font-bold text-lg text-green-600">₹{booking.estimatedFare.toFixed(2)}</span>
              </div>
            )}
            {booking.actualFare && booking.status === 'Completed' && (
              <div className="flex justify-between text-green-600 pt-2 border-t">
                <span>Your Earnings</span>
                <span className="font-bold text-xl">₹{booking.actualFare.toFixed(2)}</span>
              </div>
            )}
          </div>
        </div>

        {/* Action Buttons */}
        {statusConfig.nextAction && statusConfig.nextStatus && (
          <div className="space-y-3">
            <button
              onClick={() => handleUpdateStatus(statusConfig.nextStatus!)}
              disabled={isUpdating}
              className="w-full py-4 bg-green-500 text-white font-bold rounded-xl hover:bg-green-600 transition disabled:bg-green-300 text-lg"
            >
              {isUpdating ? 'Updating...' : statusConfig.nextAction}
            </button>
            
            {booking.status !== 'Completed' && booking.status !== 'Cancelled' && (
              <button
                onClick={handleCancel}
                disabled={isUpdating}
                className="w-full py-3 bg-red-100 text-red-600 font-medium rounded-xl hover:bg-red-200 transition"
              >
                Cancel Ride
              </button>
            )}
          </div>
        )}

        {/* Completed/Cancelled - Back to Home */}
        {(booking.status === 'Completed' || booking.status === 'Cancelled') && (
          <button
            onClick={() => navigate('/')}
            className="w-full py-4 bg-blue-500 text-white font-bold rounded-xl hover:bg-blue-600 transition text-lg"
          >
            Back to Home
          </button>
        )}
      </main>
    </div>
  );
}
