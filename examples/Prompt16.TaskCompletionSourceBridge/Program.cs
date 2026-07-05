using TplExamples;

Console.WriteLine("Prompt 16 - TaskCompletionSource bridge");

// TaskCompletionSource creates a Task manually.
// It bridges callback-based APIs into Task-based APIs.
var result = await TaskCompletionSourceDemo.GenerateReportAsync("Weekly task summary");
Console.WriteLine(result);

try
{
    await TaskCompletionSourceDemo.GenerateReportAsync("");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Legacy error surfaced through await: {ex.Message}");
}

// Task.Run is not the same as TaskCompletionSource.
// TaskCompletionSource is useful for legacy integration and is an advanced TPL pattern.
