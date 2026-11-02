using System.ComponentModel.DataAnnotations;

namespace QuizCraft.Api.Models
{
    // A topic label such as "Routing" or "Razor". Used to group and filter quiz questions.
    // Tag <-> Quiz is the many-to-many relationship in the domain model.
    public class Tag
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public required string Name { get; set; }

        public List<Quiz> Quizzes { get; set; } = new();
    }
}
