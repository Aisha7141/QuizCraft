namespace WebApp.ViewModels.Spill;

public class FillInBlankPlayViewModel
{
    public string Question { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public List<string> Answers { get; set; } = [];
}
