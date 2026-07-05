using TplExamples;

Console.WriteLine("Prompt 3 - Task.Run and the ThreadPool");

var tasks = SampleData.CreateTasks(80);

Console.WriteLine($"Thread before Task.Run: {Environment.CurrentManagedThreadId}");

var synchronousScore = TaskRunThreadPoolDemo.CalculateReportScore(tasks);
Console.WriteLine($"Synchronous score: {synchronousScore}");

// Task.Run queues CPU-bound work to the ThreadPool and returns a Task that can be awaited.
// Task.Run is simpler and safer than manually creating Thread objects.
Task<int> scoreTask = Task.Run(() =>
{
    Console.WriteLine($"Thread inside Task.Run: {Environment.CurrentManagedThreadId}");
    return TaskRunThreadPoolDemo.CalculateReportScore(tasks);
});

var backgroundScore = await scoreTask;
Console.WriteLine($"Task.Run score: {backgroundScore}");

// Task.Run is not needed for naturally asynchronous I/O.
// Use Task.Run carefully in ASP.NET Core because request threads are already managed by the server.
