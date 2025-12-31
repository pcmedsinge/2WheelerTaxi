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

// Rider Types
export interface Rider {
  id: string;
  name: string;
  phone: string;
  email?: string;
  approvalStatus: ApprovalStatus;
  rejectionReason?: string;
  createdAt: string;
}

export type ApprovalStatus = 'Pending' | 'Approved' | 'Rejected';

export interface CreateRiderRequest {
  name: string;
  phone: string;
  email?: string;
}

// Booking Types
export interface Booking {
  id: string;
  commuterId: string;
  commuterName?: string;
  commuterPhone?: string;
  riderId?: string;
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

export interface UpdateBookingStatusRequest {
  newStatus: BookingStatus;
}
