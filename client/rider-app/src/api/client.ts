import axios from 'axios';
import type { ApiResponse, Rider, CreateRiderRequest, Booking, UpdateBookingStatusRequest } from '../types';

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Rider API
export const riderApi = {
  register: async (data: CreateRiderRequest): Promise<ApiResponse<Rider>> => {
    const response = await api.post<ApiResponse<Rider>>('/riders', data);
    return response.data;
  },

  getById: async (id: string): Promise<ApiResponse<Rider>> => {
    const response = await api.get<ApiResponse<Rider>>(`/riders/${id}`);
    return response.data;
  },
};

// Booking API
export const bookingApi = {
  getById: async (id: string): Promise<ApiResponse<Booking>> => {
    const response = await api.get<ApiResponse<Booking>>(`/bookings/${id}`);
    return response.data;
  },

  getActiveForRider: async (riderId: string): Promise<ApiResponse<Booking>> => {
    const response = await api.get<ApiResponse<Booking>>(`/bookings/rider/${riderId}/active`);
    return response.data;
  },

  updateStatus: async (id: string, data: UpdateBookingStatusRequest): Promise<ApiResponse<Booking>> => {
    const response = await api.patch<ApiResponse<Booking>>(`/bookings/${id}/status`, data);
    return response.data;
  },
};

export default api;
