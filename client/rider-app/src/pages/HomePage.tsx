import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { useRider } from '../context/RiderContext';
import { bookingApi } from '../api/client';
import type { Booking } from '../types';

export default function HomePage() {
  const navigate = useNavigate();
  const { rider, logout } = useRider();
  const [isOnline, setIsOnline] = useState(false);
  const [currentBooking, setCurrentBooking] = useState<Booking | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  // Poll for active booking when online
  useEffect(() => {
    if (!rider || !isOnline) return;

    const fetchActiveBooking = async () => {
      try {
        const response = await bookingApi.getActiveForRider(rider.id);
        if (response.success && response.data) {
          setCurrentBooking(response.data);
        }
      } catch {
        // No active booking
      }
    };

    fetchActiveBooking();
    const interval = setInterval(fetchActiveBooking, 5000);
    return () => clearInterval(interval);
  }, [rider, isOnline]);

  // Navigate to booking details if there's an active booking
  useEffect(() => {
    if (currentBooking) {
      navigate(`/booking/${currentBooking.id}`);
    }
  }, [currentBooking, navigate]);

  const handleToggleOnline = () => {
    setIsOnline(!isOnline);
  };

  // Show pending approval status
  if (rider?.approvalStatus === 'Pending') {
    return (
      <div className="min-h-screen bg-gray-100">
        <header className="bg-yellow-500 text-white p-4 shadow-md">
          <div className="flex justify-between items-center">
            <h1 className="text-xl font-bold">🛵 2Wheeler Rider</h1>
            <button onClick={logout} className="text-sm bg-yellow-600 px-3 py-1 rounded-lg">
              Logout
            </button>
          </div>
        </header>
        <main className="p-4 flex items-center justify-center min-h-[80vh]">
          <div className="bg-white rounded-2xl shadow-lg p-8 text-center max-w-sm">
            <span className="text-6xl mb-4 block">⏳</span>
            <h2 className="text-2xl font-bold text-gray-800 mb-2">Approval Pending</h2>
            <p className="text-gray-600">
              Your registration is being reviewed. You'll be able to accept rides once approved by admin.
            </p>
          </div>
        </main>
      </div>
    );
  }

  // Show rejected status
  if (rider?.approvalStatus === 'Rejected') {
    return (
      <div className="min-h-screen bg-gray-100">
        <header className="bg-red-500 text-white p-4 shadow-md">
          <div className="flex justify-between items-center">
            <h1 className="text-xl font-bold">🛵 2Wheeler Rider</h1>
            <button onClick={logout} className="text-sm bg-red-600 px-3 py-1 rounded-lg">
              Logout
            </button>
          </div>
        </header>
        <main className="p-4 flex items-center justify-center min-h-[80vh]">
          <div className="bg-white rounded-2xl shadow-lg p-8 text-center max-w-sm">
            <span className="text-6xl mb-4 block">❌</span>
            <h2 className="text-2xl font-bold text-gray-800 mb-2">Registration Rejected</h2>
            <p className="text-gray-600 mb-4">
              Unfortunately, your registration was not approved.
            </p>
            {rider.rejectionReason && (
              <p className="text-sm text-red-600 bg-red-50 p-3 rounded-lg">
                Reason: {rider.rejectionReason}
              </p>
            )}
          </div>
        </main>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-100">
      {/* Header */}
      <header className={`${isOnline ? 'bg-green-500' : 'bg-blue-500'} text-white p-4 shadow-md transition-colors`}>
        <div className="flex justify-between items-center">
          <h1 className="text-xl font-bold">🛵 2Wheeler Rider</h1>
          <div className="flex items-center gap-3">
            <span className="text-sm">{rider?.name}</span>
            <button
              onClick={logout}
              className={`text-sm ${isOnline ? 'bg-green-600' : 'bg-blue-600'} px-3 py-1 rounded-lg`}
            >
              Logout
            </button>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="p-4 max-w-lg mx-auto">
        {/* Status Card */}
        <div className="bg-white rounded-2xl shadow-lg p-6 mb-4 text-center">
          <div className="mb-6">
            <span className={`text-6xl ${isOnline ? 'animate-pulse' : ''}`}>
              {isOnline ? '🟢' : '🔴'}
            </span>
            <h2 className="text-2xl font-bold mt-4 text-gray-800">
              {isOnline ? 'You are Online' : 'You are Offline'}
            </h2>
            <p className="text-gray-600 mt-2">
              {isOnline 
                ? 'Waiting for ride requests...' 
                : 'Go online to start accepting rides'}
            </p>
          </div>

          {/* Toggle Button */}
          <button
            onClick={handleToggleOnline}
            disabled={isLoading}
            className={`w-full py-4 font-bold rounded-xl transition text-lg ${
              isOnline
                ? 'bg-red-500 hover:bg-red-600 text-white'
                : 'bg-green-500 hover:bg-green-600 text-white'
            }`}
          >
            {isOnline ? '🔴 Go Offline' : '🟢 Go Online'}
          </button>
        </div>

        {/* Today's Stats (placeholder) */}
        <div className="bg-white rounded-2xl shadow-lg p-6 mb-4">
          <h3 className="text-lg font-bold text-gray-800 mb-4">Today's Stats</h3>
          <div className="grid grid-cols-3 gap-4 text-center">
            <div>
              <p className="text-2xl font-bold text-blue-500">0</p>
              <p className="text-sm text-gray-500">Rides</p>
            </div>
            <div>
              <p className="text-2xl font-bold text-green-500">₹0</p>
              <p className="text-sm text-gray-500">Earnings</p>
            </div>
            <div>
              <p className="text-2xl font-bold text-purple-500">0 km</p>
              <p className="text-sm text-gray-500">Distance</p>
            </div>
          </div>
        </div>

        {/* Info */}
        <div className="text-center text-sm text-gray-500">
          <p>📍 Phase 1: Auto-assignment (no real-time matching yet)</p>
          <p className="mt-1">Booking requests will appear automatically</p>
        </div>
      </main>
    </div>
  );
}
