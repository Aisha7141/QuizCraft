using System.ComponentModel.DataAnnotations;

namespace QuizCraft.Api.DTOs;

// Short form used inside QuizDto.
public record TagSummaryDto(int Id, string Name);

// Used by the tag list: includes how many quiz questions use the tag.
public record TagDto(int Id, string Name, int QuizCount);

// Body for POST /api/tags and PUT /api/tags/{id}
public class TagUpsertDto
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 30 characters.")]
    [RegularExpression(@"^[\p{L}0-9 #+.\-]+$", ErrorMessage = "Name can only contain letters, numbers, spaces and # + . -")]
    public string Name { get; set; } = string.Empty;
}
