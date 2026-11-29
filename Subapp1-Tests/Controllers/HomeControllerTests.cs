using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using WebApp.Controllers;
using WebApp.Repositories;
using WebApp.Services;
using WebApp.ViewModels.Spill;

namespace WebApp.Tests.Controllers;

public class HomeControllerTests
{
    [Fact]
    public async Task Spill_GuestCanOpenOnlyModuleOne()
    {
        var controller = new HomeController(
            Mock.Of<IProgressService>(),
            Mock.Of<IQuizRepository>(),
            Mock.Of<IFlashCardRepository>(),
            Mock.Of<IFillInBlankRepository>(),
            Mock.Of<ISortMatchRepository>(),
            NullLogger<HomeController>.Instance)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        var modulesResult = Assert.IsType<ViewResult>(await controller.Spill());
        var progress = Assert.IsType<ProgressViewModel>(modulesResult.Model);
        Assert.Equal(11, progress.Modules.Count);
        Assert.True(progress.Modules[0].Unlocked);
        Assert.All(progress.Modules.Skip(1), module => Assert.False(module.Unlocked));

        var moduleOneResult = Assert.IsType<ViewResult>(await controller.SpillModul(1));
        Assert.IsType<GameSelectionViewModel>(moduleOneResult.Model);

        await AssertRedirectsToLogin(controller.SpillModul(2));
        await AssertRedirectsToLogin(controller.Flashcards(2));
        await AssertRedirectsToLogin(controller.FillInBlanks(2));
        await AssertRedirectsToLogin(controller.SortMatch(2));
        await AssertRedirectsToLogin(controller.Quiz(2));
        await AssertRedirectsToLogin(controller.Quiz(2, [1], new Dictionary<int, string?>()));
    }

    private static async Task AssertRedirectsToLogin(Task<IActionResult> action)
    {
        var redirect = Assert.IsType<RedirectToActionResult>(await action);
        Assert.Equal("Login", redirect.ActionName);
        Assert.Equal("Account", redirect.ControllerName);
    }
}
