import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { CommuterProvider, useCommuter } from './context/CommuterContext';
import RegisterPage from './pages/RegisterPage';
import HomePage from './pages/HomePage';
import BookingPage from './pages/BookingPage';

function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { commuter, isLoading } = useCommuter();
  
  if (isLoading) {
    return (
      <div className="min-h-screen bg-gray-100 flex items-center justify-center">
        <div className="text-center">
          <div className="w-12 h-12 border-4 border-green-500 border-t-transparent rounded-full animate-spin mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    );
  }
  
  if (!commuter) {
    return <Navigate to="/register" replace />;
  }
  
  return <>{children}</>;
}

function AppRoutes() {
  const { commuter } = useCommuter();
  
  return (
    <Routes>
      <Route 
        path="/register" 
        element={commuter ? <Navigate to="/" replace /> : <RegisterPage />} 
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
      <CommuterProvider>
        <AppRoutes />
      </CommuterProvider>
    </BrowserRouter>
  );
}
