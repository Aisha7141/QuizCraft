using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuizCraft.Api.DTOs;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Models;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.Controllers;

// /api/auth - register, log in (returns a JWT) and "who am I".
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(UserManager<ApplicationUser> userManager, ITokenService tokenService, ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _logger = logger;
    }

    // POST /api/auth/register - creates a normal user and logs them in.
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        if (await _userManager.FindByNameAsync(dto.UserName) != null)
        {
            ModelState.AddModelError("userName", "That username is already taken.");
        }
        if (await _userManager.FindByEmailAsync(dto.Email) != null)
        {
            ModelState.AddModelError("email", "That email is already registered.");
        }
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var user = new ApplicationUser { UserName = dto.UserName.Trim(), Email = dto.Email.Trim() };
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            // Identity's own password rules etc. Shown next to the password field in the client.
            foreach (var error in result.Errors)
            {
                var field = error.Code.StartsWith("Password", StringComparison.Ordinal) ? "password" : "userName";
                ModelState.AddModelError(field, error.Description);
            }
            _logger.LogWarning("Registration failed for {UserName}: {Errors}",
                dto.UserName, string.Join(", ", result.Errors.Select(e => e.Code)));
            return ValidationProblem(ModelState);
        }

        await _userManager.AddToRoleAsync(user, Roles.User);
        _logger.LogInformation("New user {UserName} registered.", user.UserName);

        return Ok(await CreateAuthResponseAsync(user));
    }

    // POST /api/auth/login - accepts username or email.
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.UserName)
                   ?? await _userManager.FindByEmailAsync(dto.UserName);

        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            _logger.LogWarning("Failed login for {UserName}.", dto.UserName);
            // Same message for both cases, so nobody can find out which usernames exist.
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Login failed",
                detail: "Wrong username or password.");
        }

        _logger.LogInformation("User {UserName} logged in.", user.UserName);
        return Ok(await CreateAuthResponseAsync(user));
    }

    // GET /api/auth/me - the current user, read from the token.
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> Me()
    {
        var userId = User.GetUserId();
        var user = userId == null ? null : await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            _logger.LogWarning("Token was valid but user {UserId} no longer exists.", userId);
            return Unauthorized();
        }

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new UserDto(user.Id, user.UserName ?? string.Empty, user.Email, roles.ToList()));
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var (token, expiresAt) = _tokenService.CreateToken(user, roles);
        return new AuthResponseDto(token, expiresAt,
            new UserDto(user.Id, user.UserName ?? string.Empty, user.Email, roles.ToList()));
    }
}
