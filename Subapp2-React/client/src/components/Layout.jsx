import { useState } from 'react';
import Sidebar from './Sidebar';
import './Layout.css';

// Wraps each page with the sidebar.
// children = the page that is shown, for example HomePage or MaterialsPage.
function Layout({ children }) {
  // true = the sidebar is shown, false = it is hidden. The user can switch.
  const [sidebarOpen, setSidebarOpen] = useState(true);

  return (
    <div className={`layout ${sidebarOpen ? '' : 'layout-closed'}`}>
      {sidebarOpen ? (
        <Sidebar onClose={() => setSidebarOpen(false)} />
      ) : (
        <button
          type="button"
          className="sidebar-open-btn"
          onClick={() => setSidebarOpen(true)}
          aria-label="Open menu"
        >
          <span className="material-symbols-outlined" aria-hidden="true">menu</span>
        </button>
      )}

      <main className="layout-main">{children}</main>
    </div>
  );
}

export default Layout;