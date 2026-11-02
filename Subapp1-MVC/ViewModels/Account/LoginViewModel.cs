using System.ComponentModel.DataAnnotations;

namespace WebApp.Models; // TODO: change to your project's namespace

public class LoginViewModel
{
    [Required(ErrorMessage = "Please enter your username")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your password")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    // Where to send the user after a successful login
    public string? ReturnUrl { get; set; }
}