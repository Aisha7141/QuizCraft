using WebApp.Models;

namespace WebApp.ViewModels.Materials
{
    // Everything the Materials page needs to show one lecture
    public class MaterialIndexViewModel
    {
        // The lecture the user has selected (0-13)
        public int CurrentModule { get; set; } = 1;

        // The materials for that lecture, sorted like on Canvas
        public List<Material> Materials { get; set; } = [];

        // Selected type filter (null = All)
        public MaterialType? Type { get; set; }

        // Text the user searched for
        public string? Search { get; set; }
    }
}