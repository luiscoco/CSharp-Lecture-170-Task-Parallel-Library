using System.Diagnostics;
using TplExamples;

Console.WriteLine("Prompt 13 - PLINQ overview");

var tasks = SampleData.CreateTasks(10_000);

var stopwatch = Stopwatch.StartNew();
var sequential = PlinqDemo.RunSequential(tasks);
stopwatch.Stop();
var sequentialElapsed = stopwatch.Elapsed;

stopwatch.Restart();
var parallel = PlinqDemo.RunParallel(tasks);
stopwatch.Stop();
var parallelElapsed = stopwatch.Elapsed;

var ordered = PlinqDemo.RunParallelOrdered(tasks);

Console.WriteLine($"Sequential LINQ: {sequentialElapsed.TotalMilliseconds:N0} ms");
Console.WriteLine($"PLINQ: {parallelElapsed.TotalMilliseconds:N0} ms");
Console.WriteLine($"PLINQ equivalent: {sequential.SequenceEqual(parallel)}");
Console.WriteLine($"AsOrdered count: {ordered.Count}");

// PLINQ parallelizes LINQ to Objects queries.
// AsParallel tells LINQ to attempt parallel execution.
// PLINQ is not automatically faster.
// Ordering may change unless preserved.
// PLINQ works best for CPU-bound query operations over large collections.
