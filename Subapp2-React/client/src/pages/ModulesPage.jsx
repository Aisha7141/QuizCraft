import { Link, useNavigate } from 'react-router-dom';
import { useEffect, useMemo, useRef, useState } from 'react';
import { getProgress } from '../services/progressService';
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


// Guests can try every module without an account; progress is only saved for signed-in users.
const guestModules = Array.from({ length: 11 }, (_, index) => ({
  number: index + 1,
  unlocked: true,
  stars: 0
}));

// Award stars based on the user's best quiz score.
function calculateStars(percentage) {
  if (percentage >= 90) return 3;
  if (percentage >= 70) return 2;
  if (percentage >= 40) return 1;

  return 0;
}

function ModulesPage({ token }) {
  const navigate = useNavigate();
  const pathRef = useRef(null);
  const svgRef = useRef(null);

  const [progressRecord, setProgressRecord] = useState(null);
  const [refreshProgress, setRefreshProgress] = useState(0);
  const progress = progressRecord?.token === token ? progressRecord.data : null;
  const error = progressRecord?.token === token ? progressRecord.error : null;
  const loading = Boolean(token && !progress && !error);

  const modules = useMemo(() => (
    token && progress
      ? progress.modules.map((item) => ({
          number: item.module,
          unlocked: item.unlocked,
          stars: calculateStars(item.bestPercentage)
        }))
      : guestModules
  ), [progress, token]);

  // Calculate the overall progress from the user's results
  const completedModules = token ? (progress?.modulesPassed ?? 0) : 0;
  const totalStars = modules.reduce((total, module) => total + module.stars, 0);
  const progressPercentage = modules.length
    ? Math.round((completedModules / modules.length) * 100)
    : 0;
  // Load progress when the user's authentication changes.
  useEffect(() => {
    if (!token) return undefined;

    let active = true;
    getProgress(token)
      .then((data) => {
        if (active) setProgressRecord({ token, data, error: null });
      })
      .catch((requestError) => {
        if (active) setProgressRecord({ token, data: null, error: requestError.message });
      });

    return () => {
      active = false;
    };
  }, [refreshProgress, token]);
  
  useEffect(() => {
    const container = pathRef.current;
    const svg = svgRef.current;
    if (!container || !svg) return;

    const road = svg.querySelector('.road-base');
    const unlockedRoad = svg.querySelector('.road-unlocked');
    const dashes = svg.querySelector('.road-dashes');

    function updatePath() {
      const circles = container.querySelectorAll('.module-circle');
      const containerRect = container.getBoundingClientRect();

      // Get each circle's center relative to the grid
      const points = Array.from(circles).map((circle) => {
        const rect = circle.getBoundingClientRect();

        return {
          x: rect.left + rect.width / 2 - containerRect.left,
          y: rect.top + rect.height / 2 - containerRect.top
        };
      });

      if (points.length < 2) return;

      svg.setAttribute(
        'viewBox',
        `0 0 ${containerRect.width} ${containerRect.height}`
      );

      let pathData = `M ${points[0].x} ${points[0].y}`;
      let unlockedPath = pathData;

      for (let i = 1; i < points.length; i++) {
        const start = points[i - 1];
        const end = points[i];
        const isSameRow = Math.abs(start.y - end.y) < 1;

        let segment;

        if (isSameRow) {
          segment = ` L ${end.x} ${end.y}`;
        } else {
          // Keep turns narrower on smaller screens
          const offset = Math.min(
            Math.abs(end.y - start.y) * 0.8,
            containerRect.width * 0.2
          );
          const direction = start.x > containerRect.width / 2 ? 1 : -1;

          segment = ` C ${start.x + offset * direction} ${start.y},
            ${end.x + offset * direction} ${end.y}, ${end.x} ${end.y}`;
        }

        pathData += segment;

        // Only highlight connections between unlocked modules
        if (modules[i - 1].unlocked && modules[i].unlocked) {
          unlockedPath += segment;
        }
      }

      road.setAttribute('d', pathData);
      unlockedRoad.setAttribute('d', unlockedPath);
      dashes.setAttribute('d', pathData);
          }

    updatePath();

    // Keep the path aligned when the grid or sidebar resizes
    const observer = new ResizeObserver(updatePath);
    observer.observe(container);

    return () => observer.disconnect();
  }, [modules]);

  return (
    <section className="module-page">
      <div className="module-top">
        <div className="module-header">
          <p className="module-welcome">
            {token ? 'Welcome back' : 'Your adventure begins'}
          </p>

          <h1>Learning path</h1>

          <p>Learn, explore and collect stars.</p>

          {!token && (
            <div className="module-guest-message">
              <span>{'\u2726'} Module 1 is free</span>
              <span>{'\u00B7'}</span>
              <Link to="/login">
                Log in to unlock more {'\u2192'}
              </Link>
            </div>
          )}
        </div>

        <div className="module-overall-progress">
          <div className="module-progress-summary">
            <div 
              className="module-progress-ring"
              style={{ '--progress': `${progressPercentage}%` }}
            >
              {progressPercentage}%
            </div>
            <div>
              <h3>Overall Progress</h3>
              <p>{completedModules} of {modules.length} modules</p>
            </div>
          </div>

          <div className="module-stat">
            <span className="material-symbols-outlined module-star-icon">
              star
            </span>
            <div>
              <h3>{totalStars}</h3>
              <p>Total Stars</p>
            </div>
          </div>

          <div className="module-stat">
            <span className="material-symbols-outlined module-chart-icon">
              bar_chart
            </span>
            <div>
              <h3>{completedModules}</h3>
              <p>Modules Completed</p>
            </div>
          </div>
                </div>
      </div>
            {token && loading && (
  <p className="module-status" role="status">
    Loading your progress...
  </p>
)}

    {token && error && (
      <p className="module-status module-error" role="alert">
        {error}{' '}
        <button
          type="button"
          className="module-retry"
          onClick={() => setRefreshProgress((current) => current + 1)}
        >
          Try again
        </button>
      </p>
    )}
      <div className="module-path" ref={pathRef}>
        <svg
          ref={svgRef}
          className="module-path-line"
          preserveAspectRatio="none"
          aria-hidden="true"
        >
          <path className="road-base" />
          <path className="road-unlocked" />
          <path className="road-dashes" />
        </svg>
              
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
              disabled={!module.unlocked || (Boolean(token) && !progress)}
              onClick={() => navigate(`/modules/${module.number}`)}
              aria-label={`Module ${module.number}`}
            >
              <span className="material-symbols-outlined">
                {module.unlocked
                  ? (moduleIcons[module.number - 1] ?? 'menu_book')
                  : 'lock'}
              </span>
            </button>

            <div className="module-stars">
            <span className="stars-earned">
              {'\u2605'.repeat(module.stars)}
            </span>
            <span className="stars-empty">
              {'\u2606'.repeat(3 - module.stars)}
            </span>
          </div>
          </div>
        ))}
      </div>
    </section>


  );
}

export default ModulesPage;