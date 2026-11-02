using System.ComponentModel.DataAnnotations;
using WebApp.Models;

namespace WebApp.ViewModels.Spill
{
    public class FlashcardAdminViewModel
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int Module { get; set; } = 1;
        
        [Required]
        public string Question { get; set; } = string.Empty;

        [Required]
        public string Answer { get; set; } = string.Empty;

        public List<FlashCard> Flashcards { get; set; } = [];
    }
}