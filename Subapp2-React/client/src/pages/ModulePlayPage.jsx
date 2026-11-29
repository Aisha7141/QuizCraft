import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { getProgress } from '../services/progressService';
import {
  getFillInBlankRound,
  getFlashcardRound,
  getQuizAttempts,
  getQuizRound,
  getSortMatchRound,
  submitQuiz,
} from '../services/gameService';
import './ModulePlayPage.css';

const activities = [
  { id: 'quiz', label: 'Quiz', description: 'Answer questions and earn points.', icon: '?' },
  { id: 'flashcards', label: 'Flashcards', description: 'Reveal the answer and review.', icon: '▤' },
  { id: 'fillinblanks', label: 'Fill in the blank', description: 'Choose the missing word.', icon: '___' },
  { id: 'sortmatches', label: 'Sort and match', description: 'Match each term to its definition.', icon: '↔' },
];

const roundLoaders = {
  quiz: getQuizRound,
  flashcards: getFlashcardRound,
  fillinblanks: getFillInBlankRound,
  sortmatches: getSortMatchRound,
};

function ModulePlayPage() {
  const { module: moduleParam, activity } = useParams();
  const module = Number(moduleParam);
  const isValidModule = Number.isInteger(module) && module >= 1 && module <= 11;
  const isValidActivity = !activity || activities.some((item) => item.id === activity);
  const { token } = useAuth();
  const [roundNonce, setRoundNonce] = useState(0);
  const [accountRefresh, setAccountRefresh] = useState(0);
  const [accountData, setAccountData] = useState(null);
  const [roundData, setRoundData] = useState(null);

  const accountKey = `${module}:${token ?? 'guest'}:${accountRefresh}`;
  const account = accountData?.key === accountKey ? accountData : null;
  const roundKey = `${module}:${activity}:${token ?? 'guest'}:${roundNonce}`;
  const roundState = roundData?.key === roundKey ? roundData : null;
  const accessState = !isValidModule
    || !isValidActivity
    ? 'invalid'
    : !token
      ? module === 1
        ? 'allowed'
        : 'locked'
      : !account
        ? 'loading'
        : account.progressError
          ? 'error'
          : account.progress?.modules?.find((item) => item.module === module)?.unlocked
            ? 'allowed'
            : 'locked';

  useEffect(() => {
    if (!token || !isValidModule) return undefined;

    let active = true;
    getProgress(token)
      .then((progress) => {
        if (active) {
          setAccountData((current) => ({
            ...(current?.key === accountKey ? current : {}),
            key: accountKey,
            progress,
          }));
        }
      })
      .catch((error) => {
        if (active) {
          setAccountData((current) => ({
            ...(current?.key === accountKey ? current : {}),
            key: accountKey,
            progressError: error.message,
          }));
        }
      });

    getQuizAttempts(token)
      .then((attempts) => {
        if (active) {
          setAccountData((current) => ({
            ...(current?.key === accountKey ? current : {}),
            key: accountKey,
            attempts,
          }));
        }
      })
      .catch((error) => {
        if (active) {
          setAccountData((current) => ({
            ...(current?.key === accountKey ? current : {}),
            key: accountKey,
            attemptsError: error.message,
          }));
        }
      });

    return () => {
      active = false;
    };
  }, [accountKey, isValidModule, token]);

  useEffect(() => {
    if (accessState !== 'allowed' || !activity) return undefined;
    if (roundData?.key === roundKey) return undefined;

    let active = true;
    roundLoaders[activity](module, token)
      .then((data) => {
        if (active) setRoundData({ key: roundKey, data });
      })
      .catch((error) => {
        if (active) setRoundData({ key: roundKey, error: error.message });
      });

    return () => {
      active = false;
    };
  }, [accessState, activity, module, roundData, roundKey, token]);

  function refreshAfterQuiz() {
    if (token) setAccountRefresh((current) => current + 1);
  }

  const progress = account?.progress?.modules?.find((item) => item.module === module);
  const recentAttempts = (account?.attempts ?? [])
    .filter((attempt) => attempt.module === module)
    .sort((left, right) => new Date(right.completedAt) - new Date(left.completedAt))
    .slice(0, 5);

  return (
    <main className="game-page">
      {activity ? (
        <header className="game-header game-header-activity">
          <Link className="game-back-link" to={`/modules/${module}`}>← Back to games</Link>
          <h1>{activities.find((item) => item.id === activity)?.label}</h1>
          <p>{activities.find((item) => item.id === activity)?.description}</p>
        </header>
      ) : (
        <header className="game-header game-header-chooser">
          <Link className="game-back-link" to="/modules">← Learning path</Link>
          <h1>Choose an activity for <span>Module {isValidModule ? module : moduleParam}</span></h1>
          <p>Choose an activity, practice, and see how you did.</p>
        </header>
      )}

      {accessState === 'invalid' && (
        <section className="game-notice game-notice-error" role="alert">
          <h2>{isValidModule ? 'Activity not found' : 'Module not found'}</h2>
          <p>
            {isValidModule
              ? 'Choose an activity from this module.'
              : 'Choose a module from the learning path.'}
          </p>
          <Link className="game-primary-link" to={isValidModule ? `/modules/${module}` : '/modules'}>
            {isValidModule ? 'View activities' : 'View modules'}
          </Link>
        </section>
      )}

      {accessState === 'loading' && (
        <p className="game-notice" role="status">Checking your module access…</p>
      )}

      {accessState === 'error' && (
        <section className="game-notice game-notice-error" role="alert">
          <h2>Could not check module access</h2>
          <p>{account?.progressError}</p>
          <button type="button" className="game-secondary-button" onClick={refreshAfterQuiz}>
            Try again
          </button>
        </section>
      )}

      {accessState === 'locked' && (
        <section className="game-notice">
          <h2>This module is locked</h2>
          <p>
            {token
              ? 'Pass the previous module quiz to unlock this challenge.'
              : 'Log in to continue along the learning path. Module 1 is open to guests.'}
          </p>
          <Link className="game-primary-link" to={token ? '/modules' : '/login'}>
            {token ? 'Back to learning path' : 'Log in'}
          </Link>
        </section>
      )}

      {accessState === 'allowed' && (
        <>
          {!activity && token && progress && (
            <section className="game-progress-summary" aria-label="Your module progress">
              <div>
                <span className="game-summary-label">Best quiz score</span>
                <strong>{progress.bestPercentage}%</strong>
              </div>
              <div>
                <span className="game-summary-label">Attempts</span>
                <strong>{progress.attempts}</strong>
              </div>
              <div>
                <span className="game-summary-label">Points earned</span>
                <strong>{progress.pointsEarned}</strong>
              </div>
              <span className={`game-pass-status ${progress.passed ? 'is-passed' : ''}`}>
                {progress.passed ? '✓ Passed' : 'Not passed yet'}
              </span>
            </section>
          )}

          {activity ? (
            <section className={`game-panel game-panel-${activity}`} aria-live="polite">
              {roundState?.error ? (
                <div className="game-notice game-notice-error" role="alert">
                  <h2>Could not load this activity</h2>
                  <p>{roundState.error}</p>
                  <button
                    type="button"
                    className="game-secondary-button"
                    onClick={() => setRoundNonce((current) => current + 1)}
                  >
                    Try again
                  </button>
                </div>
              ) : !roundState ? (
                <p className="game-notice" role="status">Loading activity…</p>
              ) : (
                <ActivityContent
                  key={roundKey}
                  activity={activity}
                  module={module}
                  round={roundState.data}
                  token={token}
                  onQuizSubmitted={refreshAfterQuiz}
                  onRestart={() => setRoundNonce((current) => current + 1)}
                />
              )}
            </section>
          ) : (
            <section className="game-activity-grid" aria-label="Module activities">
              {activities.map((item) => (
                <article className={`game-activity-card game-activity-card-${item.id}`} key={item.id}>
                  <div className="game-activity-card-main">
                    <span className="game-activity-icon" aria-hidden="true">{item.icon}</span>
                    <div>
                      <h2>{item.label}</h2>
                      <p>{item.description}</p>
                    </div>
                  </div>
                  <div className="game-activity-card-footer">
                    <span aria-hidden="true">★★</span>
                    <Link className="game-launch-link" to={`/modules/${module}/${item.id}`}>
                      ▶ {item.label === 'Quiz' ? 'Start quiz' : `Play ${item.label.toLowerCase()}`}
                    </Link>
                  </div>
                </article>
              ))}
            </section>
          )}

          {token && (
            <section className="game-history">
              <h2>Recent quiz attempts</h2>
              {account?.attemptsError && (
                <div>
                  <p className="game-inline-error" role="alert">{account.attemptsError}</p>
                  <button type="button" className="game-secondary-button" onClick={refreshAfterQuiz}>
                    Retry history
                  </button>
                </div>
              )}
              {account?.attempts?.length === 0 && !account.attemptsError && (
                <p className="game-muted">No quiz attempts for this module yet.</p>
              )}
              {recentAttempts.length > 0 && (
                <ul>
                  {recentAttempts.map((attempt) => (
                    <li key={attempt.id}>
                      <span>
                        {attempt.score}/{attempt.total} correct · {attempt.percentage}%
                        {attempt.passed ? ' · Passed' : ''}
                      </span>
                      <time dateTime={attempt.completedAt}>
                        {new Date(attempt.completedAt).toLocaleDateString()}
                      </time>
                      <strong>+{attempt.pointsAwarded} points</strong>
                    </li>
                  ))}
                </ul>
              )}
              {(!account || (account.attempts === undefined && !account.attemptsError)) && (
                <p className="game-muted">Loading quiz history…</p>
              )}
            </section>
          )}
        </>
      )}
    </main>
  );
}

