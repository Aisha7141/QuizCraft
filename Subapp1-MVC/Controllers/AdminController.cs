using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;   
using WebApp.Models;
using WebApp.Repositories;
using WebApp.ViewModels.Spill;

namespace WebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {

    // Declares a private read-only field for accessing the database.
        private readonly SpillDbContext _spillDbContext;
        private readonly IQuizRepository _quizRepository;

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
            IQuizRepository quizRepository,
            ILogger<AdminController> logger)
        {
            _spillDbContext = spillDbContext;
            _quizRepository = quizRepository;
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
                    Quizzes = await _quizRepository.GetAllAsync()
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
            ValidateTagNames(model.TagNames);
            if (ModelState.IsValid)
            {
                var quiz = new Quiz
                {
                    Module = model.Module,
                    Question = model.Question,
                    Answer = model.Answer,
                    Alternative1 = model.Alternative1,
                    Alternative2 = model.Alternative2,
                    Alternative3 = model.Alternative3,
                    Tags = await ResolveTagsAsync(model.TagNames)
                };

                await _quizRepository.CreateAsync(quiz);
                return RedirectToAction(nameof(QuizAdmin));
            }

            model.Quizzes = await _quizRepository.GetAllAsync();
            return View(QuizAdminView, model);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateQuiz(int id)
        {
            var quiz = await _quizRepository.GetByIdAsync(id);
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
                Alternative3 = quiz.Alternative3,
                TagNames = string.Join(", ", quiz.Tags.Select(tag => tag.Name))
            };

            return View(UpdateQuizView, model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuiz(QuizViewModel model)
        {
            ValidateTagNames(model.TagNames);
            if (!ModelState.IsValid)
            {
                return View(UpdateQuizView, model);
            }

            var existing = await _quizRepository.GetByIdAsync(model.Id);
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
            existing.Tags = await ResolveTagsAsync(model.TagNames);
            await _quizRepository.UpdateAsync(existing);
            return RedirectToAction(nameof(QuizAdmin));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteQuiz(int id)
        {
            var quiz = await _quizRepository.GetByIdAsync(id);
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
            if (!await _quizRepository.DeleteAsync(id))
            {
                _logger.LogWarning("Quiz question {QuizId} was not found for deletion.", id);
            }

            return RedirectToAction(nameof(QuizAdmin));
        }

        private async Task<List<Tag>> ResolveTagsAsync(string? tagNames)
        {
            var names = (tagNames ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase);
            return await _quizRepository.GetOrCreateTagsAsync(names);
        }

        private void ValidateTagNames(string? tagNames)
        {
            if ((tagNames ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Any(name => name.Length > 30))
            {
                ModelState.AddModelError(
                    nameof(QuizViewModel.TagNames),
                    "Each tag must be 30 characters or fewer.");
            }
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
