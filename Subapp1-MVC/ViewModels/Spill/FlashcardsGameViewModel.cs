namespace WebApp.ViewModels.Spill;

public class FlashcardsGameViewModel
{
    public int Module { get; set; }
    public List<FlashcardGameItemViewModel> Cards { get; set; } = [];
}

public class FlashcardGameItemViewModel
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}
