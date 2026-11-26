using System.ComponentModel.DataAnnotations;
using WebApp.Models;

namespace WebApp.ViewModels.Spill
{
    public class QuizViewModel
    {
        public int Id { get; set; }

        [Range(1, 11)]
        public int Module { get; set; } = 1;
        
        [Required]
        public string Question { get; set; } = string.Empty;

        [Required]
        public string Answer { get; set; } = string.Empty;

        [Required]
        public string Alternative1 { get; set; } = string.Empty;

        [Required]
        public string Alternative2 { get; set; } = string.Empty;

        [Required]
        public string Alternative3 { get; set; } = string.Empty;

        [StringLength(500)]
        public string TagNames { get; set; } = string.Empty;

        public List<Quiz> Quizzes { get; set; } = [];
    }
}