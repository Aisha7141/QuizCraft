namespace WebApp.ViewModels.Spill;

/// <summary>
/// Represents the result of one quiz question.
/// </summary>
public class QuizResultItem
{
    public string Question { get; set; } = string.Empty;

    public string? YourAnswer { get; set; }

    public string CorrectAnswer { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
}

/// <summary>
/// Represents the complete quiz result.
/// </summary>
public class QuizResultViewModel
{
    public int Module { get; set; }

    public List<QuizResultItem> Items { get; set; } = [];

    public int Score => Items.Count(item => item.IsCorrect);

    public int Total => Items.Count;

    public int Percentage { get; set; }

    public bool Passed { get; set; }

    public bool IsSaved { get; set; }

    public int PointsAwarded { get; set; }

    public bool FirstPass { get; set; }

    public bool NextModuleUnlocked { get; set; }

    public int PassPercentage { get; set; } = 70;

    public string? ErrorMessage { get; set; }
}