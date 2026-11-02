using System.ComponentModel.DataAnnotations;

namespace QuizCraft.Api.Models
{
    public class SortMatch
    {
        public int Id { get; set; }

        public int Module { get; set; }

        [Required]
        public required string Term { get; set; }

        [Required]
        public required string Definition { get; set; }
    }
}
