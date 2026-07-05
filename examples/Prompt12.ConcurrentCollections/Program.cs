using TplExamples;

Console.WriteLine("Prompt 12 - Concurrent collections with TPL");

var tasks = SampleData.CreateTasks(1_000);

// Wrong example:
// var list = new List<TaskAnalysisResult>();
// Parallel.ForEach(tasks, task => list.Add(ConcurrentCollectionsDemo.Analyze(task)));
// List<T> is not safe for concurrent writes.

var bagResults = ConcurrentCollectionsDemo.AnalyzeWithConcurrentBag(tasks);
var arrayResults = ConcurrentCollectionsDemo.AnalyzeWithPreallocatedArray(tasks);

Console.WriteLine($"ConcurrentBag count: {bagResults.Count}");
Console.WriteLine($"Preallocated array count: {arrayResults.Count}");
Console.WriteLine($"ConcurrentBag valid: {bagResults.Count == tasks.Count}");
Console.WriteLine($"Preallocated array valid: {arrayResults.Count == tasks.Count}");

// ConcurrentBag<T> supports concurrent additions.
// Preallocated arrays can be efficient when each iteration writes to a unique index.
// Thread-safe does not automatically mean fastest. Correctness comes before performance.
