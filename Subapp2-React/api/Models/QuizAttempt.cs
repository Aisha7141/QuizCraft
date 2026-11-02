using System.ComponentModel.DataAnnotations;

namespace QuizCraft.Api.Models
{
    // One finished quiz for one user. Stored so we can calculate points, progress and which modules are unlocked.
    // UserId points to AspNetUsers in the Identity database. It is a plain string (no foreign key)
    // because users live in a separate database (ApplicationDbContext).
    public class QuizAttempt
    {
        public int Id { get; set; }

        [Required]
        [StringLength(450)]
        public required string UserId { get; set; }

        [Range(1, 11)]
        public int Module { get; set; }

        public int Score { get; set; }

        public int Total { get; set; }

        // 0-100, rounded down
        public int Percentage { get; set; }

        public bool Passed { get; set; }

        // Points are only given on the first passing attempt of a module, so this is 0 for most attempts.
        public int PointsAwarded { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    }
}
