using TplExamples;

Console.WriteLine("Prompt 9 - Parallel.For and Parallel.ForEach overview");

var comparison = ParallelLoopDemo.CompareScoring();

Console.WriteLine($"Sequential: {comparison.SequentialElapsed.TotalMilliseconds:N0} ms");
Console.WriteLine($"Parallel.For: {comparison.ParallelForElapsed.TotalMilliseconds:N0} ms");
Console.WriteLine($"Parallel.ForEach: {comparison.ParallelForEachElapsed.TotalMilliseconds:N0} ms");
Console.WriteLine($"Parallel.For matches sequential: {comparison.SequentialScores.SequenceEqual(comparison.ParallelForScores)}");
Console.WriteLine($"Parallel.ForEach matches sequential: {comparison.SequentialScores.SequenceEqual(comparison.ParallelForEachScores)}");

// Parallel.For and Parallel.ForEach are part of TPL.
// They are useful for CPU-bound independent work, not normal async I/O.
// Parallel work has overhead, so measure instead of assuming it is faster.
// Shared mutable state must be handled carefully.
