namespace QuizCraft.Api.Services;

// All the numbers behind the game rules in one place, so the DTO validation,
// the services and the documentation agree.
public static class GameRules
{
    // Games exist for modules 1-11 (one per lecture). Materials also use 12-13 for extra sections.
    public const int MinModule = 1;
    public const int MaxModule = 11;
    public const int MaxMaterialModule = 13;

    // How many questions one round of a game shows.
    public const int QuestionsPerRound = 5;

    // A quiz attempt passes at 70 % or more. Passing module N unlocks module N + 1.
    public const int PassPercentage = 70;

    // Points are only awarded for the FIRST passing attempt of a module.
    public const int PointsPerCorrectAnswer = 10;
    public const int PerfectScoreBonus = 20;

    // Maximum number of answers accepted in one quiz submission.
    public const int MaxAnswersPerSubmission = 20;
}
