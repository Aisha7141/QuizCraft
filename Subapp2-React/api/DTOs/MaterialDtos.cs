using System.ComponentModel.DataAnnotations;
using QuizCraft.Api.Models;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.DTOs;

public record MaterialDto(int Id, int Module, int Order, string Title, MaterialType Type, string Url, string? Description);

// Body for POST /api/materials and PUT /api/materials/{id}
public class MaterialUpsertDto
{
    [Range(GameRules.MinModule, GameRules.MaxMaterialModule, ErrorMessage = "Module must be between 1 and 13.")]
    public int Module { get; set; }

    [Range(1, 100, ErrorMessage = "Order must be between 1 and 100.")]
    public int Order { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(100, ErrorMessage = "Title can be at most 100 characters.")]
    public string Title { get; set; } = string.Empty;

    // Sent as text: "Lecture", "Demo", "Reading" or "Info".
    [EnumDataType(typeof(MaterialType), ErrorMessage = "Type must be Lecture, Demo, Reading or Info.")]
    public MaterialType Type { get; set; }

    [Required(ErrorMessage = "Url is required.")]
    [Url(ErrorMessage = "Url must be a full web address starting with http:// or https://.")]
    [StringLength(500)]
    public string Url { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Description can be at most 300 characters.")]
    public string? Description { get; set; }
}
