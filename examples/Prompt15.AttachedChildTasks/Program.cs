Console.WriteLine("Prompt 15 - Attached child tasks teaching note");
Console.WriteLine("Advanced topic: parent and child tasks");

var detachedParent = Task.Factory.StartNew(() =>
{
    Console.WriteLine("Detached parent started.");

    // This child task is not attached. The parent can complete before the child finishes or faults.
    _ = Task.Factory.StartNew(() =>
    {
        Thread.Sleep(200);
        Console.WriteLine("Detached child finished after parent.");
    });
});

await detachedParent;
Console.WriteLine($"Detached parent status: {detachedParent.Status}");
await Task.Delay(300);

var attachedParent = Task.Factory.StartNew(() =>
{
    Console.WriteLine("Attached parent started.");

    // Attached child tasks are part of lower-level TPL.
    Task.Factory.StartNew(() =>
    {
        Thread.Sleep(100);
        throw new InvalidOperationException("Attached child failed.");
    }, TaskCreationOptions.AttachedToParent);
});

try
{
    await attachedParent;
}
catch (Exception ex)
{
    Console.WriteLine($"Attached parent observed child exception: {ex.GetBaseException().Message}");
}

Console.WriteLine($"Attached parent status: {attachedParent.Status}");

// Attached child tasks are not common in beginner async/await code.
// Task.WhenAll is usually clearer for task composition.
// This topic helps students understand TPL history and depth.
