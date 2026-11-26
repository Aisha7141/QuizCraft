import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import {
  createAdminItem,
  deleteAdminItem,
  getAdminItems,
  updateAdminItem,
} from '../services/adminService';
import './AdminPage.css';

const resourceConfigs = [
  {
    id: 'quizzes',
    endpoint: 'quizzes',
    label: 'Quiz questions',
    singular: 'quiz question',
    displayField: 'question',
    fields: [
      { name: 'module', label: 'Module', type: 'number', min: 1, max: 11, required: true, defaultValue: 1 },
      { name: 'question', label: 'Question', type: 'textarea', minLength: 5, maxLength: 300, required: true },
      { name: 'answer', label: 'Correct answer', type: 'text', maxLength: 200, required: true },
      { name: 'alternative1', label: 'Alternative 1', type: 'text', maxLength: 200, required: true },
      { name: 'alternative2', label: 'Alternative 2', type: 'text', maxLength: 200, required: true },
      { name: 'alternative3', label: 'Alternative 3', type: 'text', maxLength: 200, required: true },
      { name: 'tagIds', label: 'Tags', type: 'multiselect', optionSource: 'tags' },
    ],
  },
  {
    id: 'flashcards',
    endpoint: 'flashcards',
    label: 'Flashcards',
    singular: 'flashcard',
    displayField: 'question',
    fields: [
      { name: 'module', label: 'Module', type: 'number', min: 1, max: 11, required: true, defaultValue: 1 },
      { name: 'question', label: 'Question', type: 'textarea', minLength: 5, maxLength: 300, required: true },
      { name: 'answer', label: 'Answer', type: 'textarea', maxLength: 500, required: true },
    ],
  },
  {
    id: 'fillinblanks',
    endpoint: 'fillinblanks',
    label: 'Fill in the blank',
    singular: 'fill-in-the-blank question',
    displayField: 'question',
    fields: [
      { name: 'module', label: 'Module', type: 'number', min: 1, max: 11, required: true, defaultValue: 1 },
      { name: 'question', label: 'Sentence (include exactly one ____)', type: 'textarea', minLength: 5, maxLength: 300, required: true },
      { name: 'answer', label: 'Correct word', type: 'text', maxLength: 60, required: true },
      { name: 'alternative1', label: 'Alternative 1', type: 'text', maxLength: 60, required: true },
      { name: 'alternative2', label: 'Alternative 2', type: 'text', maxLength: 60, required: true },
      { name: 'alternative3', label: 'Alternative 3', type: 'text', maxLength: 60, required: true },
    ],
  },
  {
    id: 'sortmatches',
    endpoint: 'sortmatches',
    label: 'Sort and match',
    singular: 'matching pair',
    displayField: 'term',
    fields: [
      { name: 'module', label: 'Module', type: 'number', min: 1, max: 11, required: true, defaultValue: 1 },
      { name: 'term', label: 'Term', type: 'text', maxLength: 60, required: true },
      { name: 'definition', label: 'Definition', type: 'textarea', minLength: 3, maxLength: 300, required: true },
    ],
  },
  {
    id: 'materials',
    endpoint: 'materials',
    label: 'Materials',
    singular: 'material',
    displayField: 'title',
    fields: [
      { name: 'module', label: 'Module', type: 'number', min: 1, max: 13, required: true, defaultValue: 1 },
      { name: 'order', label: 'Display order', type: 'number', min: 1, max: 100, required: true, defaultValue: 1 },
      { name: 'title', label: 'Title', type: 'text', maxLength: 100, required: true },
      { name: 'type', label: 'Type', type: 'select', required: true, defaultValue: 'Lecture', options: ['Lecture', 'Demo', 'Reading', 'Info'] },
      { name: 'url', label: 'URL', type: 'url', maxLength: 500, required: true },
      { name: 'description', label: 'Description', type: 'textarea', maxLength: 300 },
    ],
  },
  {
    id: 'tags',
    endpoint: 'tags',
    label: 'Quiz tags',
    singular: 'tag',
    displayField: 'name',
    fields: [
      { name: 'name', label: 'Name', type: 'text', minLength: 2, maxLength: 30, required: true },
    ],
  },
];

function createEmptyForm(resource) {
  return Object.fromEntries(resource.fields.map((field) => [
    field.name,
    field.type === 'multiselect' ? [] : field.defaultValue ?? '',
  ]));
}

