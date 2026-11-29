namespace WebApp.ViewModels.Spill;

public class ProgressViewModel
{
    public int TotalPoints { get; set; }
    public int ModulesPassed { get; set; }
    public int PassPercentage { get; set; }
    public int ActivitiesCompleted { get; set; }
    public int CurrentModule { get; set; }
    public List<ModuleProgressItemViewModel> Modules { get; set; } = [];
    public List<QuizAttemptHistoryViewModel> Attempts { get; set; } = [];
}

public class ModuleProgressItemViewModel
{
    public int Module { get; set; }
    public int QuizQuestionCount { get; set; }
    public int Attempts { get; set; }
    public int BestPercentage { get; set; }
    public int Stars { get; set; }
    public bool Passed { get; set; }
    public bool Unlocked { get; set; }
    public int PointsEarned { get; set; }
}

public class QuizAttemptHistoryViewModel
{
    public int Id { get; set; }
    public int Module { get; set; }
    public int Score { get; set; }
    public int Total { get; set; }
    public int Percentage { get; set; }
    public bool Passed { get; set; }
    public int PointsAwarded { get; set; }
    public DateTime CompletedAt { get; set; }
}
