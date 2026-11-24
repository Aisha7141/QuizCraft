import ModuleProgress from '../components/ModuleProgress';
import { Link } from 'react-router-dom';
import './HomePage.css';

// The modules on the home page (same names as in Materials and Subapp1)
const modules = [
    {
        number: 1,
        title: 'Introduction',
        description: 'Project structure and your first MVC app.',
    },
    {
        number: 2,
        title: 'Model-View-Controller',
        description: 'Controllers, views and routing.',
    },
    {
        number: 3,
        title: 'MVC continued',
        description: 'More on controllers, views and models.',
    },
];
// The four steps in "How it works" (same icons and colours as Subapp1)
const steps = [
    {
        number: 1,
        icon: 'menu_book',
        color: 'purple',
        title: 'Choose a module',
        description: 'Each module covers part of the course.',
    },
    {
        number: 2,
        icon: 'local_library',
        color: 'pink',
        title: 'Read the material',
        description: 'Lectures, demos and readings for each module.',
    },
    {
        number: 3,
        icon: 'sports_esports',
        color: 'teal',
        title: 'Play the games',
        description: 'Quiz, flashcards, fill in the blank and sort & match.',
    },
    {
        number: 4,
        icon: 'emoji_events',
        color: 'yellow',
        title: 'See your score',
        description: 'Get feedback and find out what to practice more.',
    },
];

function HomePage() {
    // No login yet, so there is no token. Will be set when login is added.
    const token = null;

    // Guests have no token. Same rule as Subapp1: guests can only open Module 1.
    const isLoggedIn = token !== null;

    return (
        <>
            {/* Hero: the first thing the user sees (same design as Subapp1) */}
            <section className="home-hero">
                <div className="home-hero-content">
                    <span className="home-chip">Gamification for ITPE3200</span>

                    <h1 className="home-hero-title">
                        Learn. Play. <span className="home-highlight">Test yourself.</span>
                    </h1>

                    <p className="home-hero-text">
                        Each module is a new level with quizzes, flashcards and mini-games.
                        Answer correctly and see how much you know.
                    </p>

                    <div className="home-hero-actions">
                        <Link className="home-btn home-btn-primary" to="/modules/1">
                            ▶ Start Module 1
                        </Link>
                        <Link className="home-btn home-btn-outline" to="/materials">
                            <span className="material-symbols-outlined" aria-hidden="true">menu_book</span>
                            Read materials
                        </Link>
                    </div>
                </div>

                <img
                    className="home-hero-image"
                    src="/hero-road-to-knowledge.svg"
                    alt="Person walking up a staircase of books"
                />
            </section>

            {/* Modules: guests can only open Module 1, the rest needs login */}
            <section className="home-section">
                <div className="home-section-head">
                    <div>
                        <h2 className="home-section-title">Choose a module</h2>
                        <p className="home-section-subtitle">Each module covers part of the course.</p>
                    </div>
                    <Link className="home-section-link" to="/modules">
                        See all modules →
                    </Link>
                </div>

                <div className="home-module-grid">
                    {modules.map((module) => {
                        const open = isLoggedIn || module.number === 1;

                        return (
                            <article
                                key={module.number}
                                className={`home-module-card ${open ? '' : 'home-module-card-locked'}`}
                            >
                                <div className="home-module-head">
                                    <span className="home-module-badge">
                                        {open ? (
                                            module.number
                                        ) : (
                                            <span className="material-symbols-outlined" aria-hidden="true">lock</span>
                                        )}
                                    </span>
                                    <div>
                                        <h3 className="home-module-title">{module.title}</h3>
                                        <p className="home-module-text">{module.description}</p>
                                    </div>
                                </div>

                                <div className="home-module-footer">
                                    <span className="home-module-games">{open ? '4 games' : 'Log in to unlock'}</span>
                                    <Link className="home-module-btn" to={open ? `/modules/${module.number}` : '/login'}>
                                        {open ? 'Open →' : 'Log in'}
                                    </Link>
                                </div>
                            </article>
                        );
                    })}
                </div>
            </section>

            <ModuleProgress token={token} />

            {/* How it works: four steps from module to score */}
            <section className="home-how">
                <h2 className="home-how-title">How it works</h2>
                <p className="home-how-subtitle">Follow the path - four steps to level up.</p>

                <div className="home-how-path">
                    {steps.map((step) => (
                        <div className="home-how-step" key={step.number}>
                            <span className={`home-how-node home-how-node-${step.color}`}>
                                <span className="material-symbols-outlined" aria-hidden="true">{step.icon}</span>
                            </span>
                            <p className="home-how-label">Step {step.number}</p>
                            <h3 className="home-how-step-title">{step.title}</h3>
                            <p className="home-how-step-text">{step.description}</p>
                        </div>
                    ))}
                </div>
            </section>
        </>
    );
}

export default HomePage;