using TplExamples;

Console.WriteLine("Prompt 8 - Exception handling in TPL tasks");

try
{
    // Exceptions inside tasks are captured by the Task.
    await ExceptionHandlingDemo.ImportTasksAsync();
}
catch (InvalidOperationException ex)
{
    // Awaiting a faulted task rethrows the exception.
    Console.WriteLine($"Caught import exception: {ex.Message}");
}

try
{
    await ExceptionHandlingDemo.RunFailingTaskRunAsync();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Caught Task.Run exception: {ex.Message}");
}

var failedTasks = await ExceptionHandlingDemo.CreateFailingWhenAllTasksAsync();
Console.WriteLine("Task.WhenAll failed task inspection:");

foreach (var task in failedTasks)
{
    Console.WriteLine($"Status: {task.Status}; Error: {task.Exception?.GetBaseException().Message}");
}

// Fire-and-forget tasks can hide failures because nobody awaits or observes them.