function ActivityContent({ activity, module, round, token, onQuizSubmitted, onRestart }) {
  if (activity === 'quiz') {
    return (
      <QuizActivity
        round={round}
        module={module}
        token={token}
        onSubmitted={onQuizSubmitted}
        onRestart={onRestart}
      />
    );
  }
  if (activity === 'flashcards') {
    return <FlashcardActivity round={round} onRestart={onRestart} />;
  }
  if (activity === 'fillinblanks') {
    return <FillInBlankActivity round={round} onRestart={onRestart} />;
  }
  return <SortMatchActivity round={round} onRestart={onRestart} />;
}

function QuizActivity({ round, module, token, onSubmitted, onRestart }) {
  const [answers, setAnswers] = useState({});
  const [currentIndex, setCurrentIndex] = useState(0);
  const [result, setResult] = useState(null);
  const [error, setError] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  if (round.questions.length === 0) {
    return <EmptyRound message="There are no quiz questions in this module yet." />;
  }
  const currentQuestion = round.questions[currentIndex];
  const answeredCount = round.questions.filter((question) => answers[question.id]).length;

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');
    setIsSubmitting(true);

    try {
      const submittedAnswers = round.questions.map((question) => ({
        questionId: question.id,
        answer: answers[question.id] ?? '',
      }));
      setResult(await submitQuiz(module, submittedAnswers, token));
      onSubmitted();
    } catch (submitError) {
      setError(submitError.message);
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="game-quiz-layout">
      <div className="game-quiz-main">
      <div className="game-panel-heading">
        <div>
          <h2>Quiz</h2>
        </div>
        <span>{round.questions.length} questions</span>
      </div>

      {result ? (
        <QuizResult result={result} onRestart={onRestart} />
      ) : (
        <form onSubmit={handleSubmit}>
          <fieldset className="game-question" key={currentQuestion.id}>
            <legend>{currentQuestion.question}</legend>
            <span className="game-question-number">Question {currentIndex + 1} of {round.questions.length}</span>
            <div className="game-options">
              {currentQuestion.answers.map((answer, answerIndex) => (
                <label className="game-option" key={`${currentQuestion.id}-${answerIndex}`}>
                  <input
                    type="radio"
                    name={`question-${currentQuestion.id}`}
                    value={answer}
                    checked={answers[currentQuestion.id] === answer}
                    onChange={() => setAnswers((current) => ({ ...current, [currentQuestion.id]: answer }))}
                    disabled={isSubmitting}
                  />
                  <span>{answer}</span>
                </label>
              ))}
            </div>
          </fieldset>
          {error && <p className="game-inline-error" role="alert">{error}</p>}
          <div className="game-quiz-navigation">
            <button
              type="button"
              className="game-secondary-button"
              disabled={currentIndex === 0}
              onClick={() => setCurrentIndex((index) => index - 1)}
            >
              ← Previous
            </button>
            {currentIndex < round.questions.length - 1 ? (
              <button
                type="button"
                className="game-next-button"
                onClick={() => setCurrentIndex((index) => index + 1)}
              >
                Next →
              </button>
            ) : (
              <button type="submit" className="game-primary-button" disabled={isSubmitting}>
                {isSubmitting ? 'Checking answers…' : 'Submit quiz'}
              </button>
            )}
          </div>
        </form>
      )}
      </div>
      {!result && (
        <aside className="game-quiz-aside">
          <section className="game-quiz-progress">
            <h2>Your progress</h2>
            <div className="game-quiz-progress-count">
              <span className="game-quiz-star" aria-hidden="true">★</span>
              <div>
                <strong>{answeredCount} of {round.questions.length}</strong>
                <span>questions answered</span>
              </div>
            </div>
            <div className="game-quiz-progress-track">
              <span style={{ width: `${(answeredCount / round.questions.length) * 100}%` }} />
            </div>
            <div className="game-quiz-dots">
              {round.questions.map((question, index) => (
                <span
                  className={`${index === currentIndex ? 'is-current ' : ''}${answers[question.id] ? 'is-answered' : ''}`}
                  key={question.id}
                />
              ))}
            </div>
          </section>
          <section className="game-quiz-tip">
            <strong><span aria-hidden="true">💡</span> Tip</strong>
            <p>{activities[0].description}</p>
          </section>
        </aside>
      )}
    </div>
  );
}

