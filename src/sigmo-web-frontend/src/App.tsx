import { Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import { ThemeProvider } from './context/ThemeContext';
import LoginPage from './pages/LoginPage';
import AdminDashboardPage from './pages/AdminDashboardPage';
import { DashboardPage } from './pages/DashboardPage';
import { CowsPage } from './pages/CowsPage';
import { MilkingPage } from './pages/MilkingPage';
import { SuppliesPage } from './pages/SuppliesPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { Layout } from './components/Layout';

function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { isAuthenticated } = useAuth();
  return isAuthenticated ? <>{children}</> : <Navigate to="/login" replace />;
}

export default function App() {
  return (
    <ThemeProvider>
      <AuthProvider>
        <Routes>
          <Route path="/login" element={<LoginPage />} />

          <Route
            path="/dashboard"
            element={
              <ProtectedRoute>
                <AdminDashboardPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/"
            element={
              <ProtectedRoute>
                <Layout>
                  <DashboardPage />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/vacas"
            element={
              <ProtectedRoute>
                <Layout>
                  <CowsPage />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/orden"
            element={
              <ProtectedRoute>
                <Layout>
                  <MilkingPage />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/insumos"
            element={
              <ProtectedRoute>
                <Layout>
                  <SuppliesPage />
                </Layout>
              </ProtectedRoute>
            }
          />

          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </AuthProvider>
    </ThemeProvider>
  );
}
