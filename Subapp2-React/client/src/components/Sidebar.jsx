import { Link, NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

// The dark menu on the left side of every page.
// onClose and onNavigate come from Layout.
function Sidebar({ onClose, onNavigate }) {
  const { isLoggedIn, isAdmin, user, logout } = useAuth();
  const navigate = useNavigate();

  function handleLogout() {
    logout();
    onNavigate();
    navigate('/');
  }

  return (
    <aside className="sidebar">
      <div className="sidebar-top">
        <Link to="/" className="sidebar-brand">
          <img src="/quizcraft-logo-small.png" alt="" className="brand-logo" />
          <span>Quiz<span className="brand-accent">Craft</span></span>
        </Link>

        <button
          type="button"
          className="sidebar-close-btn"
          onClick={onClose}
          aria-label="Close menu"
        >
          <span className="material-symbols-outlined" aria-hidden="true">chevron_left</span>
        </button>
      </div>

      <nav className="sidebar-nav" aria-label="Main menu" onClick={onNavigate}>
        <NavLink to="/" end className="sidebar-link">
          <span className="material-symbols-outlined" aria-hidden="true">home</span>
          <span>Home</span>
        </NavLink>

        <NavLink to="/modules" className="sidebar-link">
          <span className="material-symbols-outlined" aria-hidden="true">folder</span>
          <span>All modules</span>
        </NavLink>

        <NavLink to="/materials" className="sidebar-link">
          <span className="material-symbols-outlined" aria-hidden="true">menu_book</span>
          <span>Materials</span>
        </NavLink>

        <NavLink to="/progress" className="sidebar-link">
          <span className="material-symbols-outlined" aria-hidden="true">bar_chart</span>
          <span>My progress</span>
        </NavLink>

        {/* Only admins see the admin page */}
        {isAdmin && (
          <NavLink to="/admin" className="sidebar-link">
            <span className="material-symbols-outlined" aria-hidden="true">admin_panel_settings</span>
            <span>Admin</span>
          </NavLink>
        )}
      </nav>

      {/* Logged in: name + Log out. Guest: Log in */}
      {isLoggedIn ? (
        <div className="sidebar-user">
          <span className="sidebar-user-name">
            <span className="material-symbols-outlined" aria-hidden="true">
              {isAdmin ? 'shield_person' : 'school'}
            </span>
            <span>
              {user.userName}
              <small className="sidebar-user-role">{isAdmin ? 'Admin' : 'Student'}</small>
            </span>
          </span>
          <button type="button" className="sidebar-login" onClick={handleLogout}>
            Log out
          </button>
        </div>
      ) : (
        <NavLink to="/login" className="sidebar-login" onClick={onNavigate}>
          Log in
        </NavLink>
      )}
    </aside>
  );
}

export default Sidebar;