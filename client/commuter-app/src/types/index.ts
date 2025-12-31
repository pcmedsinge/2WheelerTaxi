// API Response Types
export interface ApiResponse<T> {
  success: boolean;
  data: T | null;
  message: string;
  errors: ApiError[];
}

export interface ApiError {
  code: string;
  message: string;
}

// Location Types
export interface Location {
  address: string;
  latitude: number;
  longitude: number;
}

// Commuter Types
export interface Commuter {
  id: string;
  name: string;
  phone: string;
  email?: string;
  createdAt: string;
}

export interface CreateCommuterRequest {
  name: string;
  phone: string;
  email?: string;
}

// Booking Types
export interface Booking {
  id: string;
  commuterId: string;
  riderId?: string;
  riderName?: string;
  riderPhone?: string;
  pickupAddress: string;
  pickupLatitude: number;
  pickupLongitude: number;
  dropoffAddress: string;
  dropoffLatitude: number;
  dropoffLongitude: number;
  status: BookingStatus;
  distanceKm?: number;
  estimatedFare?: number;
  actualFare?: number;
  createdAt: string;
  acceptedAt?: string;
  startedAt?: string;
  completedAt?: string;
}

export type BookingStatus = 
  | 'Pending'
  | 'Accepted'
  | 'InProgress'
  | 'Completed'
  | 'Cancelled';

export interface CreateBookingRequest {
  commuterId: string;
  pickup: Location;
  dropoff: Location;
}

// Payment Types
export interface Payment {
  id: string;
  bookingId: string;
  amount: number;
  status: PaymentStatus;
  method?: PaymentMethod;
  transactionId?: string;
  paidAt?: string;
}

export type PaymentStatus = 'Pending' | 'Completed' | 'Failed' | 'Refunded';
export type PaymentMethod = 'Cash' | 'UPI' | 'Card' | 'Wallet';
