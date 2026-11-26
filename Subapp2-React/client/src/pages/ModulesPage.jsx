import { useEffect, useRef } from 'react';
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
  const pathRef = useRef(null);
  const svgRef = useRef(null);

  useEffect(() => {
    const container = pathRef.current;
    const svg = svgRef.current;
    const path = svg?.querySelector('path');

    if (!container || !svg || !path) return;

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

      for (let i = 1; i < points.length; i++) {
        const start = points[i - 1];
        const end = points[i];

        // Allow for fractional pixels when comparing rows
        const isSameRow = Math.abs(start.y - end.y) < 1;
        const curveOffset = isSameRow ? 40 : 60;

        if (isSameRow) {
          const midX = (start.x + end.x) / 2;

          pathData += ` C ${midX} ${start.y + curveOffset},
            ${midX} ${end.y - curveOffset}, ${end.x} ${end.y}`;
        } else {
          // Bend outward when moving to the next row
          const direction = start.x > containerRect.width / 2 ? 1 : -1;

          pathData += ` C ${start.x + curveOffset * direction} ${start.y},
            ${end.x + curveOffset * direction} ${end.y}, ${end.x} ${end.y}`;
        }
      }

      path.setAttribute('d', pathData);
    }

    updatePath();

    // Keep the path aligned when the grid or sidebar resizes
    const observer = new ResizeObserver(updatePath);
    observer.observe(container);

    return () => observer.disconnect();
  }, []);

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

      <div className="module-path" ref={pathRef}>
        <svg
          ref={svgRef}
          className="module-path-line"
          preserveAspectRatio="none"
          aria-hidden="true"
        >
          <path />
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