// Temporary data to test the progress display.
const moduleProgress = [
    { module: 1, unlocked: true, passed: true },
    { module: 2, unlocked: true, passed: false },
    { module: 3, unlocked: false, passed: false }
];

function ModuleProgress() {
    return (
        <section className="module-progress">
            <h2>My Module Progress</h2>
            <p>Track your progress through the modules.</p>

        <div className="progress-grid">
            {moduleProgress.map((item) => (
                <div className="progress-card" key={item.module}>
                    <h3>Module {item.module}</h3>

                    <span className={
                        item.passed
                            ? 'progress-completed'
                            : item.unlocked
                                ? 'progress-unlocked'
                                : 'progress-locked'
                    }>
                        {item.passed
                            ? '✓ Completed'
                            : item.unlocked
                                ? '🔓 Unlocked'
                                : '🔒 Locked'}
                    </span>
                </div>
            ))}
        </div>
        </section>
    );
}

export default ModuleProgress;