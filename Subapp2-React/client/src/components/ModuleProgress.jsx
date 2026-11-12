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

            <div>
                {moduleProgress.map((item) => (
                    <p key={item.module}>
                        Module {item.module}: {' '}
                        {item.passed
                            ? '✅ Completed'
                            : item.unlocked
                                ? '🔓 Unlocked'
                                : '🔒 Locked'}
                    </p>
                ))}
            </div>
        </section>
    );
}

export default ModuleProgress;