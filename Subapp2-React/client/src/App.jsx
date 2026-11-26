import { Routes, Route } from 'react-router-dom';
import Layout from './components/Layout';
import ModuleProgress from './components/ModuleProgress';
import HomePage from './pages/HomePage';
import ModulesPage from './pages/ModulesPage';
import ModulePlayPage from './pages/ModulePlayPage';
import MaterialsPage from './pages/MaterialsPage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import AdminPage from './pages/AdminPage';
import NotFoundPage from './pages/NotFoundPage';
import { useAuth } from './context/AuthContext';

function App() {
  const { token } = useAuth();

  return (
    <Layout>
      {/* Which page to show for each URL */}
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/modules" element={<ModulesPage token={token} />} />
        <Route path="/modules/:module/:activity" element={<ModulePlayPage />} />
        <Route path="/modules/:module" element={<ModulePage token={token} />} />
        <Route path="/materials" element={<MaterialsPage />} />
        <Route path="/progress" element={<ModuleProgress token={token} />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/admin" element={<AdminPage />} />
        {/* Any other URL */}
        <Route path="*" element={<NotFoundPage />} />
      </Routes>
    </Layout>
  );
}

export default App;
