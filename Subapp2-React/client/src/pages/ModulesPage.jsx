import './ModulesPage.css';

// Displays the learning path and module progression.
function ModulesPage() {
  return (
    <section className="module-page">
    {}
    <div className="module-top">
    <div className="module-header">
        <p className="module-welcome">Welcome back 👋</p>
        <h1>Continue your learning journey</h1>
        <p>
            Complete each module, earn stars, and unlock the next one.
        </p>
    </div>

    {/* Overall progress with temporary values */}
    <div className="module-overall-progress">

        <div className="module-progress-summary">
            <div className="module-progress-ring">9%</div>
            <div>
                <h3>Overall Progress</h3>
                <p>1 of 11 modules</p>
            </div>
        </div>

        <div className="module-stat">
            <span className="module-star-icon">☆</span>
            <div>
                <h3>3</h3>
                <p>Total Stars</p>
            </div>
        </div>

        <div className="module-stat">
            <span className="module-chart-icon">▥</span>
            <div>
                <h3>1</h3>
                <p>Modules Completed</p>
            </div>
        </div>
      </div>
      </div>
    </section>
  );
}

export default ModulesPage;