function QuizResult({ result, onRestart }) {
  return (
    <section className={`game-result ${result.passed ? 'is-success' : 'is-retry'}`} aria-live="polite">
      <p className="game-eyebrow">{result.passed ? 'Challenge complete' : 'Keep practicing'}</p>
      <h2>{result.passed ? 'Well done!' : 'You can try again'}</h2>
      <p className="game-result-score">
        {result.score}/{result.total} correct · {result.percentage}%
      </p>
      {result.saved ? (
        <p>
          {result.pointsAwarded > 0
            ? `You earned ${result.pointsAwarded} points.`
            : 'This attempt is saved. Points are awarded on your first passing attempt.'}
          {result.nextModuleUnlocked && ' The next module is now unlocked!'}
        </p>
      ) : (
        <p>
          Your result is not saved and no points were awarded.{' '}
          <Link to="/login">Log in</Link> to track your progress.
        </p>
      )}
      <div className="game-answer-review">
        <h3>Answer review</h3>
        {result.items.map((item) => (
          <article className={item.isCorrect ? 'answer-correct' : 'answer-incorrect'} key={item.questionId}>
            <strong>{item.isCorrect ? '✓' : '↻'} {item.question}</strong>
            {!item.isCorrect && (
              <span>
                Your answer: {item.yourAnswer || 'Skipped'} · Correct answer: {item.correctAnswer}
              </span>
            )}
          </article>
        ))}
      </div>
      <button type="button" className="game-primary-button" onClick={onRestart}>
        Try another quiz round
      </button>
    </section>
  );
}

