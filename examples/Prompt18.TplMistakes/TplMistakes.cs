using TplExamples;

public static class TplMistakes
{
    public static async Task RunAsync()
    {
        Console.WriteLine("Prompt 18 - TPL anti-patterns");

        await ConfusingTaskWithThreadAsync();
        await PreferAsyncIoOverTaskRunAsync();
        await AvoidBlockingOnAsyncCodeAsync();
        await ObserveFireAndForgetFailuresAsync();
        await AvoidParallelForEachForAsyncIoAsync();
        FixSharedVariables();
        FixConcurrentCollections();
        await ObserveCancellationAsync();
        await TreatCancellationSeparatelyAsync();
        MeasureBeforeClaimingPerformance();
    }

    private static async Task ConfusingTaskWithThreadAsync()
    {
        // Wrong idea: "one Task always equals one Thread."
        // Correct: Task represents an operation. The scheduler decides how work runs.
        await Task.Delay(25);
        Console.WriteLine("Task is an operation, not a dedicated thread.");
    }

    private static async Task PreferAsyncIoOverTaskRunAsync()
    {
        // Wrong:
        // await Task.Run(() => File.ReadAllText("tasks.json"));
        // Correct for naturally asynchronous I/O:
        await Task.Delay(25);
        Console.WriteLine("Use naturally async APIs for I/O.");
    }

    private static async Task AvoidBlockingOnAsyncCodeAsync()
    {
        // Wrong:
        // var item = TaskFoundationDemo.CreateTaskItemAsync().Result;
        // Correct:
        var item = await TaskFoundationDemo.CreateTaskItemAsync();
        Console.WriteLine($"Awaited item: {item.Title}");
    }

    private static async Task ObserveFireAndForgetFailuresAsync()
    {
        // Wrong:
        // _ = ExceptionHandlingDemo.ImportTasksAsync();
        // Correct: keep and observe the Task.
        try
        {
            await ExceptionHandlingDemo.ImportTasksAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Observed failure: {ex.Message}");
        }
    }

    private static async Task AvoidParallelForEachForAsyncIoAsync()
    {
        // Wrong:
        // Parallel.ForEach(tasks, async task => await SaveTaskAsync(task));
        // Correct for async I/O: create tasks and await Task.WhenAll.
        var saves = SampleData.CreateTasks(3).Select(_ => Task.Delay(25));
        await Task.WhenAll(saves);
        Console.WriteLine("Used Task.WhenAll for async I/O-style work.");
    }

    private static void FixSharedVariables()
    {
        // Wrong:
        // Parallel.ForEach(items, _ => count++);
        // Correct:
        var count = 0;
        Parallel.ForEach(Enumerable.Range(1, 100), _ => Interlocked.Increment(ref count));
        Console.WriteLine($"Synchronized counter: {count}");
    }

    private static void FixConcurrentCollections()
    {
        // Wrong:
        // var results = new List<TaskAnalysisResult>();
        // Parallel.ForEach(tasks, task => results.Add(Analyze(task)));
        // Correct:
        var tasks = SampleData.CreateTasks(100);
        var results = ConcurrentCollectionsDemo.AnalyzeWithConcurrentBag(tasks);
        Console.WriteLine($"Concurrent results: {results.Count}");
    }

    private static async Task ObserveCancellationAsync()
    {
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(30);

        try
        {
            await CancellationDemo.ImportTasksAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Cancellation token was observed.");
        }
    }

    private static async Task TreatCancellationSeparatelyAsync()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        try
        {
            await CancellationDemo.ImportTasksAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Cancellation is an expected outcome, not a critical failure.");
        }
    }

    private static void MeasureBeforeClaimingPerformance()
    {
        // Wrong: "Parallel is always faster."
        // Correct: measure on the target workload and machine.
        var comparison = ParallelLoopDemo.CompareScoring(taskCount: 500);
        Console.WriteLine($"Measured sequential: {comparison.SequentialElapsed.TotalMilliseconds:N0} ms");
        Console.WriteLine($"Measured Parallel.ForEach: {comparison.ParallelForEachElapsed.TotalMilliseconds:N0} ms");
    }
}
