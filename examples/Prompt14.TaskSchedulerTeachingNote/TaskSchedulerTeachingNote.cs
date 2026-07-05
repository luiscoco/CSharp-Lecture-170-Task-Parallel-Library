public static class TaskSchedulerTeachingNote
{
    public static async Task RunAsync()
    {
        Console.WriteLine("Prompt 14 - TaskScheduler teaching note");

        // TaskScheduler controls how tasks are scheduled.
        Console.WriteLine($"Current scheduler: {TaskScheduler.Current}");

        // Task.Run uses the default scheduler, which normally uses the ThreadPool.
        await Task.Run(() =>
        {
            Console.WriteLine($"Task.Run scheduler: {TaskScheduler.Current}");
            Console.WriteLine($"ThreadPool thread: {Environment.CurrentManagedThreadId}");
        });

        var continuation = Task
            .FromResult("Report step complete")
            .ContinueWith(task =>
            {
                Console.WriteLine(task.Result);
                Console.WriteLine($"Continuation scheduler: {TaskScheduler.Current}");
            }, TaskScheduler.Default);

        await continuation;

        // Most application code does not need a custom scheduler.
        // Custom schedulers are advanced.
        // Beginners should understand the concept but not overuse it.
    }
}
