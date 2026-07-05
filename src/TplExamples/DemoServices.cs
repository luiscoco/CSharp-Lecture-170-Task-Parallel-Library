using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Channels;

namespace TplExamples;

public static class TaskFoundationDemo
{
    public static async Task RunBackgroundOperationAsync()
    {
        // Task represents an operation. It is not the same thing as a dedicated Thread.
        await Task.Delay(75);
    }

    public static async Task<TaskItem> CreateTaskItemAsync()
    {
        // Task<T> represents an operation that returns a value when it completes.
        await Task.Delay(75);

        return new TaskItem
        {
            Id = 101,
            Title = "Review imported tasks",
            Priority = 4,
            EstimatedHours = 2,
            IsCompleted = false
        };
    }
}

public static class TaskRunThreadPoolDemo
{
    public static int CalculateReportScore(IEnumerable<TaskItem> tasks)
    {
        // Moderate CPU-bound work for teaching. In real code, measure before parallelizing.
        var score = 0;

        foreach (var task in tasks)
        {
            for (var i = 0; i < 10_000; i++)
            {
                score += ((task.Priority * task.EstimatedHours) + i) % 11;
            }
        }

        return score;
    }
}

public static class DashboardLoader
{
    public static async Task<IReadOnlyList<TaskItem>> LoadTasksAsync()
    {
        await Task.Delay(250);
        return SampleData.CreateTasks(4);
    }

    public static async Task<IReadOnlyList<string>> LoadUsersAsync()
    {
        await Task.Delay(200);
        return ["Ava", "Ben", "Cora"];
    }

    public static async Task<IReadOnlyDictionary<string, int>> LoadMetricsAsync()
    {
        await Task.Delay(300);
        return new Dictionary<string, int>
        {
            ["Open"] = 8,
            ["Completed"] = 4
        };
    }

    public static async Task<IReadOnlyList<string>> LoadNotificationsAsync()
    {
        await Task.Delay(150);
        return ["2 tasks are overdue", "1 report is ready"];
    }

    public static async Task<DashboardData> LoadDashboardSequentialAsync()
    {
        // Sequential await is correct when later operations depend on earlier results.
        var tasks = await LoadTasksAsync();
        var users = await LoadUsersAsync();
        var metrics = await LoadMetricsAsync();
        var notifications = await LoadNotificationsAsync();

        return new DashboardData(tasks, users, metrics, notifications);
    }

    public static async Task<DashboardData> LoadDashboardWithWhenAllAsync()
    {
        // Task.WhenAll composes independent tasks and does not block the calling thread.
        var tasksTask = LoadTasksAsync();
        var usersTask = LoadUsersAsync();
        var metricsTask = LoadMetricsAsync();
        var notificationsTask = LoadNotificationsAsync();

        await Task.WhenAll(tasksTask, usersTask, metricsTask, notificationsTask);

        return new DashboardData(
            await tasksTask,
            await usersTask,
            await metricsTask,
            await notificationsTask);
    }
}

public static class ProviderRaceDemo
{
    public static async Task<ProviderResult> LoadFromPrimaryProviderAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(350, cancellationToken);
        return new ProviderResult("Primary", "Primary dashboard data");
    }

    public static async Task<ProviderResult> LoadFromSecondaryProviderAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(150, cancellationToken);
        return new ProviderResult("Secondary", "Secondary dashboard data");
    }

    public static async Task<ProviderResult> LoadFromBackupProviderAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(250, cancellationToken);
        return new ProviderResult("Backup", "Backup dashboard data");
    }

    public static async Task<ProviderResult> LoadFastestProviderAsync()
    {
        using var cts = new CancellationTokenSource();

        var tasks = new[]
        {
            LoadFromPrimaryProviderAsync(cts.Token),
            LoadFromSecondaryProviderAsync(cts.Token),
            LoadFromBackupProviderAsync(cts.Token)
        };

        // Task.WhenAny returns the task that completed first. The returned task still must be awaited.
        var winnerTask = await Task.WhenAny(tasks);
        var winner = await winnerTask;

        cts.Cancel();

        foreach (var task in tasks.Where(task => task != winnerTask))
        {
            try
            {
                await task;
            }
            catch (OperationCanceledException)
            {
                // Losing tasks may continue unless they observe cancellation.
            }
        }

        return winner;
    }
}

public static class ContinuationDemo
{
    public static async Task<string> RunWithAsyncAwaitAsync(bool shouldFail = false)
    {
        try
        {
            var task = await LoadWorkflowTaskAsync(shouldFail);
            Validate(task);
            return Format(task);
        }
        catch (Exception ex)
        {
            return $"async/await handled: {ex.Message}";
        }
    }

    public static Task<string> RunWithContinueWithAsync(bool shouldFail = false)
    {
        // ContinueWith is lower-level TPL continuation style. Scheduling and exception handling are more verbose.
        return LoadWorkflowTaskAsync(shouldFail)
            .ContinueWith(loadTask =>
            {
                if (loadTask.IsFaulted)
                {
                    return $"ContinueWith handled: {loadTask.Exception!.GetBaseException().Message}";
                }

                try
                {
                    Validate(loadTask.Result);
                    return Format(loadTask.Result);
                }
                catch (Exception ex)
                {
                    return $"ContinueWith handled: {ex.Message}";
                }
            }, TaskScheduler.Default);
    }

