import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import './LoginPage.css';
import './RegisterPage.css';

const initialForm = {
  userName: '',
  email: '',
  password: '',
  confirmPassword: '',
};

function validate(form) {
  const errors = {};
  const userName = form.userName.trim();

  if (!userName) {
    errors.userName = 'Username is required.';
  } else if (userName.length < 3 || userName.length > 30) {
    errors.userName = 'Username must be between 3 and 30 characters.';
  } else if (!/^[a-zA-Z0-9_.-]+$/.test(userName)) {
    errors.userName = 'Use only letters, numbers, underscores, dots or hyphens.';
  }

  if (!form.email.trim()) {
    errors.email = 'Email is required.';
  } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email.trim())) {
    errors.email = 'Enter a valid email address.';
  } else if (form.email.trim().length > 100) {
    errors.email = 'Email must be 100 characters or fewer.';
  }

  if (!form.password) {
    errors.password = 'Password is required.';
  } else if (form.password.length < 6 || form.password.length > 100) {
    errors.password = 'Password must be between 6 and 100 characters.';
  } else if (!/(?=.*[a-z])(?=.*\d)/.test(form.password)) {
    errors.password = 'Password must contain at least one lowercase letter and one number.';
  }

  if (!form.confirmPassword) {
    errors.confirmPassword = 'Please confirm your password.';
  } else if (form.confirmPassword !== form.password) {
    errors.confirmPassword = 'The passwords do not match.';
  }

  return errors;
}

function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [form, setForm] = useState(initialForm);
  const [errors, setErrors] = useState({});
  const [formError, setFormError] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  function handleChange(event) {
    const { name, value } = event.target;
    setForm((current) => ({ ...current, [name]: value }));
    setErrors((current) => ({ ...current, [name]: undefined }));
    setFormError('');
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setFormError('');

    const validationErrors = validate(form);
    setErrors(validationErrors);
    if (Object.keys(validationErrors).length > 0) return;

    setIsSubmitting(true);
    try {
      await register(
        form.userName.trim(),
        form.email.trim(),
        form.password,
        form.confirmPassword,
      );
      navigate(location.state?.from ?? '/');
    } catch (error) {
      const serverErrors = {};
      for (const [field, messages] of Object.entries(error.fieldErrors ?? {})) {
        const matchingField = Object.keys(initialForm).find(
          (candidate) => candidate.toLowerCase() === field.toLowerCase(),
        );
        if (matchingField) serverErrors[matchingField] = messages[0];
      }
      setErrors((current) => ({ ...current, ...serverErrors }));
      if (Object.keys(serverErrors).length === 0) setFormError(error.message);
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="login-wrapper">
      <span className="login-bubble bubble-1" aria-hidden="true">⭐</span>
      <span className="login-bubble bubble-2" aria-hidden="true">🏆</span>
      <span className="login-bubble bubble-3" aria-hidden="true">🎯</span>
      <span className="login-bubble bubble-4" aria-hidden="true">🚀</span>

      <section className="login-card register-card" aria-labelledby="register-title">
        <header className="login-card-header">
          <div className="login-avatar" aria-hidden="true">🎮</div>
          <h1 className="login-title" id="register-title">Create your account</h1>
          <p className="login-subtitle">Join QuizCraft and start your quest</p>
        </header>

        <form className="login-body register-body" onSubmit={handleSubmit} noValidate>
          {formError && <div className="login-alert" role="alert">{formError}</div>}

          <label className="login-label" htmlFor="register-userName">Username</label>
          <div className={`login-input ${errors.userName ? 'login-input-error' : ''}`}>
            <span aria-hidden="true">👤</span>
            <input
              id="register-userName"
              name="userName"
              type="text"
              value={form.userName}
              onChange={handleChange}
              placeholder="Choose a username"
              autoComplete="username"
              aria-invalid={Boolean(errors.userName)}
              aria-describedby={errors.userName ? 'register-userName-error' : undefined}
            />
          </div>
          {errors.userName && <p className="login-field-error" id="register-userName-error">{errors.userName}</p>}

          <label className="login-label" htmlFor="register-email">Email</label>
          <div className={`login-input ${errors.email ? 'login-input-error' : ''}`}>
            <span aria-hidden="true">✉️</span>
            <input
              id="register-email"
              name="email"
              type="email"
              value={form.email}
              onChange={handleChange}
              placeholder="you@example.com"
              autoComplete="email"
              aria-invalid={Boolean(errors.email)}
              aria-describedby={errors.email ? 'register-email-error' : undefined}
            />
          </div>
          {errors.email && <p className="login-field-error" id="register-email-error">{errors.email}</p>}

          <label className="login-label" htmlFor="register-password">Password</label>
          <div className={`login-input ${errors.password ? 'login-input-error' : ''}`}>
            <span aria-hidden="true">🔒</span>
            <input
              id="register-password"
              name="password"
              type="password"
              value={form.password}
              onChange={handleChange}
              placeholder="At least 6 characters"
              autoComplete="new-password"
              aria-invalid={Boolean(errors.password)}
              aria-describedby={errors.password ? 'register-password-error' : undefined}
            />
          </div>
          {errors.password && <p className="login-field-error" id="register-password-error">{errors.password}</p>}

          <label className="login-label" htmlFor="register-confirmPassword">Confirm password</label>
          <div className={`login-input ${errors.confirmPassword ? 'login-input-error' : ''}`}>
            <span aria-hidden="true">🔒</span>
            <input
              id="register-confirmPassword"
              name="confirmPassword"
              type="password"
              value={form.confirmPassword}
              onChange={handleChange}
              placeholder="Enter your password again"
              autoComplete="new-password"
              aria-invalid={Boolean(errors.confirmPassword)}
              aria-describedby={errors.confirmPassword ? 'register-confirmPassword-error' : undefined}
            />
          </div>
          {errors.confirmPassword && <p className="login-field-error" id="register-confirmPassword-error">{errors.confirmPassword}</p>}

          <button type="submit" className="login-submit" disabled={isSubmitting}>
            {isSubmitting ? 'Creating account...' : 'Create account ✨'}
          </button>

          <p className="login-footer">
            Already registered? <Link className="login-link" to="/login">Log in</Link>
          </p>
        </form>
      </section>
    </div>
  );
}

export default RegisterPage;