function FlashcardActivity({ round, onRestart }) {
  const [index, setIndex] = useState(0);
  const [revealed, setRevealed] = useState(false);

  if (round.length === 0) {
    return <EmptyRound message="There are no flashcards in this module yet." />;
  }

  if (index >= round.length) {
    return (
      <div className="game-complete">
        <p className="game-eyebrow">Round complete</p>
        <h2>You reviewed {round.length} flashcards.</h2>
        <button type="button" className="game-primary-button" onClick={onRestart}>Play another round</button>
      </div>
    );
  }

  const card = round[index];
  return (
    <>
      <div className="game-panel-heading">
        <div><p className="game-eyebrow">Review</p><h2>Flashcards</h2></div>
        <span>Card {index + 1} of {round.length}</span>
      </div>
      <article className="game-flashcard">
        <p className="game-eyebrow">{revealed ? 'Answer' : 'Question'}</p>
        <h3>{revealed ? card.answer : card.question}</h3>
        {!revealed ? (
          <button type="button" className="game-primary-button" onClick={() => setRevealed(true)}>
            Reveal answer
          </button>
        ) : (
          <button
            type="button"
            className="game-primary-button"
            onClick={() => { setIndex((current) => current + 1); setRevealed(false); }}
          >
            {index + 1 === round.length ? 'Finish round' : 'Next card'}
          </button>
        )}
      </article>
    </>
  );
}

