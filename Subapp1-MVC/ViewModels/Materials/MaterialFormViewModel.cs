using System.ComponentModel.DataAnnotations;
using WebApp.Models;

namespace WebApp.ViewModels.Materials
{
    // Data for the admin form (create and edit a material)
    public class MaterialFormViewModel
    {
        // 0 when creating a new material
        public int Id { get; set; }

        [Range(0, 13, ErrorMessage = "Choose a lecture between 0 and 13.")]
        [Display(Name = "Lecture")]
        public int Module { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Order must be between 1 and 100.")]
        public int Order { get; set; } = 1;

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title can be at most 100 characters.")]
        public string Title { get; set; } = "";

        public MaterialType Type { get; set; } = MaterialType.Lecture;

        [Required(ErrorMessage = "Link is required.")]
        [Url(ErrorMessage = "Write a full link, starting with https://")]
        [Display(Name = "Link")]
        public string Url { get; set; } = "";

        [StringLength(300, ErrorMessage = "Description can be at most 300 characters.")]
        public string? Description { get; set; }
    }
}