    private static async Task<TaskItem> LoadWorkflowTaskAsync(bool shouldFail)
    {
        await Task.Delay(75);

        if (shouldFail)
        {
            throw new InvalidOperationException("Task data could not be loaded.");
        }

        return new TaskItem { Id = 7, Title = "Validate workflow", Priority = 3, EstimatedHours = 2 };
    }

    private static void Validate(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            throw new InvalidOperationException("Task title is required.");
        }
    }

    private static string Format(TaskItem task) => $"Formatted task: {task.Title} (Priority {task.Priority})";
}

public static class CancellationDemo
{
    public static async Task ImportTasksAsync(CancellationToken cancellationToken)
    {
        // TPL cancellation is cooperative: the caller requests cancellation and the operation observes the token.
        for (var step = 1; step <= 5; step++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(150, cancellationToken);
        }
    }
}

public static class ExceptionHandlingDemo
{
    public static async Task ImportTasksAsync()
    {
        await Task.Delay(75);
        throw new InvalidOperationException("Import failed because the source file was invalid.");
    }

    public static Task RunFailingTaskRunAsync()
    {
        return Task.Run(() => throw new InvalidOperationException("Background calculation failed."));
    }

    public static async Task<Task[]> CreateFailingWhenAllTasksAsync()
    {
        var tasks = new[]
        {
            FailAfterDelayAsync("Task feed unavailable", 50),
            FailAfterDelayAsync("User feed unavailable", 80),
            FailAfterDelayAsync("Metric feed unavailable", 30)
        };

        try
        {
            await Task.WhenAll(tasks);
        }
        catch
        {
            // Task.WhenAll may involve multiple failures. Inspect individual tasks for diagnostics.
        }

        return tasks;
    }

    private static async Task FailAfterDelayAsync(string message, int delayMs)
    {
        await Task.Delay(delayMs);
        throw new InvalidOperationException(message);
    }
}

public static class ParallelLoopDemo
{
    public static ParallelComparison CompareScoring(int taskCount = 2_000)
    {
        var tasks = SampleData.CreateTasks(taskCount);

        var stopwatch = Stopwatch.StartNew();
        var sequential = tasks.Select(CalculateScore).ToArray();
        stopwatch.Stop();
        var sequentialElapsed = stopwatch.Elapsed;

        var parallelFor = new int[tasks.Count];
        stopwatch.Restart();
        Parallel.For(0, tasks.Count, i => parallelFor[i] = CalculateScore(tasks[i]));
        stopwatch.Stop();
        var parallelForElapsed = stopwatch.Elapsed;

        var parallelForEach = new int[tasks.Count];
        stopwatch.Restart();
        Parallel.ForEach(tasks.Select((item, index) => (item, index)), pair =>
        {
            parallelForEach[pair.index] = CalculateScore(pair.item);
        });
        stopwatch.Stop();

        return new ParallelComparison(sequential, parallelFor, parallelForEach, sequentialElapsed, parallelForElapsed, stopwatch.Elapsed);
    }

    public static int CalculateScore(TaskItem task)
    {
        var score = 0;

        for (var i = 0; i < 4_000; i++)
        {
            score += ((task.Priority * 17) + (task.EstimatedHours * 13) + i) % 23;
        }

        return score;
    }
}

public static class ParallelOptionsDemo
{
    public static ParallelOptionsResult Run(int maxDegreeOfParallelism, int taskCount = 250)
    {
        var tasks = SampleData.CreateTasks(taskCount);
        var options = new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism };
        var currentConcurrency = 0;
        var maxObservedConcurrency = 0;

        var stopwatch = Stopwatch.StartNew();

        Parallel.ForEach(tasks, options, task =>
        {
            var now = Interlocked.Increment(ref currentConcurrency);
            UpdateMax(ref maxObservedConcurrency, now);

            _ = ParallelLoopDemo.CalculateScore(task);

            Interlocked.Decrement(ref currentConcurrency);
        });

        stopwatch.Stop();

        return new ParallelOptionsResult(maxDegreeOfParallelism, maxObservedConcurrency, stopwatch.Elapsed);
    }

    private static void UpdateMax(ref int target, int value)
    {
        int initialValue;
        do
        {
            initialValue = target;
            if (value <= initialValue)
            {
                return;
            }
        }
        while (Interlocked.CompareExchange(ref target, value, initialValue) != initialValue);
    }
}

public static class RaceConditionDemo
{
    public static RaceConditionResult Run(int count = 20_000)
    {
        var reports = Enumerable.Range(1, count).ToArray();

        var brokenCounter = 0;
        Parallel.ForEach(reports, _ => brokenCounter++);

        var interlockedCounter = 0;
        Parallel.ForEach(reports, _ => Interlocked.Increment(ref interlockedCounter));

        var lockedCounter = 0;
        var gate = new object();
        Parallel.ForEach(reports, _ =>
        {
            lock (gate)
            {
                lockedCounter++;
            }
        });

        // Avoiding shared mutable state is often cleaner: each iteration produces a value, then LINQ sums it.
        var noSharedStateCounter = reports.AsParallel().Select(_ => 1).Sum();

        return new RaceConditionResult(count, brokenCounter, interlockedCounter, lockedCounter, noSharedStateCounter);
    }
}

