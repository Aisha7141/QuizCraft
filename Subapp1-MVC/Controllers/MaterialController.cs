using Microsoft.AspNetCore.Mvc;
using WebApp.Repositories;
using WebApp.ViewModels.Materials;

namespace WebApp.Controllers
{
    // Shows the learning materials page
    public class MaterialController : Controller
    {
        private readonly IMaterialRepository _materialRepository;
        private readonly ILogger<MaterialController> _logger;

        public MaterialController(IMaterialRepository materialRepository, ILogger<MaterialController> logger)
        {
            _materialRepository = materialRepository;
            _logger = logger;
        }

        // GET: /Material?module=1
        public async Task<IActionResult> Index(int module = 1)
        {
            var materials = await _materialRepository.GetByModuleAsync(module);

            var viewModel = new MaterialIndexViewModel
            {
                CurrentModule  = module,
                Materials = materials
            };


            return View(viewModel);
        }
    }

}