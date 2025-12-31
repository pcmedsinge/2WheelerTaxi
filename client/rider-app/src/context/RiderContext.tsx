import { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import type { Rider } from '../types';
import { riderApi } from '../api/client';

interface RiderContextType {
  rider: Rider | null;
  isLoading: boolean;
  login: (id: string) => Promise<void>;
  register: (name: string, phone: string, email?: string) => Promise<void>;
  logout: () => void;
}

const RiderContext = createContext<RiderContextType | undefined>(undefined);

const STORAGE_KEY = 'rider_id';

export function RiderProvider({ children }: { children: ReactNode }) {
  const [rider, setRider] = useState<Rider | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // Load rider from storage on mount
  useEffect(() => {
    const storedId = localStorage.getItem(STORAGE_KEY);
    if (storedId) {
      login(storedId).finally(() => setIsLoading(false));
    } else {
      setIsLoading(false);
    }
  }, []);

  const login = async (id: string) => {
    try {
      const response = await riderApi.getById(id);
      if (response.success && response.data) {
        setRider(response.data);
        localStorage.setItem(STORAGE_KEY, id);
      }
    } catch (error) {
      console.error('Failed to login:', error);
      localStorage.removeItem(STORAGE_KEY);
    }
  };

  const register = async (name: string, phone: string, email?: string) => {
    const response = await riderApi.register({ name, phone, email });
    if (response.success && response.data) {
      setRider(response.data);
      localStorage.setItem(STORAGE_KEY, response.data.id);
    } else {
      throw new Error(response.message || 'Registration failed');
    }
  };

  const logout = () => {
    setRider(null);
    localStorage.removeItem(STORAGE_KEY);
  };

  return (
    <RiderContext.Provider value={{ rider, isLoading, login, register, logout }}>
      {children}
    </RiderContext.Provider>
  );
}

export function useRider() {
  const context = useContext(RiderContext);
  if (context === undefined) {
    throw new Error('useRider must be used within a RiderProvider');
  }
  return context;
}
