import { Link, NavLink } from 'react-router-dom';

// The dark menu on the left side of every page
function Sidebar() {
  return (
    <aside className="sidebar">
      <Link to="/" className="sidebar-brand">
        <span className="sidebar-logo">Q</span>
        <span>QuizCraft</span>
      </Link>

      <nav className="sidebar-nav" aria-label="Main menu">
        <NavLink to="/" end className="sidebar-link">
          <span className="material-symbols-outlined" aria-hidden="true">home</span>
          <span>Home</span>
        </NavLink>

        <NavLink to="/materials" className="sidebar-link">
          <span className="material-symbols-outlined" aria-hidden="true">menu_book</span>
          <span>Materials</span>
        </NavLink>
      </nav>
    </aside>
  );
}

export default Sidebar;