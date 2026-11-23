import ModuleProgress from '../components/ModuleProgress';

const modules = [
    {
        number: '1',
        title: 'Project Basics',
        description: 'Project structure, Program.cs and MVC.',
        games: '4 games',
        available: true,
    },
    {
        number: '2',
        title: 'MVC in Depth',
        description: 'Controllers, Razor views and layouts.',
        games: '4 games',
        available: true,
    },
    {
        number: '3',
        title: 'Module 3',
        description: 'Coming soon...',
        games: 'New modules will be added by admin.',
        available: false,
    },
]

const steps = [
    {
        number: '01',
        icon: '📚',
        title: 'Choose a module',
        description: 'Each module covers part of the course.',
    },
    {
        number: '02',
        icon: '📖',
        title: 'Read the material',
        description: 'Readings, videos and links for each module.',
    },
    {
        number: '03',
        icon: '🎮',
        title: 'Play the games',
        description: 'Quiz, flashcards, fill in the blank and sort & match.',
    },
    {
        number: '04',
        icon: '🏆',
        title: 'See your score',
        description: 'Get feedback and find out what to practice more.',
    },
]

function HomePage() {
    // No login yet, so there is no token. Will be set when login is added.
    const token = null;

    return (
        <>
            <section className="hero" id="home">
                <div className="hero-content">
                    <span className="hero-chip">Gamification for ITPE3200</span>

                    <h1>
                        Learn. Play.
                        <br />
                        <span>Test yourself.</span>
                    </h1>

                    <p>
                        Each module is a new level with quizzes, flashcards and mini-games.
                        Answer correctly and see how much you know.
                    </p>

                    <div className="hero-actions">
                        <a className="button button-primary" href="#modules">
                            ▶ Start Module 1
                        </a>
                        <a className="button button-outline" href="#modules">
                            See all modules
                        </a>
                    </div>
                </div>

                <div className="hero-art" aria-hidden="true">
                    <div className="art-circle circle-one" />
                    <div className="art-circle circle-two" />
                    <div className="book book-one">LEARN</div>
                    <div className="book book-two">PRACTICE</div>
                    <div className="book book-three">SUCCEED</div>
                    <div className="art-star">✦</div>
                </div>
            </section>

            <section className="modules-section" id="modules">
                <div className="section-heading">
                    <div>
                        <h2>Choose a module</h2>
                        <p>Each module covers part of the course.</p>
                    </div>
                    <a href="#modules" className="section-link">
                        See all modules →
                    </a>
                </div>

                <div className="module-grid">
                    {modules.map((module) => (
                        <article
                            className={`module-card ${!module.available ? 'locked' : ''}`}
                            key={module.number}
                        >
                            <div className="module-heading">
                                <span className="module-badge">
                                    {module.available ? module.number : '🔒'}
                                </span>
                                <div>
                                    <h3>{module.title}</h3>
                                    <p>{module.description}</p>
                                </div>
                            </div>

                            <div className="module-footer">
                                <span>{module.games}</span>
                                {module.available ? (
                                    <a href="#how-it-works" className="module-button">
                                        Open →
                                    </a>
                                ) : null}
                            </div>
                        </article>
                    ))}
                </div>
            </section>

            <ModuleProgress token={token} />

            <section className="how-section" id="how-it-works">
                <div className="section-heading">
                    <div>
                        <h2>How it works</h2>
                        <p>Follow the path — four steps to level up.</p>
                    </div>
                </div>

                <div className="steps-grid">
                    {steps.map((step) => (
                        <article className="step-card" key={step.number}>
                            <span className="step-icon">{step.icon}</span>
                            <p className="step-number">STEP {step.number}</p>
                            <h3>{step.title}</h3>
                            <p className="step-description">{step.description}</p>
                        </article>
                    ))}
                </div>
            </section>
        </>
    );
}

export default HomePage;