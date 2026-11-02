using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class FillInBlank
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

    }
}

