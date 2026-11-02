using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Data; 

namespace WebApp.Controllers; 

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // ---------- LOGIN ----------

    // GET: /Account/Login
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToHome();
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // POST: /Account/Login
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Checks the hashed password, and locks the account for a while
        // after too many wrong attempts (lockoutOnFailure: true)
        var result = await _signInManager.PasswordSignInAsync(
            model.Username, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty,
                "Too many attempts! Your account is locked for a few minutes. ⏳");
            return View(model);
        }

        if (!result.Succeeded)
        {
            // Same message for wrong username and wrong password,
            // so nobody can find out which usernames exist
            ModelState.AddModelError(string.Empty, "Wrong username or password.");
            return View(model);
        }

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        // User is signed in, but the User principal on this request isn't updated yet,
        // so look up the roles directly
        var user = await _userManager.FindByNameAsync(model.Username);
        if (user != null && await _userManager.IsInRoleAsync(user, Roles.Admin))
        {
            // TODO: change "Admin"/"Index" to match your dashboard's controller/action
            return RedirectToAction("Index", "Admin");
        }

        return RedirectToAction("Index", "Home");
    }

    // ---------- REGISTER ----------

    // GET: /Account/Register
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToHome();
        }

        return View(new RegisterViewModel());
    }

    // POST: /Account/Register
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Username,
            Email = model.Email
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            // e.g. "Username 'x' is already taken." or password rule failures
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        // Everyone who registers is a normal user. Admins are made by
        // the seeder or by another admin - never through this form.
        await _userManager.AddToRoleAsync(user, Roles.User);

        await _signInManager.SignInAsync(user, isPersistent: false);

        TempData["Welcome"] = $"Welcome, {user.UserName}! Your adventure begins now 🎉";
        return RedirectToAction("Index", "Home");
    }

    // ---------- LOGOUT ----------

    // POST: /Account/Logout  (POST so a link/image on another site can't log you out)
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // ---------- ACCESS DENIED ----------

    // Shown when a logged-in user opens a page their role doesn't allow
    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectToHome()
    {
        return User.IsInRole(Roles.Admin)
            ? RedirectToAction("Index", "Admin")
            : RedirectToAction("Index", "Home");
    }
}