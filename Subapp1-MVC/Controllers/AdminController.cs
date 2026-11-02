using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;   
using WebApp.Models;
using WebApp.ViewModels.Spill;

namespace WebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {

    // Declares a private read-only field for accessing the database.
        private readonly SpillDbContext _spillDbContext;

    // Declares a private read-only field for logging messages and errors.
        private readonly ILogger<AdminController> _logger;

        private const string FlashAdminView = "~/Views/Home/Admin/Flash/FlashAdmin.cshtml";
        private const string QuizAdminView = "~/Views/Home/Admin/Quiz/QuizAdmin.cshtml";
        private const string UpdateQuizView = "~/Views/Home/Admin/Quiz/UpdateQuiz.cshtml";
        private const string DeleteQuizView = "~/Views/Home/Admin/Quiz/DeleteQuiz.cshtml";
        private const string UpdateFlashView = "~/Views/Home/Admin/Flash/updateFLash.cshtml";
        private const string DeleteFlashView = "~/Views/Home/Admin/Flash/deleteFlash.cshtml";

    // Constructor that receives the database context and logger through dependency injection.
        public AdminController(
            SpillDbContext spillDbContext,
            ILogger<AdminController> logger)
        {
            _spillDbContext = spillDbContext;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("~/Views/Home/Admin/Admin.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> FlashAdmin()
        {
            _logger.LogInformation("Admin page for managing games was opened.");

            try
            {
                var model = new FlashcardAdminViewModel
                {
                    Flashcards = await _spillDbContext.Spill
                        .OrderBy(flashcard => flashcard.Module)
                        .ThenBy(flashcard => flashcard.Id)
                        .ToListAsync()
                };
                return View(FlashAdminView, model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while loading games.");
                return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }

        [HttpGet]
        public async Task<IActionResult> QuizAdmin()
        {
            try
            {
                var model = new QuizViewModel
                {
                    Quizzes = await _spillDbContext.Quiz
                        .OrderBy(quiz => quiz.Module)
                        .ThenBy(quiz => quiz.Id)
                        .ToListAsync()
                };

                return View(QuizAdminView, model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while loading quizzes.");
                return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateQuiz(QuizViewModel model)
        {
            if (ModelState.IsValid)
            {
                var quiz = new Quiz
                {
                    Module = model.Module,
                    Question = model.Question,
                    Answer = model.Answer,
                    Alternative1 = model.Alternative1,
                    Alternative2 = model.Alternative2,
                    Alternative3 = model.Alternative3
                };

                _spillDbContext.Quiz.Add(quiz);
                await _spillDbContext.SaveChangesAsync();
                return RedirectToAction(nameof(QuizAdmin));
            }

            model.Quizzes = await _spillDbContext.Quiz
                .OrderBy(quiz => quiz.Module)
                .ThenBy(quiz => quiz.Id)
                .ToListAsync();
            return View(QuizAdminView, model);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateQuiz(int id)
        {
            var quiz = await _spillDbContext.Quiz.FindAsync(id);
            if (quiz == null)
            {
                return NotFound();
            }

            var model = new QuizViewModel
            {
                Id = quiz.Id,
                Module = quiz.Module,
                Question = quiz.Question,
                Answer = quiz.Answer,
                Alternative1 = quiz.Alternative1,
                Alternative2 = quiz.Alternative2,
                Alternative3 = quiz.Alternative3
            };

            return View(UpdateQuizView, model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuiz(QuizViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdateQuizView, model);
            }

            var existing = await _spillDbContext.Quiz.FindAsync(model.Id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Module = model.Module;
            existing.Question = model.Question;
            existing.Answer = model.Answer;
            existing.Alternative1 = model.Alternative1;
            existing.Alternative2 = model.Alternative2;
            existing.Alternative3 = model.Alternative3;
            await _spillDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(QuizAdmin));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteQuiz(int id)
        {
            var quiz = await _spillDbContext.Quiz.FindAsync(id);
            if (quiz == null)
            {
                return NotFound();
            }

            return View(DeleteQuizView, quiz);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteQuizConfirmed(int id)
        {
            var quiz = await _spillDbContext.Quiz.FindAsync(id);
            if (quiz != null)
            {
                _spillDbContext.Quiz.Remove(quiz);
                await _spillDbContext.SaveChangesAsync();
            }

            return RedirectToAction(nameof(QuizAdmin));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFlashcard(FlashcardAdminViewModel model)
        {
            if (ModelState.IsValid)
            {
                var flashcard = new FlashCard   
                {
                    Module = model.Module,
                    Question = model.Question,
                    Answer = model.Answer
                };

                _spillDbContext.Spill.Add(flashcard);
                await _spillDbContext.SaveChangesAsync();
                return RedirectToAction(nameof(FlashAdmin));
            }

            model.Flashcards = await _spillDbContext.Spill
                .OrderBy(flashcard => flashcard.Module)
                .ThenBy(flashcard => flashcard.Id)
                .ToListAsync();
            return View(FlashAdminView, model);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var item = await _spillDbContext.Spill.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(UpdateFlashView, item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(FlashCard item)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdateFlashView, item);
            }

            var existing = await _spillDbContext.Spill.FindAsync(item.Id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Module = item.Module;
            existing.Question = item.Question;
            existing.Answer = item.Answer;
            await _spillDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(FlashAdmin));
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _spillDbContext.Spill.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(DeleteFlashView, item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var flashcard = await _spillDbContext.Spill.FindAsync(id);
            if (flashcard != null)
            {
                _spillDbContext.Spill.Remove(flashcard);
                await _spillDbContext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(FlashAdmin));
        }

     }
}
