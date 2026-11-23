import { Routes, Route } from 'react-router-dom';
import './App.css';
import HomePage from './pages/HomePage';

function App() {
  return (
    <main className="page">
      <header className="navbar">
        <a className="brand" href="/">
          <span className="brand-icon">Q</span>
          <span>QuizCraft</span>
        </a>

        <nav className="navigation">
          <a className="active" href="#home">Home</a>
          <a href="#modules">Modules</a>
          <a href="#how-it-works">How it works</a>
        </nav>
      </header>

      {/* Which page to show for each URL */}
      <Routes>
        <Route path="/" element={<HomePage />} />
      </Routes>

      <footer className="footer">
        <a className="brand" href="/">
          <span className="brand-icon">Q</span>
          <span>QuizCraft</span>
        </a>
        <p>Learn. Play. Test yourself.</p>
      </footer>
    </main>
  );
}

export default App;