import { useEffect, useState } from 'react';
import { getMaterials } from '../services/materialsService';
import './MaterialsPage.css';

const materialTypes = ['Lecture', 'Demo', 'Reading', 'Info'];

function MaterialsPage() {
  const [materials, setMaterials] = useState([]);
  const [search, setSearch] = useState('');
  const [module, setModule] = useState('');
  const [type, setType] = useState('');
  const [refreshKey, setRefreshKey] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;

    async function loadMaterials() {
      setLoading(true);
      setError('');

      try {
        const data = await getMaterials({ search, module, type });
        if (active) setMaterials(data);
      } catch (requestError) {
        if (active) setError(requestError.message);
      } finally {
        if (active) setLoading(false);
      }
    }

    loadMaterials();

    return () => {
      active = false;
    };
  }, [search, module, type, refreshKey]);

  function clearFilters() {
    setSearch('');
    setModule('');
    setType('');
  }

  return (
    <section className="materials-page">
      <header className="materials-header">
        <div>
          <p className="materials-eyebrow">Keep learning</p>
          <h1>Learning materials</h1>
          <p className="materials-intro">
            Browse lectures, demos, readings and other helpful resources.
          </p>
        </div>
        <div className="materials-header-icon" aria-hidden="true">
          <span className="material-symbols-outlined">auto_stories</span>
        </div>
      </header>

      <div className="materials-filters" aria-label="Filter learning materials">
        <label className="materials-search">
          <span className="material-symbols-outlined" aria-hidden="true">search</span>
          <span className="visually-hidden">Search materials</span>
          <input
            type="search"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search by title or description"
          />
        </label>

        <label className="materials-filter-field">
          <span>Module</span>
          <select value={module} onChange={(event) => setModule(event.target.value)}>
            <option value="">All modules</option>
            {Array.from({ length: 11 }, (_, index) => index + 1).map((number) => (
              <option key={number} value={number}>Module {number}</option>
            ))}
          </select>
        </label>

        <label className="materials-filter-field">
          <span>Type</span>
          <select value={type} onChange={(event) => setType(event.target.value)}>
            <option value="">All types</option>
            {materialTypes.map((materialType) => (
              <option key={materialType} value={materialType}>{materialType}</option>
            ))}
          </select>
        </label>

        <button className="materials-clear" type="button" onClick={clearFilters}>
          Clear filters
        </button>
      </div>

      {loading && (
        <p className="materials-state" role="status">Loading learning materials...</p>
      )}

      {!loading && error && (
        <div className="materials-state materials-state-error" role="alert">
          <span>{error}</span>
          <button type="button" onClick={() => setRefreshKey((key) => key + 1)}>
            Try again
          </button>
        </div>
      )}

      {!loading && !error && materials.length === 0 && (
        <div className="materials-state materials-empty">
          <span className="material-symbols-outlined" aria-hidden="true">search_off</span>
          <h2>No materials found</h2>
          <p>Try another search or clear the selected filters.</p>
          <button type="button" onClick={clearFilters}>Clear filters</button>
        </div>
      )}

      {!loading && !error && materials.length > 0 && (
        <>
          <p className="materials-result-count" role="status">
            {materials.length} {materials.length === 1 ? 'resource' : 'resources'}
          </p>
          <div className="materials-grid">
            {materials.map((material) => (
              <article className="materials-card" key={material.id}>
                <div className="materials-card-top">
                  <span className="materials-module-badge">Module {material.module}</span>
                  <span className={`materials-type materials-type-${material.type.toLowerCase()}`}>
                    {material.type}
                  </span>
                </div>
                <h2>{material.title}</h2>
                {material.description && <p>{material.description}</p>}
                <a
                  className="materials-open-link"
                  href={material.url}
                  target="_blank"
                  rel="noreferrer"
                >
                  Open resource
                  <span className="material-symbols-outlined" aria-hidden="true">open_in_new</span>
                </a>
              </article>
            ))}
          </div>
        </>
      )}
    </section>
  );
}

export default MaterialsPage;
