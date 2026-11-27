using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using WebApp.Controllers;
using WebApp.Models;
using WebApp.Repositories;
using WebApp.ViewModels.Spill;

namespace WebApp.Tests.Controllers;

public class AdminControllerTests
{
    private readonly Mock<IFlashCardRepository> _flashcardRepository = new();
    private readonly Mock<IQuizRepository> _quizRepository = new();

    private AdminController CreateController() => new(
        _flashcardRepository.Object,
        _quizRepository.Object,
        NullLogger<AdminController>.Instance);

    [Fact]
    public async Task CreateQuiz_ValidModel_SavesAndRedirects()
    {
        var tags = new List<Tag> { new() { Name = "mvc" } };
        _quizRepository
            .Setup(repository => repository.GetOrCreateTagsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(tags);
        _quizRepository
            .Setup(repository => repository.CreateAsync(It.IsAny<Quiz>()))
            .Returns(Task.CompletedTask);

        var result = await CreateController().CreateQuiz(ValidQuizModel());

        AssertRedirectToQuizAdmin(result);
        _quizRepository.Verify(repository => repository.CreateAsync(It.Is<Quiz>(quiz =>
            quiz.Module == 2
            && quiz.Question == "Question"
            && quiz.Answer == "Correct"
            && quiz.Tags.SequenceEqual(tags))), Times.Once);
    }

    [Fact]
    public async Task CreateQuiz_InvalidModel_DoesNotSave()
    {
        _quizRepository.Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(new List<Quiz>());
        var controller = CreateController();
        controller.ModelState.AddModelError(nameof(QuizViewModel.Question), "Question is required.");

        var result = await controller.CreateQuiz(ValidQuizModel());

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("~/Views/Home/Admin/Quiz/QuizAdmin.cshtml", view.ViewName);
        _quizRepository.Verify(repository => repository.CreateAsync(It.IsAny<Quiz>()), Times.Never);
    }

    [Fact]
    public async Task UpdateQuiz_ExistingQuiz_UpdatesAndRedirects()
    {
        var existing = new Quiz
        {
            Id = 7,
            Module = 1,
            Question = "Old question",
            Answer = "Old answer",
            Alternative1 = "Old alternative 1",
            Alternative2 = "Old alternative 2",
            Alternative3 = "Old alternative 3"
        };
        _quizRepository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync(existing);
        _quizRepository
            .Setup(repository => repository.GetOrCreateTagsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(new List<Tag>());
        _quizRepository
            .Setup(repository => repository.UpdateAsync(It.IsAny<Quiz>()))
            .Returns(Task.CompletedTask);

        var result = await CreateController().UpdateQuiz(ValidQuizModel(id: 7));

        AssertRedirectToQuizAdmin(result);
        _quizRepository.Verify(repository => repository.UpdateAsync(It.Is<Quiz>(quiz =>
            quiz.Id == 7
            && quiz.Module == 2
            && quiz.Question == "Question"
            && quiz.Answer == "Correct")), Times.Once);
    }

    [Fact]
    public async Task UpdateQuiz_UnknownId_ReturnsNotFound()
    {
        _quizRepository.Setup(repository => repository.GetByIdAsync(99))
            .ReturnsAsync((Quiz?)null);

        var result = await CreateController().UpdateQuiz(ValidQuizModel(id: 99));

        Assert.IsType<NotFoundResult>(result);
        _quizRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Quiz>()), Times.Never);
    }

    [Fact]
    public async Task DeleteQuizConfirmed_ExistingQuiz_DeletesAndRedirects()
    {
        _quizRepository.Setup(repository => repository.DeleteAsync(7)).ReturnsAsync(true);

        var result = await CreateController().DeleteQuizConfirmed(7);

        AssertRedirectToQuizAdmin(result);
    }

    [Fact]
    public async Task DeleteQuizConfirmed_UnknownId_ReturnsNotFound()
    {
        _quizRepository.Setup(repository => repository.DeleteAsync(99)).ReturnsAsync(false);

        var result = await CreateController().DeleteQuizConfirmed(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task CreateFlashcard_ValidModel_SavesAndRedirects()
    {
        _flashcardRepository
            .Setup(repository => repository.CreateAsync(It.IsAny<FlashCard>()))
            .Returns(Task.CompletedTask);

        var result = await CreateController().CreateFlashcard(ValidFlashcardModel());

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(AdminController.FlashAdmin), redirect.ActionName);
        _flashcardRepository.Verify(repository => repository.CreateAsync(It.Is<FlashCard>(flashcard =>
            flashcard.Module == 2
            && flashcard.Question == "Question"
            && flashcard.Answer == "Answer")), Times.Once);
    }

    [Fact]
    public async Task UpdateFlashcard_ExistingFlashcard_UpdatesAndRedirects()
    {
        _flashcardRepository
            .Setup(repository => repository.UpdateAsync(It.IsAny<FlashCard>()))
            .ReturnsAsync(true);

        var result = await CreateController().Update(ValidFlashcardModel(id: 7));

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(AdminController.FlashAdmin), redirect.ActionName);
        _flashcardRepository.Verify(repository => repository.UpdateAsync(It.Is<FlashCard>(flashcard =>
            flashcard.Id == 7
            && flashcard.Module == 2
            && flashcard.Question == "Question"
            && flashcard.Answer == "Answer")), Times.Once);
    }

    [Fact]
    public async Task DeleteFlashcard_ExistingFlashcard_DeletesAndRedirects()
    {
        _flashcardRepository.Setup(repository => repository.DeleteAsync(7)).ReturnsAsync(true);

        var result = await CreateController().DeleteConfirmed(7);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(AdminController.FlashAdmin), redirect.ActionName);
    }

    [Fact]
    public async Task DeleteFlashcard_UnknownId_ReturnsNotFound()
    {
        _flashcardRepository.Setup(repository => repository.DeleteAsync(99)).ReturnsAsync(false);

        var result = await CreateController().DeleteConfirmed(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void AdminController_RequiresAdminRole()
    {
        var authorize = typeof(AdminController).GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .Single();

        Assert.Equal("Admin", authorize.Roles);
    }

    private static QuizViewModel ValidQuizModel(int id = 0) => new()
    {
        Id = id,
        Module = 2,
        Question = "Question",
        Answer = "Correct",
        Alternative1 = "Alternative 1",
        Alternative2 = "Alternative 2",
        Alternative3 = "Alternative 3",
        TagNames = "mvc"
    };

    private static FlashcardAdminViewModel ValidFlashcardModel(int id = 0) => new()
    {
        Id = id,
        Module = 2,
        Question = "Question",
        Answer = "Answer"
    };

    private static void AssertRedirectToQuizAdmin(IActionResult result)
    {
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(AdminController.QuizAdmin), redirect.ActionName);
    }
}
