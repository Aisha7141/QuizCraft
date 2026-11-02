using System.ComponentModel.DataAnnotations;

namespace QuizCraft.Api.Models
{
    public class Quiz
    {
        public int Id { get; set; }

        public int Module { get; set; }

        [Required]
        public required string Question { get; set; }

        [Required]
        public required string Answer { get; set; }

        [Required]
        public required string Alternative1 { get; set; }

        [Required]
        public required string Alternative2 { get; set; }

        [Required]
        public required string Alternative3 { get; set; }

        // Many-to-many: a quiz question can have many tags, and a tag can be used on many questions.
        // EF Core creates the join table "QuizTag" automatically (see SpillDbContext.OnModelCreating).
        public List<Tag> Tags { get; set; } = new();
    }
}
