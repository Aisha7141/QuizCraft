using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApp.Models;
using WebApp.Repositories;
using WebApp.Services;
using WebApp.ViewModels.Spill;

namespace WebApp.Controllers;

public class HomeController : Controller
{
    private readonly IProgressService _progressService;
    private readonly IQuizRepository _quizRepository;
    private readonly IFlashCardRepository _flashCardRepository;
    private readonly IFillInBlankRepository _fillInBlankRepository;
    private readonly ISortMatchRepository _sortMatchRepository;
    
    //Logger for writing information errors (eg. quiz results, exeptions)
    private readonly ILogger<HomeController> _logger;

    //Constructor
    public HomeController(
        IProgressService progressService,
        IQuizRepository quizRepository,
        IFlashCardRepository flashCardRepository,
        IFillInBlankRepository fillInBlankRepository,
        ISortMatchRepository sortMatchRepository,
        ILogger<HomeController> logger)
    {
        _progressService = progressService;
        _quizRepository = quizRepository;
        _flashCardRepository = flashCardRepository;
        _fillInBlankRepository = fillInBlankRepository;
        _sortMatchRepository = sortMatchRepository;
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Progress()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return View();
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            _logger.LogWarning("Authenticated user has no identity id when loading progress.");
            return Forbid();
        }

        try
        {
            return View(await _progressService.GetProgressAsync(userId));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load progress for user {UserId}.", userId);
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public async Task<IActionResult> Spill()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            var guestProgress = new ProgressViewModel
            {
                CurrentModule = 1,
                PassPercentage = 70,
                Modules = Enumerable.Range(1, 11)
                    .Select(module => new ModuleProgressItemViewModel { Module = module, Unlocked = module == 1 })
                    .ToList()
            };
            return View("~/Views/Home/Spill/Moduler.cshtml", guestProgress);
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            _logger.LogWarning("Authenticated user has no identity id when loading modules.");
            return Forbid();
        }

