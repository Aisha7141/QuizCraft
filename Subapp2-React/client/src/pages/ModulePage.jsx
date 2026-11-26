import { Navigate, useParams } from 'react-router-dom';

// The games for one module. The module number comes from the URL.
function ModulePage({ token }) {
  const { module } = useParams();

  // Guests can only access the first module.
  if (!token && Number(module) !== 1) {
    return <Navigate to="/login" replace />;
  }

  return (
    <section className="page-placeholder">
      <h1>Module {module}</h1>
      <p>The games for this module are coming soon.</p>
    </section>
  );
}

export default ModulePage;