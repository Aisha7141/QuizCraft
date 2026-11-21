using Microsoft.AspNetCore.Mvc;
using WebApp.Repositories;
using WebApp.ViewModels.Materials;
using WebApp.Models;
using Microsoft.AspNetCore.Authorization;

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

        // ---------- Admin: create, edit and delete ----------

        // Copy a database material into the form
        private static MaterialFormViewModel ToForm(Material m) => new()
        {
            Id = m.Id,
            Module = m.Module,
            Order = m.Order,
            Title = m.Title,
            Type = m.Type,
            Url = m.Url,
            Description = m.Description
        };

        // Copy the form values into a database material
        private static void CopyToMaterial(MaterialFormViewModel form, Material m)
        {
            m.Module = form.Module;
            m.Order = form.Order;
            m.Title = form.Title;
            m.Type = form.Type;
            m.Url = form.Url;
            m.Description = form.Description;
        }

        // GET: /Material/Create?module=1
        [Authorize(Roles = Roles.Admin)]
        public IActionResult Create(int module = 1)
        {
            return View("Form", new MaterialFormViewModel { Module = module });
        }

        // POST: /Material/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Create(MaterialFormViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View("Form", form);
            }

            var material = new Material { Title = form.Title, Url = form.Url };
            CopyToMaterial(form, material);

            if (!await _materialRepository.CreateAsync(material))
            {
                ModelState.AddModelError(string.Empty, "Could not save the material. Please try again.");
                return View("Form", form);
            }

            _logger.LogInformation("[MaterialController] Admin created {Title} in module {Module}", material.Title, material.Module);
            return RedirectToAction(nameof(Index), new { module = material.Module });
        }

        
        // GET: /Material/Edit/5
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Edit(int id)
        {
            var material = await _materialRepository.GetByIdAsync(id);
            if (material == null)
            {
                _logger.LogWarning("[MaterialController] Edit: material {Id} not found", id);
                return NotFound();
            }

            return View("Form", ToForm(material));
        }

        // POST: /Material/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Edit(MaterialFormViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View("Form", form);
            }

            var material = await _materialRepository.GetByIdAsync(form.Id);
            if (material == null)
            {
                _logger.LogWarning("[MaterialController] Edit: material {Id} not found", form.Id);
                return NotFound();
            }

            CopyToMaterial(form, material);

            if (!await _materialRepository.UpdateAsync(material))
            {
                ModelState.AddModelError(string.Empty, "Could not save the changes. Please try again.");
                return View("Form", form);
            }

            _logger.LogInformation("[MaterialController] Admin updated material {Id}", material.Id);
            return RedirectToAction(nameof(Index), new { module = material.Module });
        }

        
        // GET: /Material/Delete/5  (asks "Are you sure?")
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var material = await _materialRepository.GetByIdAsync(id);
            if (material == null)
            {
                _logger.LogWarning("[MaterialController] Delete: material {Id} not found", id);
                return NotFound();
            }

            return View(ToForm(material));
        }

        // POST: /Material/Delete/5  (deletes after the admin confirms)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var material = await _materialRepository.GetByIdAsync(id);
            if (material == null)
            {
                _logger.LogWarning("[MaterialController] Delete: material {Id} not found", id);
                return NotFound();
            }

            int module = material.Module;

            if (!await _materialRepository.DeleteAsync(id))
            {
                _logger.LogError("[MaterialController] Could not delete material {Id}", id);
                ModelState.AddModelError(string.Empty, "Could not delete the material. Please try again.");
                return View("Delete", ToForm(material));
            }

            _logger.LogInformation("[MaterialController] Admin deleted material {Id}", id);
            return RedirectToAction(nameof(Index), new { module });
        }


    }

}