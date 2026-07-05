using TplExamples;

Console.WriteLine("Prompt 2 - Task as the foundation of TPL");
Console.WriteLine($"Main thread ID: {Environment.CurrentManagedThreadId}");

// Task can represent asynchronous I/O or CPU-bound work.
// Task is not the same thing as a Thread.
Task backgroundOperation = TaskFoundationDemo.RunBackgroundOperationAsync();
Console.WriteLine($"Background operation status before await: {backgroundOperation.Status}");

// await observes the task result, cancellation, or exception.
await backgroundOperation;
Console.WriteLine($"Background operation status after await: {backgroundOperation.Status}");

// Task<T> represents an operation that returns a value.
Task<TaskItem> returnedTask = TaskFoundationDemo.CreateTaskItemAsync();
Console.WriteLine($"Task<TaskItem> status before await: {returnedTask.Status}");

TaskItem taskItem = await returnedTask;
Console.WriteLine($"Task<TaskItem> status after await: {returnedTask.Status}");
Console.WriteLine($"Returned result: {taskItem.Title}, priority {taskItem.Priority}");
Console.WriteLine($"Current thread ID after awaits: {Environment.CurrentManagedThreadId}");
