using System.ComponentModel.DataAnnotations;

namespace WebApp.Models;

public class Tag
{
    public int Id { get; set; }

    [Required]
    [StringLength(30, MinimumLength = 2)]
    public required string Name { get; set; }

    public virtual List<Quiz> Quizzes { get; set; } = [];
}
