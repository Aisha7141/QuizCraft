using System.Security.Claims;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.Infrastructure;

public static class ClaimsPrincipalExtensions
{
    // The Identity user id from the JWT, or null for guests.
    public static string? GetUserId(this ClaimsPrincipal user) =>
        user.Identity?.IsAuthenticated == true ? user.FindFirstValue(TokenClaims.UserId) : null;
}
