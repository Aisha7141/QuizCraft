using System.ComponentModel.DataAnnotations;

namespace QuizCraft.Api.Models
{
    // The four kinds of material used on Canvas
    public enum MaterialType
    {
        Lecture,
        Demo,
        Reading,
        Info
    }

    // One learning resource for a module.
    // Modules 1-11 follow the lectures, 12-13 are the extra sections.
    public class Material
    {
        public int Id { get; set; }

        [Range(1, 13)]
        public int Module { get; set; }

        // Position in the list, so material show in the same order as on Canvas.
        [Range(1, 100)]
        public int Order { get; set; }

        [Required]
        [StringLength(100)]
        public required string Title { get; set; }

        public MaterialType Type { get; set; }

        [Required]
        [Url]
        public required string Url { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

    }
}