function FillInBlankActivity({ round, onRestart }) {
  const [answers, setAnswers] = useState({});
  const [checked, setChecked] = useState({});
  const [currentIndex, setCurrentIndex] = useState(0);
  const [submitted, setSubmitted] = useState(false);

  if (round.length === 0) {
    return <EmptyRound message="There are no fill-in-the-blank questions in this module yet." />;
  }

  const score = round.filter((item) => answers[item.id] === item.correctAnswer).length;
  const currentItem = round[currentIndex];
  const currentAnswer = answers[currentItem.id] ?? '';
  return (
    <>
      <div className="game-panel-heading">
        <div><h2>Fill in the blank</h2><p>Choose the missing word.</p></div>
        <span>★ Question {currentIndex + 1} of {round.length}</span>
      </div>
      <form onSubmit={(event) => {
        event.preventDefault();
        setChecked((current) => ({ ...current, [currentItem.id]: true }));
        if (currentIndex === round.length - 1) setSubmitted(true);
      }}>
        <fieldset className="game-question game-fill-question" key={currentItem.id}>
          <legend><span>Question {currentIndex + 1}</span></legend>
          <p className="game-fill-prompt">{currentItem.question}</p>
          <label className="game-fill-label" htmlFor={`blank-${currentItem.id}`}>Choose the answer that fits best</label>
          <select
            id={`blank-${currentItem.id}`}
            className="game-fill-select"
            value={currentAnswer}
            onChange={(event) => setAnswers((current) => ({ ...current, [currentItem.id]: event.target.value }))}
            disabled={submitted || checked[currentItem.id]}
          >
            <option value="">Choose an answer…</option>
            {currentItem.answers.map((answer) => <option value={answer} key={answer}>{answer}</option>)}
          </select>
          {checked[currentItem.id] && (
            <p className={currentAnswer === currentItem.correctAnswer ? 'answer-correct' : 'answer-incorrect'}>
              {currentAnswer === currentItem.correctAnswer
                ? 'Correct!'
                : `Correct answer: ${currentItem.correctAnswer}`}
            </p>
          )}
        </fieldset>
        {submitted ? (
          <div className="game-completion-actions">
            <div>
              <p className="game-result-score">{score}/{round.length} correct</p>
              <p className="game-muted">Practice results are not saved to your progress.</p>
            </div>
            <button type="button" className="game-primary-button" onClick={onRestart}>Try another round</button>
          </div>
        ) : (
          <>
            <div className="game-fill-actions">
              <button
                type="submit"
                className="game-primary-button"
                disabled={!currentAnswer || checked[currentItem.id]}
              >
                ✓ Check answer
              </button>
              <div className="game-quiz-navigation">
                <button
                  type="button"
                  className="game-secondary-button"
                  disabled={currentIndex === 0}
                  onClick={() => setCurrentIndex((index) => index - 1)}
                >
                  ← Previous
                </button>
                <button
                  type="button"
                  className="game-next-button"
                  disabled={currentIndex === round.length - 1 || !checked[currentItem.id]}
                  onClick={() => setCurrentIndex((index) => index + 1)}
                >
                  Next →
                </button>
              </div>
            </div>
            <p className="game-fill-tip">★ Tip: {activities[2].description}</p>
          </>
        )}
      </form>
    </>
  );
}

