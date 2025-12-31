import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { RiderProvider, useRider } from './context/RiderContext';
import RegisterPage from './pages/RegisterPage';
import HomePage from './pages/HomePage';
import BookingPage from './pages/BookingPage';

function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { rider, isLoading } = useRider();
  
  if (isLoading) {
    return (
      <div className="min-h-screen bg-gray-100 flex items-center justify-center">
        <div className="text-center">
          <div className="w-12 h-12 border-4 border-blue-500 border-t-transparent rounded-full animate-spin mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    );
  }
  
  if (!rider) {
    return <Navigate to="/register" replace />;
  }
  
  return <>{children}</>;
}

function AppRoutes() {
  const { rider } = useRider();
  
  return (
    <Routes>
      <Route 
        path="/register" 
        element={rider ? <Navigate to="/" replace /> : <RegisterPage />} 
      />
      <Route 
        path="/" 
        element={
          <ProtectedRoute>
            <HomePage />
          </ProtectedRoute>
        } 
      />
      <Route 
        path="/booking/:id" 
        element={
          <ProtectedRoute>
            <BookingPage />
          </ProtectedRoute>
        } 
      />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <RiderProvider>
        <AppRoutes />
      </RiderProvider>
    </BrowserRouter>
  );
}
