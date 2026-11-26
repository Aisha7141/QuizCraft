using System.ComponentModel.DataAnnotations;

namespace WebApp.Models;

public class QuizAttempt
{
    public int Id { get; set; }

    [Required]
    public required string UserId { get; set; }

    [Range(1, 11)]
    public int Module { get; set; }

    [Range(0, 20)]
    public int Score { get; set; }

    [Range(1, 20)]
    public int Total { get; set; }

    [Range(0, 100)]
    public int Percentage { get; set; }

    public bool Passed { get; set; }

    [Range(0, 220)]
    public int PointsAwarded { get; set; }

    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}
