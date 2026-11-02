namespace QuizCraft.Api.DTOs;

public record ModuleProgressDto(
    int Module,
    int QuizQuestionCount,
    int Attempts,
    int BestPercentage,
    bool Passed,
    bool Unlocked,
    int PointsEarned);

public record ProgressDto(
    int TotalPoints,
    int ModulesPassed,
    int PassPercentage,
    List<ModuleProgressDto> Modules);

public record QuizAttemptDto(
    int Id,
    int Module,
    int Score,
    int Total,
    int Percentage,
    bool Passed,
    int PointsAwarded,
    DateTime CompletedAt);
