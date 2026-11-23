import Sidebar from './Sidebar';
import './Layout.css';

// Wraps each page with the sidebar.
// children = the page that is shown, for example HomePage or MaterialsPage.
function Layout({ children }) {
  return (
    <div className="layout">
      <Sidebar />
      <main className="layout-main">{children}</main>
    </div>
  );
}

export default Layout;