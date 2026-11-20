using Microsoft.AspNetCore.Mvc;
using WebApp.Repositories;
using WebApp.ViewModels.Materials;
using WebApp.Models;

namespace WebApp.Controllers
{
    // Shows the learning materials page
    public class MaterialController : Controller
    {
        private readonly IMaterialRepository _materialRepository;
        private readonly ILogger<MaterialController> _logger;

        // Guests can see the FAQ (0) and Lecture 1. The rest needs login.
        private const int GuestOpenLectures = 1;

        public MaterialController(IMaterialRepository materialRepository, ILogger<MaterialController> logger)
        {
            _materialRepository = materialRepository;
            _logger = logger;
        }

        // GET: /Material?module=1&type=Demo&search=mvc
        public async Task<IActionResult> Index(int module = 1, MaterialType? type = null, string? search = null)
        {
            // Only modules 0-13 exist
            if (module < 0 || module > 13)
            {
                _logger.LogWarning("[MaterialController] Invalid module {Module} requested", module);
                return RedirectToAction(nameof(Index), new { module = 1 });
            }

            // Server-side check: guests cannot open locked lectures by typing the URL
            bool isLoggedIn = User.Identity?.IsAuthenticated == true;
            if (!isLoggedIn && module > GuestOpenLectures)
            {
                _logger.LogInformation("[MaterialController] Guest tried to open module {Module}, sent to login", module);
                return RedirectToAction("Login", "Account",
                    new { returnUrl = Url.Action(nameof(Index), new { module }) });
            }

            var materials = await _materialRepository.SearchAsync(module, type, search);

            var viewModel = new MaterialIndexViewModel
            {
                CurrentModule  = module,
                Materials = materials,
                Type = type,
                Search = search
            };


            return View(viewModel);
        }
    }

}