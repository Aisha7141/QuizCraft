using Microsoft.AspNetCore.Identity;

namespace QuizCraft.Api.Models; 

public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}