        try
        {
            var progress = await _progressService.GetProgressAsync(userId);
            return View("~/Views/Home/Spill/Moduler.cshtml", progress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load module progress for user {UserId}.", userId);
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public async Task<IActionResult> SpillModul(int module)
    {
        var accessFailure = await GetModuleAccessFailureAsync(module);
        if (accessFailure != null) return accessFailure;

        return View("~/Views/Home/Spill/Spill.cshtml", new GameSelectionViewModel
        {
            Module = module
        });
    }


    public async Task<IActionResult> Flashcards(int module)
    {
        var accessFailure = await GetModuleAccessFailureAsync(module);
        if (accessFailure != null) return accessFailure;

        var flashcards = await _flashCardRepository.GetByModuleAsync(module, 5);

        return View("~/Views/Home/Spill/Flashcards.cshtml", new FlashcardsGameViewModel
        {
            Module = module,
            Cards = flashcards.Select(flashcard => new FlashcardGameItemViewModel
            {
                Question = flashcard.Question,
                Answer = flashcard.Answer
            }).ToList()
        });
    }

    public async Task<IActionResult> FillInBlanks(int module)
    {
        var accessFailure = await GetModuleAccessFailureAsync(module);
        if (accessFailure != null) return accessFailure;

        var fillInBlanks = await _fillInBlankRepository.GetByModuleAsync(module, 5);

        var questions = fillInBlanks
            .Select(fillInBlank => new FillInBlankPlayViewModel
            {
                Question = fillInBlank.Question,
                CorrectAnswer = fillInBlank.Answer,
                Answers = [fillInBlank.Answer, fillInBlank.Alternative1, fillInBlank.Alternative2, fillInBlank.Alternative3]
            })
            .ToList();

        foreach (var question in questions)
        {
            Shuffle(question.Answers);
        }

        return View("~/Views/Home/Spill/FillInBlanks.cshtml", new FillInBlanksGameViewModel
        {
            Module = module,
            Questions = questions
        });
    }

    public async Task<IActionResult> SortMatch(int module)
    {
        var accessFailure = await GetModuleAccessFailureAsync(module);
        if (accessFailure != null) return accessFailure;

        var sortMatches = await _sortMatchRepository.GetByModuleAsync(module);
        var shuffledMatches = sortMatches.ToList();
        Shuffle(shuffledMatches);

        return View("~/Views/Home/Spill/SortMatch.cshtml", new SortMatchGameViewModel
        {
            Module = module,
            Pairs = sortMatches.Select(CreateSortMatchItem).ToList(),
            ShuffledPairs = shuffledMatches.Select(CreateSortMatchItem).ToList()
        });
    }


    public async Task<IActionResult> Quiz(int module)
    {
        var accessFailure = await GetModuleAccessFailureAsync(module);
        if (accessFailure != null) return accessFailure;

        var quizzes = await _quizRepository.GetByModuleAsync(module);

        Shuffle(quizzes);
        var model = new QuizPlayViewModel { Module = module };
        foreach (var quiz in quizzes.Take(5))
        {
            var question = new QuizPlayQuestionViewModel
            {
                Id = quiz.Id, // question Id used to check answer on the server
                Question = quiz.Question,
                Answers = [quiz.Answer, quiz.Alternative1, quiz.Alternative2, quiz.Alternative3]
            };

            Shuffle(question.Answers);
            model.Questions.Add(question);
        }

        return View("~/Views/Home/Spill/QuizGame.cshtml", model);
    }
        
    /// <summary>
    /// POST /Home/Quiz
    /// - Runs when the user clicks "Finish quiz"
    /// - Loads the questions that were shown from the db
    /// - Compares each answer with the correct answer;  unaswered questions are marked as wrong
    /// - Shows the result page with the score
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Quiz(
        int module,
        List<int>? questionIds,
        Dictionary<int, string?>? answers)
    {
        var accessFailure = await GetModuleAccessFailureAsync(module);
        if (accessFailure != null) return accessFailure;

        try
        {
            var userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                : null;
            if (User.Identity?.IsAuthenticated == true && string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogWarning("Authenticated user has no identity id when submitting a quiz.");
                return Forbid();
            }

            var result = await _progressService.SubmitQuizAsync(
                userId,
                module,
                questionIds ?? [],
                answers ?? new Dictionary<int, string?>());
            _logger.LogInformation("Quiz finished with score {Score}/{Total}.", result.Score, result.Total);
            return View("~/Views/Home/Spill/QuizResult.cshtml", result);
        }
        catch (QuizSubmissionException ex)
        {
            _logger.LogWarning("Invalid quiz submission for module {Module}: {Reason}", module, ex.Message);
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return View("~/Views/Home/Spill/QuizResult.cshtml", new QuizResultViewModel
            {
                Module = module,
                ErrorMessage = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while checking the quiz answers.");
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    private async Task<IActionResult?> GetModuleAccessFailureAsync(int module)
        {
            if (module is < 1 or > 11)
            {
                return NotFound();
            }

            if (User.Identity?.IsAuthenticated != true)
            {
                if (module == 1)
                {
                    return null;
                }

                _logger.LogInformation("Guest tried to access module {Module}; redirecting to login.", module);
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogWarning("Authenticated user has no identity id when accessing module {Module}.", module);
                return Forbid();
            }

            if (await _progressService.IsModuleUnlockedAsync(userId, module))
            {
                return null;
            }

            _logger.LogWarning("User {UserId} tried to access locked module {Module}.", userId, module);
            TempData["ModuleAccessError"] = "This module is locked. Pass the previous module quiz first.";
            return RedirectToAction(nameof(Spill));
    }

    private static void Shuffle<T>(IList<T> items)
    {
        for (var index = items.Count - 1; index > 0; index--)
        {
            var otherIndex = Random.Shared.Next(index + 1);
            (items[index], items[otherIndex]) = (items[otherIndex], items[index]);
        }

    }

    private static SortMatchGameItemViewModel CreateSortMatchItem(SortMatch item) => new()
    {
        Id = item.Id,
        Term = item.Term,
        Definition = item.Definition
    };

    [Authorize(Roles = Roles.Admin)]
    public IActionResult Admin()
    {
        return View("~/Views/Home/Admin/Admin.cshtml");
    }
    
    [Authorize(Roles = Roles.Admin)]
    public IActionResult AdministrerSpill()
    {
        return View("~/Views/Home/Admin/SpillAdmin.cshtml");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