function itemToForm(resource, item) {
  const form = createEmptyForm(resource);
  for (const field of resource.fields) {
    if (field.name === 'tagIds') {
      form.tagIds = item.tags?.map((tag) => tag.id) ?? [];
    } else if (item[field.name] !== undefined && item[field.name] !== null) {
      form[field.name] = item[field.name];
    }
  }
  return form;
}

function validateForm(resource, form) {
  const errors = {};
  for (const field of resource.fields) {
    const value = form[field.name];
    if (field.required && (value === undefined || value === null || String(value).trim() === '')) {
      errors[field.name] = `${field.label} is required.`;
      continue;
    }
    if (field.type === 'number' && value !== '' && !Number.isFinite(Number(value))) {
      errors[field.name] = `${field.label} must be a number.`;
    } else if (field.type === 'number' && value !== '') {
      if (Number(value) < field.min || Number(value) > field.max) {
        errors[field.name] = `${field.label} must be between ${field.min} and ${field.max}.`;
      }
    }
    if (typeof value === 'string') {
      if (field.minLength && value.trim().length < field.minLength) {
        errors[field.name] = `${field.label} must be at least ${field.minLength} characters.`;
      }
      if (field.maxLength && value.length > field.maxLength) {
        errors[field.name] = `${field.label} must be ${field.maxLength} characters or fewer.`;
      }
    }
  }

  if (resource.id === 'quizzes' || resource.id === 'fillinblanks') {
    const answers = [form.answer, form.alternative1, form.alternative2, form.alternative3]
      .map((answer) => answer.trim().toLocaleLowerCase())
      .filter(Boolean);
    if (answers.length === 4 && new Set(answers).size !== 4) {
      errors.answer = 'The correct answer and alternatives must all be different.';
    }
  }
  if (resource.id === 'fillinblanks') {
    const blanks = form.question.match(/____/g) ?? [];
    if (blanks.length !== 1) {
      errors.question = 'The sentence must contain exactly one ____ blank.';
    }
  }
  if (resource.id === 'materials' && form.url.trim()) {
    try {
      const url = new URL(form.url);
      if (!['http:', 'https:'].includes(url.protocol)) {
        errors.url = 'Use an http or https URL.';
      }
    } catch {
      errors.url = 'Enter a valid URL.';
    }
  }

  return errors;
}

function toPayload(resource, form) {
  return Object.fromEntries(resource.fields.map((field) => {
    const value = form[field.name];
    if (field.type === 'number') return [field.name, Number(value)];
    if (field.type === 'multiselect') return [field.name, value.map(Number)];
    if (typeof value === 'string') return [field.name, value.trim()];
    return [field.name, value];
  }));
}

function AdminPage() {
  const { isAdmin, token } = useAuth();
  const [activeResource, setActiveResource] = useState(resourceConfigs[0].id);
  const resource = resourceConfigs.find((item) => item.id === activeResource);

  if (!isAdmin || !token) {
    return (
      <main className="admin-page">
        <section className="admin-access">
          <h1>Administrator access required</h1>
          <p>Sign in with an administrator account to manage QuizCraft content.</p>
          <Link to="/login">Go to login</Link>
        </section>
      </main>
    );
  }

  return (
    <main className="admin-page">
      <header className="admin-header">
        <p className="admin-eyebrow">Content management</p>
        <h1>Admin workspace</h1>
        <p>Create, update and remove the content used in the learning activities.</p>
      </header>

      <nav className="admin-resource-tabs" aria-label="Manage content">
        {resourceConfigs.map((item) => (
          <button
            type="button"
            key={item.id}
            className={activeResource === item.id ? 'is-active' : ''}
            aria-pressed={activeResource === item.id}
            onClick={() => setActiveResource(item.id)}
          >
            {item.label}
          </button>
        ))}
      </nav>

      <AdminResourcePanel key={resource.id} resource={resource} token={token} />
    </main>
  );
}

