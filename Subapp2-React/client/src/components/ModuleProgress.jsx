import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { getAttempts, getProgress } from '../services/progressService';
import './ModuleProgress.css';

function ModuleProgress({ token }) {
  const [accountData, setAccountData] = useState(null);
  const [refresh, setRefresh] = useState(0);
  const currentData = accountData?.token === token ? accountData : null;

  useEffect(() => {
    if (!token) return undefined;

    let active = true;
    Promise.allSettled([getProgress(token), getAttempts(token)])
      .then(([progressResult, attemptsResult]) => {
        if (!active) return;
        setAccountData({
          token,
          progress: progressResult.status === 'fulfilled' ? progressResult.value : null,
          progressError: progressResult.status === 'rejected' ? progressResult.reason.message : '',
          attempts: attemptsResult.status === 'fulfilled' ? attemptsResult.value : [],
          attemptsError: attemptsResult.status === 'rejected' ? attemptsResult.reason.message : '',
        });
      });

    return () => {
      active = false;
    };
  }, [token, refresh]);

  if (!token) {
    return (
      <main className="module-progress">
        <h1>My Progress</h1>
        <p>Track your progress through the modules.</p>
        <section className="progress-guest">
          <h3>Start tracking your progress</h3>
          <p>Log in to save quiz attempts, points and unlocked modules.</p>
          <Link to="/register">Create account</Link>{' '}
          <Link to="/login">Log in</Link>
        </section>
      </main>
    );
  }

  if (!currentData) {
    return (
      <main className="module-progress">
        <h1>My Progress</h1>
        <p>Track your progress through the modules.</p>
        <p className="progress-message" role="status">Loading your progress…</p>
      </main>
    );
  }

  if (currentData.progressError) {
    return (
      <main className="module-progress">
        <h1>My Progress</h1>
        <p>Track your progress through the modules.</p>
        <p className="progress-message progress-locked" role="alert">
          {currentData.progressError}
        </p>
        <button type="button" onClick={() => setRefresh((value) => value + 1)}>
          Try again
        </button>
      </main>
    );
  }

  const progress = currentData.progress;
  const completedPercentage = progress.modules.length
    ? Math.round((progress.modulesPassed / progress.modules.length) * 100)
    : 0;
  const currentModule = progress.modules.find((item) => item.unlocked && !item.passed)?.module
    ?? progress.modules.find((item) => item.unlocked)?.module
    ?? 1;
  const attempts = [...currentData.attempts]
    .sort((left, right) => new Date(right.completedAt) - new Date(left.completedAt))
    .slice(0, 10);

  return (
    <main className="module-progress">
      <h1>My Progress</h1>
      <p>Track your progress through the modules.</p>

      <div className="progress-summary" aria-label="Overall progress">
        <article className="summary-card">
          <h2>Overall Progress</h2>
          <div className="summary-content">
            <div className="progress-ring" style={{ '--progress': `${completedPercentage}%` }}>
              <span>{completedPercentage}%</span>
            </div>
            <div className="summary-details">
              <strong>{progress.modulesPassed} of {progress.modules.length}</strong>
              <p>modules completed</p>
            </div>
          </div>
        </article>
        <article className="summary-card stars-card">
          <h2>Total Points</h2>
          <div className="summary-content">
            <span className="summary-star" aria-hidden="true">★</span>
            <div className="summary-details">
              <strong>{progress.totalPoints}</strong>
              <p>points earned</p>
            </div>
          </div>
        </article>
        <article className="summary-card activities-card">
          <h2>Activities Completed</h2>
          <div className="summary-content">
            <span className="activities-icon" aria-hidden="true"><span /><span /><span /></span>
            <div className="summary-details">
              <strong>{currentData.attempts.length}</strong>
              <p>quiz attempts</p>
            </div>
          </div>
        </article>
        <article className="summary-card current-module-card">
          <h2>Current Module</h2>
          <div className="summary-content">
            <span className="module-icon" aria-hidden="true">▤</span>
            <div className="summary-details">
              <strong>Module {currentModule}</strong>
              <p>{progress.passPercentage}% pass requirement</p>
            </div>
          </div>
          <Link className="continue-button" to={`/modules/${currentModule}`}>
            Continue Learning <span aria-hidden="true">→</span>
          </Link>
        </article>
      </div>

      <section className="module-progress-section">
        <div className="module-progress-header">
          <h2>Module Progress</h2>
          <Link to="/modules">View all modules →</Link>
        </div>
        <p className="progress-preview">
          Scores are based on your best quiz attempt. Pass a quiz with at least {progress.passPercentage}% to unlock the next module.
        </p>
        <div className="module-table-wrapper">
          <table className="module-table">
            <thead>
              <tr>
                <th scope="col">Module</th>
                <th scope="col">Best score</th>
                <th scope="col">Attempts</th>
                <th scope="col">Points</th>
                <th scope="col">Status</th>
              </tr>
            </thead>
            <tbody>
              {progress.modules.map((item) => (
                <tr key={item.module}>
                  <th scope="row">Module {item.module}</th>
                  <td>
                    <div className="module-progress-value">
                      <progress max="100" value={item.bestPercentage} aria-label={`Module ${item.module} best quiz score`} />
                      <span>{item.bestPercentage}%</span>
                    </div>
                  </td>
                  <td>{item.attempts}</td>
                  <td className="module-stars">{item.pointsEarned}</td>
                  <td>
                    <span className={`module-status ${item.passed ? 'status-completed' : ''}`}>
                      {item.passed ? 'Passed' : item.unlocked ? 'Available' : 'Locked'}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

      <section className="module-progress-section">
        <div className="module-progress-header">
          <h2>Recent quiz attempts</h2>
          <span>{currentData.attempts.length} total</span>
        </div>
        {currentData.attemptsError && (
          <div>
            <p className="progress-locked" role="alert">{currentData.attemptsError}</p>
            <button type="button" onClick={() => setRefresh((value) => value + 1)}>
              Retry quiz history
            </button>
          </div>
        )}
        {!currentData.attemptsError && attempts.length === 0 && (
          <p className="progress-preview">No saved quiz attempts yet. Complete a quiz to start your history.</p>
        )}
        {attempts.length > 0 && (
          <div className="module-table-wrapper">
            <table className="module-table">
              <thead>
                <tr>
                  <th scope="col">Completed</th>
                  <th scope="col">Module</th>
                  <th scope="col">Score</th>
                  <th scope="col">Result</th>
                  <th scope="col">Points earned</th>
                </tr>
              </thead>
              <tbody>
                {attempts.map((attempt) => (
                  <tr key={attempt.id}>
                    <td><time dateTime={attempt.completedAt}>{new Date(attempt.completedAt).toLocaleString()}</time></td>
                    <td>Module {attempt.module}</td>
                    <td>{attempt.score}/{attempt.total} ({attempt.percentage}%)</td>
                    <td>{attempt.passed ? 'Passed' : 'Not passed'}</td>
                    <td>{attempt.pointsAwarded}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </main>
  );
}

export default ModuleProgress;
