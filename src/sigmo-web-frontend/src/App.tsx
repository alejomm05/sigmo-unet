import { Route, Routes } from 'react-router-dom';
import { Layout } from './components/Layout';
import { CowsPage } from './pages/CowsPage';
import { DashboardPage } from './pages/DashboardPage';
import { MilkingPage } from './pages/MilkingPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { SuppliesPage } from './pages/SuppliesPage';

export default function App() {
  return (
    <Layout>
      <Routes>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/vacas" element={<CowsPage />} />
        <Route path="/orden" element={<MilkingPage />} />
        <Route path="/insumos" element={<SuppliesPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Routes>
    </Layout>
  );
}
