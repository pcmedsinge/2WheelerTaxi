import axios from 'axios';
import type { ApiResponse, Commuter, CreateCommuterRequest, Booking, CreateBookingRequest, Payment } from '../types';

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Commuter API
export const commuterApi = {
  register: async (data: CreateCommuterRequest): Promise<ApiResponse<Commuter>> => {
    const response = await api.post<ApiResponse<Commuter>>('/commuters', data);
    return response.data;
  },

  getById: async (id: string): Promise<ApiResponse<Commuter>> => {
    const response = await api.get<ApiResponse<Commuter>>(`/commuters/${id}`);
    return response.data;
  },
};

// Booking API
export const bookingApi = {
  create: async (data: CreateBookingRequest): Promise<ApiResponse<Booking>> => {
    const response = await api.post<ApiResponse<Booking>>('/bookings', data);
    return response.data;
  },

  getById: async (id: string): Promise<ApiResponse<Booking>> => {
    const response = await api.get<ApiResponse<Booking>>(`/bookings/${id}`);
    return response.data;
  },

  getActiveForCommuter: async (commuterId: string): Promise<ApiResponse<Booking>> => {
    const response = await api.get<ApiResponse<Booking>>(`/bookings/commuter/${commuterId}/active`);
    return response.data;
  },
};

// Payment API
export const paymentApi = {
  getByBookingId: async (bookingId: string): Promise<ApiResponse<Payment>> => {
    const response = await api.get<ApiResponse<Payment>>(`/payments/booking/${bookingId}`);
    return response.data;
  },
};

export default api;