function AdminResourcePanel({ resource, token }) {
  const [reload, setReload] = useState(0);
  const [listState, setListState] = useState(null);
  const [editingItem, setEditingItem] = useState(null);
  const [form, setForm] = useState(() => createEmptyForm(resource));
  const [formErrors, setFormErrors] = useState({});
  const [formError, setFormError] = useState('');
  const [notice, setNotice] = useState('');
  const [isSaving, setIsSaving] = useState(false);
  const requestKey = `${resource.id}:${token}:${reload}`;
  const currentList = listState?.key === requestKey ? listState : null;

  useEffect(() => {
    let active = true;
    const itemsRequest = getAdminItems(resource.endpoint, token);
    const tagsRequest = resource.id === 'quizzes'
      ? getAdminItems('tags', token)
      : Promise.resolve([]);

    Promise.all([itemsRequest, tagsRequest])
      .then(([items, tags]) => {
        if (active) setListState({ key: requestKey, items, tags });
      })
      .catch((error) => {
        if (active) setListState({ key: requestKey, error: error.message });
      });

    return () => {
      active = false;
    };
  }, [requestKey, resource, token]);

  function startEditing(item) {
    setEditingItem(item);
    setForm(itemToForm(resource, item));
    setFormErrors({});
    setFormError('');
    setNotice('');
  }

  function cancelEditing() {
    setEditingItem(null);
    setForm(createEmptyForm(resource));
    setFormErrors({});
    setFormError('');
    setNotice('');
  }

  function handleFieldChange(event, field) {
    const { value, selectedOptions } = event.target;
    const nextValue = field.type === 'multiselect'
      ? Array.from(selectedOptions, (option) => Number(option.value))
      : field.type === 'number' ? value : value;
    setForm((current) => ({ ...current, [field.name]: nextValue }));
    setFormErrors((current) => ({ ...current, [field.name]: undefined }));
    setFormError('');
    setNotice('');
  }

  async function handleSubmit(event) {
    event.preventDefault();
    const validationErrors = validateForm(resource, form);
    setFormErrors(validationErrors);
    setFormError('');
    setNotice('');
    if (Object.keys(validationErrors).length > 0) return;

    setIsSaving(true);
    try {
      const payload = toPayload(resource, form);
      if (editingItem) {
        await updateAdminItem(resource.endpoint, editingItem.id, payload, token);
      } else {
        await createAdminItem(resource.endpoint, payload, token);
      }
      setNotice(`${resource.singular[0].toUpperCase()}${resource.singular.slice(1)} ${editingItem ? 'updated' : 'created'}.`);
      setEditingItem(null);
      setForm(createEmptyForm(resource));
      setFormErrors({});
      setReload((current) => current + 1);
    } catch (error) {
      const serverErrors = error.fieldErrors ?? {};
      setFormErrors(serverErrors);
      if (Object.keys(serverErrors).length === 0) setFormError(error.message);
    } finally {
      setIsSaving(false);
    }
  }

  async function handleDelete(item) {
    if (!window.confirm(`Delete this ${resource.singular}? This cannot be undone.`)) return;
    setNotice('');
    setFormError('');
    try {
      await deleteAdminItem(resource.endpoint, item.id, token);
      if (editingItem?.id === item.id) cancelEditing();
      setNotice(`${resource.singular[0].toUpperCase()}${resource.singular.slice(1)} deleted.`);
      setReload((current) => current + 1);
    } catch (error) {
      setFormError(error.message);
    }
  }

  const tags = currentList?.tags ?? [];
  const items = currentList?.items ?? [];

  return (
    <section className="admin-panel">
      <div className="admin-panel-header">
        <div>
          <h2>{resource.label}</h2>
          <p>{items.length} {items.length === 1 ? 'item' : 'items'}</p>
        </div>
        {currentList?.error && (
          <button type="button" className="admin-button admin-button-secondary" onClick={() => setReload((value) => value + 1)}>
            Retry loading
          </button>
        )}
      </div>

      {notice && <p className="admin-success" role="status">{notice}</p>}
      {formError && <p className="admin-error" role="alert">{formError}</p>}
      {currentList?.error && <p className="admin-error" role="alert">{currentList.error}</p>}

      <div className="admin-content-grid">
        <form className="admin-form" onSubmit={handleSubmit} noValidate>
          <div className="admin-form-heading">
            <h3>{editingItem ? `Edit ${resource.singular}` : `Create ${resource.singular}`}</h3>
            {editingItem && (
              <button type="button" className="admin-text-button" onClick={cancelEditing}>
                Cancel edit
              </button>
            )}
          </div>

          {resource.fields.map((field) => (
            <label className="admin-field" key={field.name} htmlFor={`${resource.id}-${field.name}`}>
              <span>{field.label}{field.required ? ' *' : ''}</span>
              {field.type === 'textarea' ? (
                <textarea
                  id={`${resource.id}-${field.name}`}
                  value={form[field.name] ?? ''}
                  onChange={(event) => handleFieldChange(event, field)}
                  minLength={field.minLength}
                  maxLength={field.maxLength}
                  required={field.required}
                  aria-invalid={Boolean(formErrors[field.name])}
                  aria-describedby={formErrors[field.name] ? `${resource.id}-${field.name}-error` : undefined}
                  rows={3}
                />
              ) : field.type === 'select' ? (
                <select
                  id={`${resource.id}-${field.name}`}
                  value={form[field.name] ?? ''}
                  onChange={(event) => handleFieldChange(event, field)}
                  required={field.required}
                  aria-invalid={Boolean(formErrors[field.name])}
                >
                  {field.options.map((option) => <option value={option} key={option}>{option}</option>)}
                </select>
              ) : field.type === 'multiselect' ? (
                <select
                  id={`${resource.id}-${field.name}`}
                  multiple
                  size={Math.min(Math.max(tags.length, 2), 5)}
                  value={form[field.name] ?? []}
                  onChange={(event) => handleFieldChange(event, field)}
                  aria-describedby={`${resource.id}-${field.name}-help`}
                >
                  {tags.map((tag) => <option value={tag.id} key={tag.id}>{tag.name}</option>)}
                </select>
              ) : (
                <input
                  id={`${resource.id}-${field.name}`}
                  type={field.type}
                  value={form[field.name] ?? ''}
                  onChange={(event) => handleFieldChange(event, field)}
                  min={field.min}
                  max={field.max}
                  minLength={field.minLength}
                  maxLength={field.maxLength}
                  required={field.required}
                  aria-invalid={Boolean(formErrors[field.name])}
                  aria-describedby={formErrors[field.name] ? `${resource.id}-${field.name}-error` : undefined}
                />
              )}
              {field.type === 'multiselect' && (
                <small id={`${resource.id}-${field.name}-help`}>Hold Ctrl or Command to select multiple tags.</small>
              )}
              {formErrors[field.name] && (
                <small className="admin-field-error" id={`${resource.id}-${field.name}-error`}>
                  {formErrors[field.name]}
                </small>
              )}
            </label>
          ))}

          <div className="admin-form-actions">
            <button type="submit" className="admin-button" disabled={isSaving}>
              {isSaving ? 'Saving…' : editingItem ? 'Save changes' : 'Create item'}
            </button>
            {editingItem && (
              <button type="button" className="admin-button admin-button-secondary" onClick={cancelEditing}>
                Cancel
              </button>
            )}
          </div>
        </form>

        <div className="admin-item-list" aria-live="polite">
          <h3>Existing {resource.label.toLowerCase()}</h3>
          {!currentList && <p className="admin-muted" role="status">Loading content…</p>}
          {currentList && !currentList.error && items.length === 0 && (
            <p className="admin-muted">No items yet. Create the first one with the form.</p>
          )}
          {items.map((item) => (
            <article className="admin-item" key={item.id}>
              <div>
                <strong>{item[resource.displayField]}</strong>
                <p>{describeItem(resource.id, item)}</p>
              </div>
              <div className="admin-item-actions">
                <button type="button" className="admin-text-button" onClick={() => startEditing(item)}>
                  Edit
                </button>
                <button type="button" className="admin-text-button is-danger" onClick={() => handleDelete(item)}>
                  Delete
                </button>
              </div>
            </article>
          ))}
        </div>
      </div>
    </section>
  );
}

function describeItem(resource, item) {
  if (resource === 'tags') return `${item.quizCount} linked quiz questions`;
  if (resource === 'quizzes') {
    const tagNames = item.tags?.map((tag) => tag.name).join(', ');
    return `Module ${item.module}${tagNames ? ` · ${tagNames}` : ''}`;
  }
  if (resource === 'materials') return `Module ${item.module} · ${item.type} · Order ${item.order}`;
  if (resource === 'sortmatches') return `Module ${item.module} · ${item.definition}`;
  return `Module ${item.module} · ${item.answer ?? item.correctAnswer ?? ''}`;
}

export default AdminPage;
