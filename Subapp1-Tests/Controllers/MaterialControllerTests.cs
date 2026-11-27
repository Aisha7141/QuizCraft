using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using WebApp.Controllers;
using WebApp.Models;
using WebApp.Repositories;
using WebApp.ViewModels.Materials;

namespace WebApp.Tests.Controllers
{
    // Unit tests for MaterialController.
    // The repository is mocked, so the tests never touch the real database.
    public class MaterialControllerTests
    {
        private readonly Mock<IMaterialRepository> _repoMock = new();

        // Creates the controller with either a guest or a logged-in user
        private MaterialController CreateController(bool loggedIn = false)
        {
            var identity = loggedIn
                ? new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "student") }, "TestAuth")
                : new ClaimsIdentity(); // no authentication type = guest

            return new MaterialController(_repoMock.Object, NullLogger<MaterialController>.Instance)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
                },
                Url = new Mock<IUrlHelper>().Object
            };
        }

        // A material to use as test data
        private static Material TestMaterial(int id = 1, int module = 1) => new()
        {
            Id = id,
            Module = module,
            Order = 1,
            Type = MaterialType.Lecture,
            Title = "Introduction (Quiz)",
            Url = "https://oslomet.instructure.com/courses/34659"
        };

                // ---------- Positive tests ----------

        // PT-01: A guest can open Lecture 1 and sees its materials
        [Fact]
        public async Task Index_GuestOpensLecture1_ReturnsViewWithMaterials()
        {
            // Arrange
            var materials = new List<Material> { TestMaterial(1), TestMaterial(2) };
            _repoMock.Setup(r => r.SearchAsync(1, null, null)).ReturnsAsync(materials);
            var controller = CreateController();

            // Act
            var result = await controller.Index(1);

            // Assert
            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<MaterialIndexViewModel>(view.Model);
            Assert.Equal(1, model.CurrentModule);
            Assert.Equal(2, model.Materials.Count);
        }

        // PT-02: A guest can open the FAQ (module 0)
        [Fact]
        public async Task Index_GuestOpensFaq_ReturnsView()
        {
            // Arrange
            _repoMock.Setup(r => r.SearchAsync(0, null, null))
                     .ReturnsAsync(new List<Material> { TestMaterial(1, module: 0) });
            var controller = CreateController();

            // Act
            var result = await controller.Index(0);

            // Assert
            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<MaterialIndexViewModel>(view.Model);
            Assert.Equal(0, model.CurrentModule);
        }

        // PT-03: A logged-in user can open a locked lecture (Lecture 5)
        [Fact]
        public async Task Index_LoggedInUserOpensLecture5_ReturnsView()
        {
            // Arrange
            _repoMock.Setup(r => r.SearchAsync(5, null, null)).ReturnsAsync(new List<Material>());
            var controller = CreateController(loggedIn: true);

            // Act
            var result = await controller.Index(5);

            // Assert
            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<MaterialIndexViewModel>(view.Model);
            Assert.Equal(5, model.CurrentModule);
        }

        // PT-04: Type filter and search text are sent to the repository and back to the view
        [Fact]
        public async Task Index_WithTypeAndSearch_PassesFiltersToRepository()
        {
            // Arrange
            _repoMock.Setup(r => r.SearchAsync(1, MaterialType.Demo, "hello"))
                     .ReturnsAsync(new List<Material> { TestMaterial() });
            var controller = CreateController();

            // Act
            var result = await controller.Index(1, MaterialType.Demo, "hello");

            // Assert
            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<MaterialIndexViewModel>(view.Model);
            Assert.Equal(MaterialType.Demo, model.Type);
            Assert.Equal("hello", model.Search);
            _repoMock.Verify(r => r.SearchAsync(1, MaterialType.Demo, "hello"), Times.Once);
        }

        // PT-05: Admin creates a valid material and is sent back to that lecture
        [Fact]
        public async Task Create_ValidForm_SavesAndRedirectsToLecture()
        {
            // Arrange
            var form = new MaterialFormViewModel
            {
                Module = 2,
                Order = 1,
                Title = "Shop MVC",
                Type = MaterialType.Demo,
                Url = "https://oslomet.instructure.com/courses/34659"
            };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Material>())).ReturnsAsync(true);
            var controller = CreateController(loggedIn: true);

            // Act
            var result = await controller.Create(form);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal(2, redirect.RouteValues!["module"]);
            _repoMock.Verify(r => r.CreateAsync(It.Is<Material>(m => m.Title == "Shop MVC" && m.Module == 2)), Times.Once);
        }

        [Fact]
        public async Task Edit_ValidForm_UpdatesAndRedirectsToLecture()
        {
            _repoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(TestMaterial(3));
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Material>())).ReturnsAsync(true);
            var form = new MaterialFormViewModel
            {
                Id = 3,
                Module = 2,
                Order = 4,
                Title = "Updated material",
                Type = MaterialType.Reading,
                Url = "https://example.com/reading"
            };

            var result = await CreateController(loggedIn: true).Edit(form);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(MaterialController.Index), redirect.ActionName);
            Assert.Equal(2, redirect.RouteValues!["module"]);
            _repoMock.Verify(r => r.UpdateAsync(It.Is<Material>(material =>
                material.Id == 3
                && material.Module == 2
                && material.Order == 4
                && material.Title == "Updated material")), Times.Once);
        }

        // PT-06: Admin deletes an existing material and is sent back to that lecture
        [Fact]
        public async Task DeleteConfirmed_ExistingId_DeletesAndRedirects()
        {
            // Arrange
            _repoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(TestMaterial(3, module: 2));
            _repoMock.Setup(r => r.DeleteAsync(3)).ReturnsAsync(true);
            var controller = CreateController(loggedIn: true);

            // Act
            var result = await controller.DeleteConfirmed(3);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal(2, redirect.RouteValues!["module"]);
            _repoMock.Verify(r => r.DeleteAsync(3), Times.Once);
        }

        // ---------- Negative tests ----------

        // NT-01: A guest who opens a locked lecture is sent to the login page
        [Fact]
        public async Task Index_GuestOpensLockedLecture_RedirectsToLogin()
        {
            // Arrange
            var controller = CreateController();

            // Act
            var result = await controller.Index(5);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Login", redirect.ActionName);
            Assert.Equal("Account", redirect.ControllerName);
            _repoMock.Verify(r => r.SearchAsync(It.IsAny<int>(), It.IsAny<MaterialType?>(), It.IsAny<string?>()), Times.Never);
        }

        // NT-02: A module number that is too high is sent back to Lecture 1
        [Fact]
        public async Task Index_ModuleTooHigh_RedirectsToLecture1()
        {
            // Arrange
            var controller = CreateController(loggedIn: true);

            // Act
            var result = await controller.Index(99);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal(1, redirect.RouteValues!["module"]);
        }

        // NT-03: A negative module number is sent back to Lecture 1
        [Fact]
        public async Task Index_NegativeModule_RedirectsToLecture1()
        {
            // Arrange
            var controller = CreateController(loggedIn: true);

            // Act
            var result = await controller.Index(-1);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(1, redirect.RouteValues!["module"]);
        }

        // NT-04: An invalid form (no title) shows the form again and saves nothing
        [Fact]
        public async Task Create_InvalidForm_ReturnsFormAndDoesNotSave()
        {
            // Arrange
            var form = new MaterialFormViewModel { Module = 1, Title = "", Url = "" };
            var controller = CreateController(loggedIn: true);
            controller.ModelState.AddModelError("Title", "Title is required.");

            // Act
            var result = await controller.Create(form);

            // Assert
            var view = Assert.IsType<ViewResult>(result);
            Assert.Equal("Form", view.ViewName);
            Assert.Same(form, view.Model);
            _repoMock.Verify(r => r.CreateAsync(It.IsAny<Material>()), Times.Never);
        }

        // NT-05: Editing a material that does not exist returns 404 Not Found
        [Fact]
        public async Task Edit_UnknownId_ReturnsNotFound()
        {
            // Arrange
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Material?)null);
            var controller = CreateController(loggedIn: true);

            // Act
            var result = await controller.Edit(99);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        // NT-06: Deleting a material that does not exist returns 404 and deletes nothing
        [Fact]
        public async Task DeleteConfirmed_UnknownId_ReturnsNotFound()
        {
            // Arrange
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Material?)null);
            var controller = CreateController(loggedIn: true);

            // Act
            var result = await controller.DeleteConfirmed(99);

            // Assert
            Assert.IsType<NotFoundResult>(result);
            _repoMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }
    }
}