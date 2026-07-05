using TplExamples;

var tests = new (string Name, Func<Task> Run)[]
{
    ("Task<T> returns expected TaskItem", TaskItemIsReturnedAsync),
    ("Task.WhenAll returns dashboard data", WhenAllReturnsDashboardDataAsync),
    ("Task.WhenAny returns fastest provider", WhenAnyReturnsFastestProviderAsync),
    ("CancellationToken cancels import", CancellationCancelsImportAsync),
    ("Awaiting faulted task throws", FaultedTaskThrowsAsync),
    ("Task.WhenAll identifies failed tasks", WhenAllFailureInspectionAsync),
    ("Parallel.ForEach matches sequential", ParallelForEachMatchesSequential),
    ("Interlocked counter reaches expected count", InterlockedCounterReachesExpected),
    ("ConcurrentBag receives expected results", ConcurrentBagReceivesExpectedResults),
    ("PLINQ matches sequential LINQ", PlinqMatchesSequential),
    ("TaskCompletionSource wrapper returns result", TaskCompletionSourceReturnsResultAsync)
};

var failed = 0;

foreach (var test in tests)
{
    try
    {
        await test.Run();
        Console.WriteLine($"PASS: {test.Name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"FAIL: {test.Name}");
        Console.WriteLine($"      {ex.GetType().Name}: {ex.Message}");
    }
}

Console.WriteLine();
Console.WriteLine($"Passed: {tests.Length - failed}");
Console.WriteLine($"Failed: {failed}");

return failed == 0 ? 0 : 1;

static async Task TaskItemIsReturnedAsync()
{
    var item = await TaskFoundationDemo.CreateTaskItemAsync();

    AssertEqual(101, item.Id);
    AssertEqual("Review imported tasks", item.Title);
    AssertFalse(item.IsCompleted);
}

static async Task WhenAllReturnsDashboardDataAsync()
{
    var dashboard = await DashboardLoader.LoadDashboardWithWhenAllAsync();

    AssertEqual(4, dashboard.Tasks.Count);
    AssertEqual(3, dashboard.Users.Count);
    AssertTrue(dashboard.Metrics.ContainsKey("Open"));
    AssertEqual(2, dashboard.Notifications.Count);
}

static async Task WhenAnyReturnsFastestProviderAsync()
{
    var result = await ProviderRaceDemo.LoadFastestProviderAsync();

    AssertEqual("Secondary", result.ProviderName);
}

static async Task CancellationCancelsImportAsync()
{
    using var cts = new CancellationTokenSource();
    cts.Cancel();

    await AssertThrowsAsync<OperationCanceledException>(() => CancellationDemo.ImportTasksAsync(cts.Token));
}

static async Task FaultedTaskThrowsAsync()
{
    await AssertThrowsAsync<InvalidOperationException>(ExceptionHandlingDemo.ImportTasksAsync);
}

static async Task WhenAllFailureInspectionAsync()
{
    var failedTasks = await ExceptionHandlingDemo.CreateFailingWhenAllTasksAsync();

    AssertEqual(3, failedTasks.Length);
    AssertTrue(failedTasks.All(task => task.IsFaulted));
}

static Task ParallelForEachMatchesSequential()
{
    var comparison = ParallelLoopDemo.CompareScoring(taskCount: 250);

    AssertTrue(comparison.SequentialScores.SequenceEqual(comparison.ParallelForEachScores));
    return Task.CompletedTask;
}

static Task InterlockedCounterReachesExpected()
{
    var result = RaceConditionDemo.Run(count: 2_000);

    AssertEqual(result.Expected, result.InterlockedCounter);
    return Task.CompletedTask;
}

static Task ConcurrentBagReceivesExpectedResults()
{
    var tasks = SampleData.CreateTasks(250);
    var results = ConcurrentCollectionsDemo.AnalyzeWithConcurrentBag(tasks);

    AssertEqual(tasks.Count, results.Count);
    return Task.CompletedTask;
}

static Task PlinqMatchesSequential()
{
    var tasks = SampleData.CreateTasks(1_000);
    var sequential = PlinqDemo.RunSequential(tasks);
    var parallel = PlinqDemo.RunParallel(tasks);

    AssertTrue(sequential.SequenceEqual(parallel));
    return Task.CompletedTask;
}

static async Task TaskCompletionSourceReturnsResultAsync()
{
    var result = await TaskCompletionSourceDemo.GenerateReportAsync("Daily report");

    AssertEqual("Report 'Daily report' generated.", result);
}

static async Task AssertThrowsAsync<TException>(Func<Task> action)
    where TException : Exception
{
    try
    {
        await action();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
}

static void AssertEqual<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"Expected '{expected}', got '{actual}'.");
    }
}

static void AssertTrue(bool condition)
{
    if (!condition)
    {
        throw new InvalidOperationException("Expected condition to be true.");
    }
}

static void AssertFalse(bool condition)
{
    if (condition)
    {
        throw new InvalidOperationException("Expected condition to be false.");
    }
}
