import { Routes, Route } from 'react-router-dom';
import Layout from './components/Layout';
import ModuleProgress from './components/ModuleProgress';
import HomePage from './pages/HomePage';

function App() {
  return (
    <Layout>
      {/* Which page to show for each URL */}
      <Routes>
        <Route path="/" element={<HomePage />} />
        {/* No login yet, so no token. Will be passed in when login is added. */}
        <Route path="/progress" element={<ModuleProgress token={null} />} />
      </Routes>
    </Layout>
  );
}

export default App;