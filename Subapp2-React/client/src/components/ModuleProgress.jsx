import { useState, useEffect } from 'react';
import { getProgress } from '../services/progressService';
import './ModuleProgress.css';

// Temporary data to test the progress display.

const moduleProgress = [
    {
        module: 1,
        unlocked: true,
        passed: true,
        bestPercentage: 100,
        pointsEarned: 70
    },
    {
        module: 2,
        unlocked: true,
        passed: false,
        bestPercentage: 40,
        pointsEarned: 0
    },
    {
        module: 3,
        unlocked: false,
        passed: false,
        bestPercentage: 0,
        pointsEarned: 0
    }

];

function ModuleProgress({ token }) {
    const [progress, setProgress] = useState(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);

    useEffect(() => {
    if (!token) return;

    let active = true;

    async function loadProgress() {
        setLoading(true);
        setError(null);

        try {
            const data = await getProgress(token);

            if (active) {
                setProgress(data);
            }
        } catch {
            if (active) {
                setError('Could not load module progress.');
            }
        } finally {
            if (active) {
                setLoading(false);
            }
        }
    }

    loadProgress();

    return () => {
        active = false;
    };
}, [token]);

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
                    <div className="progress-details">
                        <p>Best score: {item.bestPercentage}%</p>
                        <p>Points earned: {item.pointsEarned}</p>
                    </div>
                </div>
            ))}
        </div>
        </section>
    );
}

export default ModuleProgress;