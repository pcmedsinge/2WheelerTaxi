import { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import type { Commuter } from '../types';
import { commuterApi } from '../api/client';

interface CommuterContextType {
  commuter: Commuter | null;
  isLoading: boolean;
  login: (id: string) => Promise<void>;
  register: (name: string, phone: string, email?: string) => Promise<void>;
  logout: () => void;
}

const CommuterContext = createContext<CommuterContextType | undefined>(undefined);

const STORAGE_KEY = 'commuter_id';

export function CommuterProvider({ children }: { children: ReactNode }) {
  const [commuter, setCommuter] = useState<Commuter | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // Load commuter from storage on mount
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
      const response = await commuterApi.getById(id);
      if (response.success && response.data) {
        setCommuter(response.data);
        localStorage.setItem(STORAGE_KEY, id);
      }
    } catch (error) {
      console.error('Failed to login:', error);
      localStorage.removeItem(STORAGE_KEY);
    }
  };

  const register = async (name: string, phone: string, email?: string) => {
    const response = await commuterApi.register({ name, phone, email });
    if (response.success && response.data) {
      setCommuter(response.data);
      localStorage.setItem(STORAGE_KEY, response.data.id);
    } else {
      throw new Error(response.message || 'Registration failed');
    }
  };

  const logout = () => {
    setCommuter(null);
    localStorage.removeItem(STORAGE_KEY);
  };

  return (
    <CommuterContext.Provider value={{ commuter, isLoading, login, register, logout }}>
      {children}
    </CommuterContext.Provider>
  );
}

export function useCommuter() {
  const context = useContext(CommuterContext);
  if (context === undefined) {
    throw new Error('useCommuter must be used within a CommuterProvider');
  }
  return context;
}
