namespace WebApp.ViewModels.Spill;

public class FillInBlanksGameViewModel
{
    public int Module { get; set; }
    public List<FillInBlankPlayViewModel> Questions { get; set; } = [];
}
