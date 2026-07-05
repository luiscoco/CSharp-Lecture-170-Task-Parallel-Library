namespace TplExamples;

public sealed record TaskItem
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public int Priority { get; init; }
    public int EstimatedHours { get; init; }
    public bool IsCompleted { get; init; }
}

public sealed record TaskAnalysisResult(int TaskId, int Score, string Label);

public sealed record DashboardData(
    IReadOnlyList<TaskItem> Tasks,
    IReadOnlyList<string> Users,
    IReadOnlyDictionary<string, int> Metrics,
    IReadOnlyList<string> Notifications);

public sealed record ProviderResult(string ProviderName, string Data);

public sealed record ParallelComparison(
    int[] SequentialScores,
    int[] ParallelForScores,
    int[] ParallelForEachScores,
    TimeSpan SequentialElapsed,
    TimeSpan ParallelForElapsed,
    TimeSpan ParallelForEachElapsed);

public sealed record ParallelOptionsResult(int MaxDegreeOfParallelism, int MaxObservedConcurrency, TimeSpan Elapsed);

public sealed record RaceConditionResult(int Expected, int BrokenCounter, int InterlockedCounter, int LockedCounter, int NoSharedStateCounter);

public sealed record TaskJob(int Id, string Title);
