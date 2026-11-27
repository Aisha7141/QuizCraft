import { useEffect, useState } from 'react';
import { getMaterials } from '../services/materialsService';
import './MaterialsPage.css';

const materialTypes = ['Lecture', 'Demo', 'Reading', 'Info'];
const initialFilters = { module: '', search: '', type: '' };

function MaterialsPage() {
  const [draft, setDraft] = useState(initialFilters);
  const [filters, setFilters] = useState(initialFilters);
  const [refresh, setRefresh] = useState(0);
  const [result, setResult] = useState(null);
  const requestKey = `${filters.module}|${filters.search}|${filters.type}|${refresh}`;
  const currentResult = result?.key === requestKey ? result : null;

  useEffect(() => {
    let active = true;
    getMaterials(filters)
      .then((materials) => {
        if (active) setResult({ key: requestKey, materials });
      })
      .catch((error) => {
        if (active) setResult({ key: requestKey, error: error.message });
      });

    return () => {
      active = false;
    };
  }, [filters, requestKey]);

  function handleFilterChange(event) {
    const { name, value } = event.target;
    setDraft((current) => ({ ...current, [name]: value }));
  }

  function handleSubmit(event) {
    event.preventDefault();
    setFilters({ ...draft });
  }

  function handleClearFilters() {
    setDraft(initialFilters);
    setFilters(initialFilters);
  }

  const isLoading = currentResult === null;
  const materials = currentResult?.materials ?? [];

  return (
    <main className="materials-page">
      <header className="materials-header">
        <div className="materials-header-copy">
          <p className="materials-eyebrow">Study before you play</p>
          <h1>Course materials</h1>
          <p>Find lecture notes, demonstrations, readings and other course resources.</p>
        </div>
        <span className="material-symbols-outlined materials-header-icon" aria-hidden="true">
          menu_book
        </span>
      </header>

      <form className="materials-filters" onSubmit={handleSubmit}>
        <label className="materials-search-field">
          <span>Search</span>
          <input
            type="search"
            name="search"
            value={draft.search}
            onChange={handleFilterChange}
            maxLength={100}
            placeholder="Search title or description"
          />
        </label>

        <label className="materials-filter-field">
          <span>Module</span>
          <select name="module" value={draft.module} onChange={handleFilterChange}>
            <option value="">All modules</option>
            {Array.from({ length: 13 }, (_, index) => index + 1).map((module) => (
              <option value={module} key={module}>Module {module}</option>
            ))}
          </select>
        </label>

        <label className="materials-filter-field">
          <span>Type</span>
          <select name="type" value={draft.type} onChange={handleFilterChange}>
            <option value="">All types</option>
            {materialTypes.map((type) => <option value={type} key={type}>{type}</option>)}
          </select>
        </label>

        <div className="materials-filter-actions">
          <button type="submit" className="materials-apply-button">Apply filters</button>
          <button type="button" className="materials-clear-button" onClick={handleClearFilters}>
            Clear filters
          </button>
        </div>
      </form>

      <section className="materials-results" aria-live="polite">
        {isLoading && <p className="materials-status" role="status">Loading materials…</p>}
        {currentResult?.error && (
          <div className="materials-status materials-error" role="alert">
            <p>{currentResult.error}</p>
            <button type="button" onClick={() => setRefresh((value) => value + 1)}>
              Try again
            </button>
          </div>
        )}
        {currentResult && !currentResult.error && materials.length === 0 && (
          <div className="materials-empty">
            <h2>No materials found</h2>
            <p>Try a different module, material type or search phrase.</p>
          </div>
        )}
        {currentResult && !currentResult.error && materials.length > 0 && (
          <>
            <p className="materials-result-count">
              {materials.length} {materials.length === 1 ? 'resource' : 'resources'}
            </p>
            <div className="materials-grid">
              {materials.map((material) => (
                <article
                  className={`material-card material-card-${material.type.toLowerCase()}`}
                  key={material.id}
                >
                  <div className="material-card-meta">
                    <span className="material-module-badge">Module {material.module}</span>
                    <span className="material-type-badge">{material.type}</span>
                  </div>
                  <h2>{material.title}</h2>
                  {material.description && <p>{material.description}</p>}
                  <a href={material.url} target="_blank" rel="noopener noreferrer">
                    Open resource <span aria-hidden="true">↗</span>
                  </a>
                </article>
              ))}
            </div>
          </>
        )}
      </section>
    </main>
  );
}

export default MaterialsPage;
