using TplExamples;

Console.WriteLine("Prompt 7 - Cancellation in TPL");

using var cts = new CancellationTokenSource();
var importTask = CancellationDemo.ImportTasksAsync(cts.Token);

// CancellationTokenSource requests cancellation.
cts.CancelAfter(300);

try
{
    // CancellationToken carries the signal, but the operation must observe it.
    await importTask;
}
catch (OperationCanceledException)
{
    // Cancellation is different from failure.
    Console.WriteLine("Import was cancelled cooperatively.");
}

Console.WriteLine($"Final task status: {importTask.Status}");
