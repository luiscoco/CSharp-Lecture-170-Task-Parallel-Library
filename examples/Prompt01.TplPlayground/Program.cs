using TplExamples;

Console.WriteLine("Prompt 1 - TPL Playground");

var tasks = SampleData.CreateTasks(5);

// TPL is a higher-level abstraction over low-level threads.
// Task represents asynchronous or parallel work.
// Task.Run queues work to the ThreadPool.
var backgroundTask = Task.Run(() =>
{
    Console.WriteLine($"Task.Run processed work on thread {Environment.CurrentManagedThreadId}");
    return tasks.Count(task => !task.IsCompleted);
});

Console.WriteLine($"Open task count: {await backgroundTask}");

// Task.WhenAll composes multiple tasks.
var titleTask = Task.Run(() => tasks.Select(task => task.Title).ToArray());
var hoursTask = Task.Run(() => tasks.Sum(task => task.EstimatedHours));
await Task.WhenAll(titleTask, hoursTask);
Console.WriteLine($"Loaded {titleTask.Result.Length} titles with {hoursTask.Result} estimated hours.");

// Parallel.ForEach is useful for CPU-bound data parallelism.
Parallel.ForEach(tasks, task =>
{
    var score = ParallelLoopDemo.CalculateScore(task);
    Console.WriteLine($"{task.Title} score: {score}");
});

// Cancellation and exceptions are first-class concepts in TPL.
using var cts = new CancellationTokenSource();
var cancellableTask = CancellationDemo.ImportTasksAsync(cts.Token);
cts.CancelAfter(250);

try
{
    await cancellableTask;
}
catch (OperationCanceledException)
{
    Console.WriteLine($"Cancellation observed. Final task status: {cancellableTask.Status}");
}

try
{
    await ExceptionHandlingDemo.ImportTasksAsync();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Handled failure: {ex.Message}");
}
