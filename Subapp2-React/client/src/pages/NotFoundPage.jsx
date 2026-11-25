import { Link } from 'react-router-dom';

// Shown when the URL does not match any page
function NotFoundPage() {
  return (
    <section className="page-placeholder">
      <h1>Page not found</h1>
      <p>This page does not exist.</p>
      <Link className="page-placeholder-link" to="/">Back to home</Link>
    </section>
  );
}

export default NotFoundPage;