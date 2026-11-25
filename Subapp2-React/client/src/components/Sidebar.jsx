import { Link, NavLink } from 'react-router-dom';

// The dark menu on the left side of every page.
// onClose comes from Layout and hides the sidebar.
function Sidebar({ onClose, onNavigate }) {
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
      </nav>

      <NavLink to="/login" className="sidebar-login" onClick={onNavigate}>
        Log in
      </NavLink>
    </aside>
  );
}

export default Sidebar;