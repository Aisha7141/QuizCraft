import { useNavigate } from 'react-router-dom';
import { useEffect, useRef, useState } from 'react';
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

// Mock moddules until the backend is connected
const mockModules = [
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

  const [progress, setProgress] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const modules = progress
  ? progress.modules.map((item) => ({
      number: item.module,
      unlocked: item.unlocked,
      stars: calculateStars(item.bestPercentage)
    }))
  : mockModules;

  // Calculate the overall progress from the user's results
  const completedModules = progress?.modulesPassed ?? 0;
  const totalStars = modules.reduce((total, module) => total + module.stars, 0);
  const progressPercentage = modules.length
    ? Math.round((completedModules / modules.length) * 100)
    : 0;

  // Load progress when the user is logged in
  useEffect(() => {
    if (!token) return;

    async function loadProgress() {
      setLoading(true);
      setError(null);

      try {
        const data = await getProgress(token);
        setProgress(data);
      } catch {
        setError('Could not load module progress.');
      } finally {
        setLoading(false);
      }
    }

    loadProgress();
  }, [token]);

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
  }, [progress]);

  return (
    <section className="module-page">
      <div className="module-top">
        <div className="module-header">
          <p className="module-welcome">Welcome back</p>
          <h1>Learning path</h1>
          <p>Complete modules, earn stars and unlock new content.</p>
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
              disabled={!module.unlocked}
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