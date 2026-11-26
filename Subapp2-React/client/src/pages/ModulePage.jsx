import { useEffect, useState } from 'react';
import { Navigate, useParams } from 'react-router-dom';
import { getProgress } from '../services/progressService';

// The games for one module. The module number comes from the URL.
function ModulePage({ token }) {
  const { module } = useParams();
  const moduleNumber = Number(module);

  const [progress, setProgress] = useState(null);
  const [error, setError] = useState(null);

  // Check saved progress before allowing access to a module.
  useEffect(() => {
    if (!token) return;

    let active = true;

    setProgress(null);
    setError(null);

    async function loadProgress() {
      try {
        const data = await getProgress(token);
        if (active) setProgress(data);
      } catch {
        if (active) setError('Could not load module progress.');
      }
    }

    loadProgress();

    return () => {
      active = false;
    };
  }, [token]);

  // Guests can only access the first module.
  if (!token && moduleNumber !== 1) {
    return <Navigate to="/login" replace />;
  }

  if (token && error) {
    return <p role="alert">{error}</p>;
  }

  if (token && !progress) {
    return <p role="status">Loading module...</p>;
  }

  // Redirect users who have not unlocked this module.
  if (token && !progress.modules.some(
    (item) => item.module === moduleNumber && item.unlocked
  )) {
    return <Navigate to="/modules" replace />;
  }

  return (
    <section className="page-placeholder">
      <h1>Module {module}</h1>
      <p>The games for this module are coming soon.</p>
    </section>
  );
}

export default ModulePage;