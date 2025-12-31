import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { bookingApi, paymentApi } from '../api/client';
import type { Booking, Payment } from '../types';

const STATUS_CONFIG: Record<string, { label: string; color: string; icon: string }> = {
  Pending: { label: 'Finding Rider...', color: 'bg-yellow-500', icon: '🔍' },
  Accepted: { label: 'Rider on the way!', color: 'bg-blue-500', icon: '🛵' },
  InProgress: { label: 'Ride in progress', color: 'bg-green-500', icon: '🚀' },
  Completed: { label: 'Ride completed', color: 'bg-green-600', icon: '✅' },
  Cancelled: { label: 'Ride cancelled', color: 'bg-red-500', icon: '❌' },
};

export default function BookingPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [booking, setBooking] = useState<Booking | null>(null);
  const [payment, setPayment] = useState<Payment | null>(null);
  const [error, setError] = useState('');

  // Poll for booking updates
  useEffect(() => {
    if (!id) return;

    const fetchBooking = async () => {
      try {
        const response = await bookingApi.getById(id);
        if (response.success && response.data) {
          setBooking(response.data);
          
          // Fetch payment if ride is completed
          if (response.data.status === 'Completed') {
            const paymentResponse = await paymentApi.getByBookingId(id);
            if (paymentResponse.success && paymentResponse.data) {
              setPayment(paymentResponse.data);
            }
          }
        }
      } catch (err) {
        setError('Failed to fetch booking details');
      }
    };

    fetchBooking();
    
    // Poll every 3 seconds if ride is not completed/cancelled
    const interval = setInterval(() => {
      if (booking?.status !== 'Completed' && booking?.status !== 'Cancelled') {
        fetchBooking();
      }
    }, 3000);

    return () => clearInterval(interval);
  }, [id, booking?.status]);

  if (error) {
    return (
      <div className="min-h-screen bg-gray-100 flex items-center justify-center p-4">
        <div className="bg-white rounded-2xl shadow-lg p-6 text-center max-w-sm">
          <p className="text-red-500 mb-4">{error}</p>
          <button
            onClick={() => navigate('/')}
            className="px-6 py-2 bg-green-500 text-white rounded-lg"
          >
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
          <div className="w-12 h-12 border-4 border-green-500 border-t-transparent rounded-full animate-spin mx-auto mb-4"></div>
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
          {booking.status === 'Pending' && (
            <p className="text-sm mt-2 text-white/80">Please wait while we find a rider near you...</p>
          )}
        </div>
      </header>

      {/* Main Content */}
      <main className="p-4 max-w-lg mx-auto -mt-4">
        {/* Rider Info (if assigned) */}
        {booking.riderId && (
          <div className="bg-white rounded-2xl shadow-lg p-4 mb-4">
            <h3 className="text-sm font-medium text-gray-500 mb-3">Your Rider</h3>
            <div className="flex items-center gap-4">
              <div className="w-14 h-14 bg-green-100 rounded-full flex items-center justify-center text-2xl">
                🧑
              </div>
              <div className="flex-1">
                <p className="font-bold text-lg">{booking.riderName || 'Rider'}</p>
                <p className="text-gray-500">{booking.riderPhone || 'Phone not available'}</p>
              </div>
              <a
                href={`tel:${booking.riderPhone}`}
                className="w-12 h-12 bg-green-500 rounded-full flex items-center justify-center text-white text-xl"
              >
                📞
              </a>
            </div>
          </div>
        )}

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
            {booking.estimatedFare && booking.status !== 'Completed' && (
              <div className="flex justify-between">
                <span className="text-gray-600">Estimated Fare</span>
                <span className="font-bold text-lg">₹{booking.estimatedFare.toFixed(2)}</span>
              </div>
            )}
            {booking.actualFare && booking.status === 'Completed' && (
              <div className="flex justify-between text-green-600">
                <span>Final Fare</span>
                <span className="font-bold text-xl">₹{booking.actualFare.toFixed(2)}</span>
              </div>
            )}
          </div>
        </div>

        {/* Payment Info (if completed) */}
        {payment && (
          <div className="bg-white rounded-2xl shadow-lg p-4 mb-4">
            <h3 className="text-sm font-medium text-gray-500 mb-3">Payment</h3>
            <div className="text-center">
              <span className="text-3xl mb-2 block">💵</span>
              <p className="text-gray-600">Pay <span className="font-bold text-2xl text-green-600">₹{payment.amount}</span></p>
              <p className="text-sm text-gray-500 mt-1">
                Method: {payment.method || 'Cash'} • Status: {payment.status}
              </p>
            </div>
          </div>
        )}

        {/* Back to Home Button (if completed) */}
        {(booking.status === 'Completed' || booking.status === 'Cancelled') && (
          <button
            onClick={() => navigate('/')}
            className="w-full py-4 bg-green-500 text-white font-bold rounded-xl hover:bg-green-600 transition text-lg"
          >
            Book Another Ride
          </button>
        )}
      </main>
    </div>
  );
}
