import { useState } from 'react';
import Sidebar from './Sidebar';
import './Layout.css';

// Phones and small windows: the sidebar covers the page instead of sitting next to it
const isSmallScreen = () => window.innerWidth <= 900;

// Wraps each page with the sidebar.
// children = the page that is shown, for example HomePage or MaterialsPage.
function Layout({ children }) {
  // Open on big screens, closed on small screens when the page loads
  const [sidebarOpen, setSidebarOpen] = useState(() => !isSmallScreen());

  // On small screens, close the sidebar after a link is clicked
  function handleNavigate() {
    if (isSmallScreen()) {
      setSidebarOpen(false);
    }
  }

  return (
    <div className={`layout ${sidebarOpen ? '' : 'layout-closed'}`}>
      {sidebarOpen ? (
        <>
          <Sidebar onClose={() => setSidebarOpen(false)} onNavigate={handleNavigate} />
          {/* Dark background behind the sidebar. Only visible on small screens */}
          <div className="sidebar-backdrop" onClick={() => setSidebarOpen(false)} />
        </>
      ) : (
        <header className="topbar">
          <button
            type="button"
            className="sidebar-open-btn"
            onClick={() => setSidebarOpen(true)}
            aria-label="Open menu"
          >
            <span className="material-symbols-outlined" aria-hidden="true">menu</span>
          </button>
          {/* Logo next to the hamburger menu. Only shown on small screens */}
          <span className="topbar-brand">
            <img src="/quizcraft-logo-small.png" alt="" className="brand-logo" />
            <span>Quiz<span className="brand-accent">Craft</span></span>
          </span>
        </header>
      )}

      <main className="layout-main">{children}</main>
    </div>
  );
}

export default Layout;