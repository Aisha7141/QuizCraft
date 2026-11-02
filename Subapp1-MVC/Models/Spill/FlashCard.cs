using System;
using System.ComponentModel.DataAnnotations;
namespace WebApp.Models
{
    public class FlashCard
    {
        public int Id { get; set; }
        
        [Range(1, int.MaxValue)]
        public int Module { get; set; }
    
        [Required]
        public required string Question { get; set; }

        [Required]
        public required string Answer { get; set; }

    }
}