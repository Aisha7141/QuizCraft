namespace WebApp.ViewModels.Spill;

public class QuizPlayViewModel
{
    public int Module { get; set; }

    public List<QuizPlayQuestionViewModel> Questions { get; set; } = [];
}

public class QuizPlayQuestionViewModel
{ 
    // Fixed ID
    public int Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public List<string> Answers { get; set; } = [];
}