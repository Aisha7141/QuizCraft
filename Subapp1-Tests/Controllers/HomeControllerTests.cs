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
    public async Task Spill_GuestCanSeeAndOpenAllModules()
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
        Assert.All(progress.Modules, module => Assert.True(module.Unlocked));

        var moduleResult = Assert.IsType<ViewResult>(await controller.SpillModul(2));
        Assert.IsType<GameSelectionViewModel>(moduleResult.Model);
    }
}
