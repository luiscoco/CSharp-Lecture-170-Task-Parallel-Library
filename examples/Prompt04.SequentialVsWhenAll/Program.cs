using System.Diagnostics;
using TplExamples;

Console.WriteLine("Prompt 4 - Sequential await vs Task.WhenAll");

var stopwatch = Stopwatch.StartNew();
var sequential = await DashboardLoader.LoadDashboardSequentialAsync();
stopwatch.Stop();
var sequentialElapsed = stopwatch.Elapsed;

stopwatch.Restart();
var parallel = await DashboardLoader.LoadDashboardWithWhenAllAsync();
stopwatch.Stop();
var whenAllElapsed = stopwatch.Elapsed;

Console.WriteLine($"Sequential elapsed: {sequentialElapsed.TotalMilliseconds:N0} ms");
Console.WriteLine($"Task.WhenAll elapsed: {whenAllElapsed.TotalMilliseconds:N0} ms");
Console.WriteLine($"Equivalent task count: {sequential.Tasks.Count == parallel.Tasks.Count}");
Console.WriteLine($"Equivalent user count: {sequential.Users.Count == parallel.Users.Count}");

// Sequential await is correct when operations depend on each other.
// Task.WhenAll is useful when operations are independent.
// Task.WhenAll does not block the calling thread.
// Task.WhenAll does not automatically make CPU-bound work faster.
// Observe all tasks so failures are not hidden.