function SortMatchActivity({ round, onRestart }) {
  const [matches, setMatches] = useState({});
  const [submitted, setSubmitted] = useState(false);

  if (round.terms.length === 0) {
    return <EmptyRound message="There are no matching pairs in this module yet." />;
  }

  const score = round.terms.filter((term) => Number(matches[term.id]) === term.id).length;
  return (
    <>
      <div className="game-panel-heading">
        <div><h2>Sort and match</h2><p>Match each term to its definition.</p></div>
        <span>{round.terms.length} pairs</span>
      </div>
      <form onSubmit={(event) => { event.preventDefault(); setSubmitted(true); }}>
        <div className="game-match-board">
          <section className="game-match-column">
            <h3><span aria-hidden="true">⌘</span> Terms</h3>
            {round.terms.map((term, index) => (
              <article className={`game-match-term game-match-color-${index % 3}`} key={term.id}>
                <span aria-hidden="true">&lt;/&gt;</span>
                <strong>{term.text}</strong>
              </article>
            ))}
          </section>
          <section className="game-match-column">
            <h3><span aria-hidden="true">▤</span> Definitions</h3>
            {round.terms.map((term) => (
              <label className="game-match-definition" key={term.id}>
                <span className="visually-hidden">Definition for {term.text}</span>
                <select
                  value={matches[term.id] ?? ''}
                  onChange={(event) => setMatches((current) => ({ ...current, [term.id]: event.target.value }))}
                  disabled={submitted}
                  aria-label={`Definition for ${term.text}`}
                >
                  <option value="">Choose a definition</option>
                  {round.definitions.map((definition) => {
                    const usedByAnother = Object.entries(matches).some(
                      ([termId, definitionId]) => termId !== String(term.id) && definitionId === String(definition.id),
                    );
                    return (
                      <option key={definition.id} value={definition.id} disabled={usedByAnother}>
                        {definition.text}
                      </option>
                    );
                  })}
                </select>
                {submitted && (
                  <span className={Number(matches[term.id]) === term.id ? 'answer-correct' : 'answer-incorrect'}>
                    {Number(matches[term.id]) === term.id
                      ? 'Correct'
                      : `Correct match: ${round.definitions.find((definition) => definition.id === term.id)?.text ?? 'not available'}`}
                  </span>
                )}
              </label>
            ))}
          </section>
        </div>
        {submitted ? (
          <div className="game-completion-actions">
            <div>
              <p className="game-result-score">{score}/{round.terms.length} matched</p>
              <p className="game-muted">Practice results are not saved to your progress.</p>
            </div>
            <button type="button" className="game-primary-button" onClick={onRestart}>Try another round</button>
          </div>
        ) : (
          <button
            type="submit"
            className="game-primary-button"
            disabled={round.terms.some((term) => !matches[term.id])}
          >
            Check matches
          </button>
        )}
      </form>
    </>
  );
}

function EmptyRound({ message }) {
  return (
    <div className="game-empty">
      <h2>Nothing to play yet</h2>
      <p>{message}</p>
    </div>
  );
}

export default ModulePlayPage;
