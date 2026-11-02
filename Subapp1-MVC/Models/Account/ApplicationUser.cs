using Microsoft.AspNetCore.Identity;

namespace WebApp.Models; 

public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}