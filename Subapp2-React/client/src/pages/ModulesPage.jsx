import './ModulesPage.css';

const moduleIcons = [
  'menu_book',
  'description',
  'code',
  'terminal',
  'database',
  'web',
  'quiz'
];

// Mock moddules until the backend is connected
const modules = [
  { number: 1, unlocked: true, stars: 3 },
  { number: 2, unlocked: true, stars: 0 },
  { number: 3, unlocked: false, stars: 0 },
  { number: 4, unlocked: false, stars: 0 },
  { number: 5, unlocked: false, stars: 0 },
  { number: 6, unlocked: false, stars: 0 },
  { number: 7, unlocked: false, stars: 0 },
  { number: 8, unlocked: false, stars: 0 },
  { number: 9, unlocked: false, stars: 0 },
  { number: 10, unlocked: false, stars: 0 },
  { number: 11, unlocked: false, stars: 0 }
];

function ModulesPage() {
  return (
    <section className="module-page">
      <div className="module-top">
        <div className="module-header">
          <p className="module-welcome">Welcome back</p>
          <h1>Learning path</h1>
          <p>Complete modules, earn stars and unlock new content.</p>
        </div>

        {/* Hardcoded progress until the API is connected */}
        <div className="module-overall-progress">
          <div className="module-progress-summary">
            <div className="module-progress-ring">9%</div>
            <div>
              <h3>Overall Progress</h3>
              <p>1 of 11 modules</p>
            </div>
          </div>

          <div className="module-stat">
            <span className="material-symbols-outlined module-star-icon">
              star
            </span>
            <div>
              <h3>3</h3>
              <p>Total Stars</p>
            </div>
          </div>

          <div className="module-stat">
            <span className="material-symbols-outlined module-chart-icon">
              bar_chart
            </span>
            <div>
              <h3>1</h3>
              <p>Modules Completed</p>
            </div>
          </div>
                </div>
      </div>

      <div className="module-path">
        {modules.map((module) => (
          <div
            className={`module-level module-position-${module.number}`}
            key={module.number}
          >
            <span className="module-label">
              Module {module.number}
            </span>

            <button
              type="button"
              className={`module-circle ${module.unlocked ? '' : 'module-locked'}`}
              disabled={!module.unlocked}
              aria-label={`Module ${module.number}`}
            >
              <span className="material-symbols-outlined">
                {module.unlocked
                  ? (moduleIcons[module.number - 1] ?? 'menu_book')
                  : 'lock'}
              </span>
            </button>

            <div className="module-stars">
              {'\u2605'.repeat(module.stars)}
              {'\u2606'.repeat(3 - module.stars)}
            </div>
          </div>
        ))}
      </div>
    </section>


  );
}

export default ModulesPage;