public static class ConcurrentCollectionsDemo
{
    public static IReadOnlyList<TaskAnalysisResult> AnalyzeWithConcurrentBag(IReadOnlyList<TaskItem> tasks)
    {
        var results = new ConcurrentBag<TaskAnalysisResult>();

        Parallel.ForEach(tasks, task =>
        {
            results.Add(Analyze(task));
        });

        return results.OrderBy(result => result.TaskId).ToArray();
    }

    public static IReadOnlyList<TaskAnalysisResult> AnalyzeWithPreallocatedArray(IReadOnlyList<TaskItem> tasks)
    {
        var results = new TaskAnalysisResult[tasks.Count];

        Parallel.For(0, tasks.Count, i =>
        {
            results[i] = Analyze(tasks[i]);
        });

        return results;
    }

    public static TaskAnalysisResult Analyze(TaskItem task)
    {
        var score = ParallelLoopDemo.CalculateScore(task);
        var label = score > 40_000 ? "High" : "Normal";
        return new TaskAnalysisResult(task.Id, score, label);
    }
}

public static class PlinqDemo
{
    public static IReadOnlyList<TaskAnalysisResult> RunSequential(IReadOnlyList<TaskItem> tasks)
    {
        return tasks
            .Where(task => task.Priority >= 4 && !task.IsCompleted)
            .Select(ConcurrentCollectionsDemo.Analyze)
            .OrderBy(result => result.TaskId)
            .ToArray();
    }

    public static IReadOnlyList<TaskAnalysisResult> RunParallel(IReadOnlyList<TaskItem> tasks)
    {
        // AsParallel tells LINQ to attempt parallel execution for LINQ to Objects.
        return tasks
            .AsParallel()
            .Where(task => task.Priority >= 4 && !task.IsCompleted)
            .Select(ConcurrentCollectionsDemo.Analyze)
            .OrderBy(result => result.TaskId)
            .ToArray();
    }

    public static IReadOnlyList<TaskAnalysisResult> RunParallelOrdered(IReadOnlyList<TaskItem> tasks)
    {
        // PLINQ can change ordering unless ordering is preserved with AsOrdered.
        return tasks
            .AsParallel()
            .AsOrdered()
            .Where(task => task.Priority >= 4 && !task.IsCompleted)
            .Select(ConcurrentCollectionsDemo.Analyze)
            .ToArray();
    }
}

public static class TaskCompletionSourceDemo
{
    public static void StartReportGeneration(string reportName, Action<string> onSuccess, Action<Exception> onError)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(100);

                if (string.IsNullOrWhiteSpace(reportName))
                {
                    throw new InvalidOperationException("Report name is required.");
                }

                onSuccess($"Report '{reportName}' generated.");
            }
            catch (Exception ex)
            {
                onError(ex);
            }
        });
    }

    public static Task<string> GenerateReportAsync(string reportName, CancellationToken cancellationToken = default)
    {
        // TaskCompletionSource manually creates a Task to bridge callback APIs into Task-based code.
        var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

        if (cancellationToken.CanBeCanceled)
        {
            cancellationToken.Register(() => tcs.TrySetCanceled(cancellationToken));
        }

        StartReportGeneration(
            reportName,
            result => tcs.TrySetResult(result),
            error => tcs.TrySetException(error));

        return tcs.Task;
    }
}

public static class ChannelProducerConsumerDemo
{
    public static async Task<IReadOnlyList<string>> RunAsync(int jobCount = 8, int workerCount = 3, CancellationToken cancellationToken = default)
    {
        // Channel<T> coordinates producer/consumer workflows without starting thousands of tasks at once.
        var channel = Channel.CreateBounded<TaskJob>(new BoundedChannelOptions(capacity: 4)
        {
            FullMode = BoundedChannelFullMode.Wait
        });

        var processed = new ConcurrentBag<string>();

        var producer = Task.Run(async () =>
        {
            try
            {
                for (var i = 1; i <= jobCount; i++)
                {
                    await channel.Writer.WriteAsync(new TaskJob(i, $"Job {i}"), cancellationToken);
                }
            }
            finally
            {
                channel.Writer.TryComplete();
            }
        }, cancellationToken);

        var consumers = Enumerable.Range(1, workerCount)
            .Select(workerId => Task.Run(async () =>
            {
                await foreach (var job in channel.Reader.ReadAllAsync(cancellationToken))
                {
                    await Task.Delay(40, cancellationToken);
                    processed.Add($"Worker {workerId} processed {job.Title}");
                }
            }, cancellationToken))
            .ToArray();

        await Task.WhenAll(consumers.Prepend(producer));

        return processed.OrderBy(line => line).ToArray();
    }
}
