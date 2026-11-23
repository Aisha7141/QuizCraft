using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;
using WebApp.ViewModels.Spill;

namespace WebApp.Controllers;

public class HomeController : Controller
{
    private readonly SpillDbContext _spillDbContext;
    
    //Logger for writing information errors (eg. quiz results, exeptions)
    private readonly ILogger<HomeController> _logger;

    //Constructor
    public HomeController(SpillDbContext spillDbContext, ILogger<HomeController> logger)
    {
        _spillDbContext = spillDbContext;
        _logger = logger;
        
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Progress()
{
    return View();
}

// All modules page shows the user's progress, so it needs login
[Authorize]
    public IActionResult Spill()
    {
        return View("~/Views/Home/Spill/Moduler.cshtml");
    }

    public IActionResult SpillModul(int module)
    {
        if (module < 1 || module > 11)
        {
            return NotFound();
        }


    // Guests can only play Module 1. The rest needs login (same rule as Materials).
    if (User.Identity?.IsAuthenticated != true && module > 1)
    {
        return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(SpillModul), new { module }) });
    }
    
    ViewBag.Module = module;

        return View("~/Views/Home/Spill/Spill.cshtml");
    }


    public async Task<IActionResult> Flashcards(int module)
    {
        var flashcards = await _spillDbContext.Spill
            .Where(flashcard => flashcard.Module == module)
            .OrderBy(flashcard => flashcard.Id)
            .Take(5)
            .ToListAsync();

        ViewBag.Module = module;

        return View("~/Views/Home/Spill/Flashcards.cshtml", flashcards);
    }

    public async Task<IActionResult> FillInBlanks(int module)
    {
        var fillInBlanks = await _spillDbContext.FillInBlanks
            .Where(fillInBlank => fillInBlank.Module == module)
            .OrderBy(fillInBlank => fillInBlank.Id)
            .Take(5)
            .ToListAsync();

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

        ViewBag.Module = module;

        return View("~/Views/Home/Spill/FillInBlanks.cshtml", questions);
    }

    public async Task<IActionResult> SortMatch(int module)
    {
        var sortMatches = await _spillDbContext.SortMatches
            .Where(sortMatch => sortMatch.Module == module)
            .OrderBy(sortMatch => sortMatch.Id)
            .ToListAsync();

        var shuffledMatches = sortMatches.ToList();
        Shuffle(shuffledMatches);

        ViewBag.Module = module;

        ViewBag.ShuffledMatches = shuffledMatches;

        return View("~/Views/Home/Spill/SortMatch.cshtml", sortMatches);
    }


    public async Task<IActionResult> Quiz(int module)
    {
        var quizzes = await _spillDbContext.Quiz
            .Where(quiz => quiz.Module == module)
            .ToListAsync();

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
    public async Task<IActionResult> Quiz(int module, List<int> questionIds, Dictionary<int, string> answers)
    {
        try
        {
            var quizzes = await _spillDbContext.Quiz
                .Where(quiz => questionIds.Contains(quiz.Id))
                .ToListAsync();

            var result = new QuizResultViewModel { Module = module };

            // Keep the same order as the questions were shown
            foreach (var id in questionIds)
            {
                var quiz = quizzes.FirstOrDefault(q => q.Id == id);
                if (quiz == null)
                {
                    continue; // The question may have been deleted by an admin in the meantime
                }

                answers.TryGetValue(id, out var yourAnswer);

                result.Items.Add(new QuizResultItem
                {
                    Question = quiz.Question,
                    YourAnswer = yourAnswer,
                    CorrectAnswer = quiz.Answer,
                    IsCorrect = yourAnswer == quiz.Answer
                });
            }

            _logger.LogInformation("Quiz finished with score {Score}/{Total}.", result.Score, result.Total);
            return View("~/Views/Home/Spill/QuizResult.cshtml", result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while checking the quiz answers.");
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
    

    private static void Shuffle<T>(IList<T> items)
    {
        for (var index = items.Count - 1; index > 0; index--)
        {
            var otherIndex = Random.Shared.Next(index + 1);
            (items[index], items[otherIndex]) = (items[otherIndex], items[index]);
        }
    }
    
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
