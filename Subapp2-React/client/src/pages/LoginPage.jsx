import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import './LoginPage.css';

// Log in with username (or email) and password. Same look as the login page in Subapp1.
function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  // What the user types in the form
  const [userName, setUserName] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);

  // Messages and state for the form
  const [errors, setErrors] = useState({});
  const [loginError, setLoginError] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  // Client-side validation: the same rules as LoginDto on the server
  function validate() {
    const newErrors = {};
    if (!userName.trim()) {
      newErrors.userName = 'Username is required.';
    }
    if (!password) {
      newErrors.password = 'Password is required.';
    }
    return newErrors;
  }

  async function handleSubmit(event) {
    event.preventDefault(); // stop the browser from reloading the page
    setLoginError('');

    const newErrors = validate();
    setErrors(newErrors);
    if (Object.keys(newErrors).length > 0) {
      return;
    }

    setIsSubmitting(true);
    try {
      await login(userName.trim(), password);
      // Back to the page the user came from, or to the home page
      navigate(location.state?.from ?? '/');
    } catch (error) {
      setLoginError(error.message);
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="login-wrapper">
      {/* Floating decorations, same as Subapp1 */}
      <span className="login-bubble bubble-1" aria-hidden="true">⭐</span>
      <span className="login-bubble bubble-2" aria-hidden="true">🏆</span>
      <span className="login-bubble bubble-3" aria-hidden="true">🎯</span>
      <span className="login-bubble bubble-4" aria-hidden="true">🚀</span>

      <section className="login-card">
        <header className="login-card-header">
          <div className="login-avatar" aria-hidden="true">🎮</div>
          <h1 className="login-title">Welcome back, player!</h1>
          <p className="login-subtitle">Log in to continue your quest</p>
        </header>

        <form className="login-body" onSubmit={handleSubmit} noValidate>
          {loginError && (
            <div className="login-alert" role="alert">
              {loginError}
            </div>
          )}

          <label className="login-label" htmlFor="userName">Username</label>
          <div className={`login-input ${errors.userName ? 'login-input-error' : ''}`}>
            <span aria-hidden="true">👤</span>
            <input
              id="userName"
              type="text"
              value={userName}
              onChange={(e) => setUserName(e.target.value)}
              placeholder="Your username"
              autoComplete="username"
            />
          </div>
          {errors.userName && <p className="login-field-error">{errors.userName}</p>}

          <label className="login-label" htmlFor="password">Password</label>
          <div className={`login-input ${errors.password ? 'login-input-error' : ''}`}>
            <span aria-hidden="true">🔒</span>
            <input
              id="password"
              type={showPassword ? 'text' : 'password'}
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="Your secret password"
              autoComplete="current-password"
            />
            <button
              type="button"
              className="login-toggle"
              onClick={() => setShowPassword(!showPassword)}
              aria-label={showPassword ? 'Hide password' : 'Show password'}
            >
              {showPassword ? '🙈' : '👁️'}
            </button>
          </div>
          {errors.password && <p className="login-field-error">{errors.password}</p>}

          <button type="submit" className="login-submit" disabled={isSubmitting}>
            {isSubmitting ? 'Logging in...' : 'Start playing ▶'}
          </button>

          <p className="login-footer">
            New here? <Link className="login-link" to="/register">Create an account ✨</Link>
          </p>
        </form>
      </section>
    </div>
  );
}

export default LoginPage;