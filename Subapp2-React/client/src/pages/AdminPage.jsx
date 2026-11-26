import { useEffect, useState } from 'react';
import { useAuth } from '../context/AuthContext';
import {
  createMaterial,
  deleteMaterial,
  getMaterials,
  updateMaterial,
} from '../services/materialsService';
import './AdminPage.css';

const materialTypes = ['Lecture', 'Demo', 'Reading', 'Info'];
const emptyMaterial = {
  module: '1',
  order: '1',
  title: '',
  type: 'Lecture',
  url: '',
  description: '',
};

function AdminPage() {
  const { token, isAdmin } = useAuth();
  const [materials, setMaterials] = useState([]);
  const [form, setForm] = useState(emptyMaterial);
  const [editingId, setEditingId] = useState(null);
  const [loading, setLoading] = useState(isAdmin);
  const [saving, setSaving] = useState(false);
  const [deletingId, setDeletingId] = useState(null);
  const [refreshKey, setRefreshKey] = useState(0);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  useEffect(() => {
    let active = true;

    async function loadMaterials() {
      setLoading(true);
      setError('');

      try {
        const data = await getMaterials();
        if (active) setMaterials(data);
      } catch (requestError) {
        if (active) setError(requestError.message);
      } finally {
        if (active) setLoading(false);
      }
    }

    if (isAdmin) loadMaterials();

    return () => {
      active = false;
    };
  }, [isAdmin, refreshKey]);

  function updateField(event) {
    const { name, value } = event.target;
    setForm((current) => ({ ...current, [name]: value }));
  }

  function resetForm() {
    setForm(emptyMaterial);
    setEditingId(null);
  }

  function startEditing(material) {
    setForm({
      module: String(material.module),
      order: String(material.order),
      title: material.title,
      type: material.type,
      url: material.url,
      description: material.description ?? '',
    });
    setEditingId(material.id);
    setError('');
    setSuccess('');
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setSaving(true);
    setError('');
    setSuccess('');

    const payload = {
      module: Number(form.module),
      order: Number(form.order),
      title: form.title.trim(),
      type: form.type,
      url: form.url.trim(),
      description: form.description.trim() || null,
    };

    try {
      if (editingId === null) {
        await createMaterial(payload, token);
        setSuccess('Material created successfully.');
      } else {
        await updateMaterial(editingId, payload, token);
        setSuccess('Material updated successfully.');
      }
      resetForm();
      setRefreshKey((key) => key + 1);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  async function handleDelete(material) {
    if (!window.confirm(`Delete "${material.title}"? This cannot be undone.`)) return;

    setDeletingId(material.id);
    setError('');
    setSuccess('');

    try {
      await deleteMaterial(material.id, token);
      if (editingId === material.id) resetForm();
      setSuccess(`"${material.title}" was deleted.`);
      setRefreshKey((key) => key + 1);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setDeletingId(null);
    }
  }

  if (!isAdmin) {
    return (
      <section className="admin-page">
        <div className="admin-access-card" role="status">
          <span className="material-symbols-outlined" aria-hidden="true">admin_panel_settings</span>
          <h1>Administrator access required</h1>
          <p>Sign in with an administrator account to manage learning materials.</p>
        </div>
      </section>
    );
  }

  return (
    <section className="admin-page">
      <header className="admin-header">
        <div>
          <p className="admin-eyebrow">Content management</p>
          <h1>Manage materials</h1>
          <p>Create, update and remove learning resources.</p>
        </div>
        <span className="material-symbols-outlined admin-header-icon" aria-hidden="true">
          edit_note
        </span>
      </header>

      {error && <p className="admin-alert admin-alert-error" role="alert">{error}</p>}
      {success && <p className="admin-alert admin-alert-success" role="status">{success}</p>}

      <section className="admin-panel">
        <div className="admin-panel-heading">
          <h2>{editingId === null ? 'Add a material' : 'Edit material'}</h2>
          {editingId !== null && (
            <button type="button" className="admin-cancel" onClick={resetForm}>
              Cancel editing
            </button>
          )}
        </div>

        <form className="admin-form" onSubmit={handleSubmit}>
          <label>
            Title
            <input
              name="title"
              value={form.title}
              onChange={updateField}
              maxLength={100}
              required
            />
          </label>

          <div className="admin-form-row">
            <label>
              Module
              <select name="module" value={form.module} onChange={updateField} required>
                {Array.from({ length: 11 }, (_, index) => index + 1).map((number) => (
                  <option key={number} value={number}>Module {number}</option>
                ))}
              </select>
            </label>
            <label>
              Order
              <input
                type="number"
                name="order"
                min="1"
                max="100"
                value={form.order}
                onChange={updateField}
                required
              />
            </label>
            <label>
              Type
              <select name="type" value={form.type} onChange={updateField} required>
                {materialTypes.map((materialType) => (
                  <option key={materialType} value={materialType}>{materialType}</option>
                ))}
              </select>
            </label>
          </div>

          <label>
            Resource URL
            <input
              type="url"
              name="url"
              value={form.url}
              onChange={updateField}
              maxLength={500}
              placeholder="https://"
              required
            />
          </label>

          <label>
            Description <span className="admin-optional">(optional)</span>
            <textarea
              name="description"
              value={form.description}
              onChange={updateField}
              maxLength={300}
              rows={3}
            />
          </label>

          <button className="admin-submit" type="submit" disabled={saving}>
            <span className="material-symbols-outlined" aria-hidden="true">
              {saving ? 'hourglass_top' : editingId === null ? 'add' : 'save'}
            </span>
            {saving ? 'Saving...' : editingId === null ? 'Create material' : 'Save changes'}
          </button>
        </form>
      </section>

      <section className="admin-materials-section">
        <div className="admin-list-heading">
          <div>
            <h2>Existing materials</h2>
            <p>{materials.length} {materials.length === 1 ? 'resource' : 'resources'}</p>
          </div>
          <button
            type="button"
            className="admin-refresh"
            onClick={() => setRefreshKey((key) => key + 1)}
            disabled={loading}
          >
            <span className="material-symbols-outlined" aria-hidden="true">refresh</span>
            Refresh
          </button>
        </div>

        {loading && <p className="admin-list-state" role="status">Loading materials...</p>}
        {!loading && !error && materials.length === 0 && (
          <p className="admin-list-state">No materials yet. Add the first resource above.</p>
        )}

        {!loading && materials.length > 0 && (
          <div className="admin-material-list">
            {materials.map((material) => (
              <article className="admin-material-item" key={material.id}>
                <div className="admin-material-details">
                  <div className="admin-material-meta">
                    <span>Module {material.module}</span>
                    <span>{material.type}</span>
                    <span>Order {material.order}</span>
                  </div>
                  <h3>{material.title}</h3>
                  {material.description && <p>{material.description}</p>}
                  <a href={material.url} target="_blank" rel="noreferrer">
                    {material.url}
                  </a>
                </div>
                <div className="admin-material-actions">
                  <button type="button" onClick={() => startEditing(material)}>
                    <span className="material-symbols-outlined" aria-hidden="true">edit</span>
                    Edit
                  </button>
                  <button
                    type="button"
                    className="admin-delete"
                    onClick={() => handleDelete(material)}
                    disabled={deletingId === material.id}
                  >
                    <span className="material-symbols-outlined" aria-hidden="true">delete</span>
                    {deletingId === material.id ? 'Deleting...' : 'Delete'}
                  </button>
                </div>
              </article>
            ))}
          </div>
        )}
      </section>
    </section>
  );
}

export default AdminPage;
