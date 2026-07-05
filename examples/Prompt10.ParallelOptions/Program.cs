using TplExamples;

Console.WriteLine("Prompt 10 - ParallelOptions and MaxDegreeOfParallelism");

var degrees = new[] { 1, 2, Environment.ProcessorCount };

foreach (var degree in degrees)
{
    var result = ParallelOptionsDemo.Run(degree);
    Console.WriteLine(
        $"MaxDegreeOfParallelism={result.MaxDegreeOfParallelism}, " +
        $"max observed concurrency={result.MaxObservedConcurrency}, " +
        $"elapsed={result.Elapsed.TotalMilliseconds:N0} ms");
}

// MaxDegreeOfParallelism limits parallel execution.
// More parallelism is not always better because parallel work competes for CPU resources.
// Environment.ProcessorCount is a useful reference, not a magic number.
// The best value depends on workload and machine.
