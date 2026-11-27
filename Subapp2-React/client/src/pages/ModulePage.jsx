import { useParams } from 'react-router-dom';

// The games for one module. The module number comes from the URL, for example /modules/2.
function ModulePage() {
  const { module } = useParams();

  return (
    <section className="page-placeholder">
      <h1>Module {module}</h1>
      <p>The games for this module are coming soon.</p>
    </section>
  );
}

export default ModulePage;