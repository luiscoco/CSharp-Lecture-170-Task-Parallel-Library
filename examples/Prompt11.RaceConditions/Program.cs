using TplExamples;

Console.WriteLine("Prompt 11 - Race conditions and thread safety");

var result = RaceConditionDemo.Run();

Console.WriteLine($"Expected: {result.Expected}");
Console.WriteLine($"Broken shared int: {result.BrokenCounter}");
Console.WriteLine($"Interlocked.Increment: {result.InterlockedCounter}");
Console.WriteLine($"lock: {result.LockedCounter}");
Console.WriteLine($"No shared mutable state: {result.NoSharedStateCounter}");

// A race condition happens when multiple workers access shared mutable state and timing changes the result.
// Interlocked.Increment is an atomic operation for simple counters.
// lock protects a critical section.
// Avoiding shared state is often cleaner because each parallel operation can produce independent data.
// Parallel code requires careful design because simple-looking code may run at the same time on many threads.
