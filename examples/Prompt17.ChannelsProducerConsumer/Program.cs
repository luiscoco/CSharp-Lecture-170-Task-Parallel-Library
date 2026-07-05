using TplExamples;

Console.WriteLine("Prompt 17 - Producer/consumer with Channels");

var processed = await ChannelProducerConsumerDemo.RunAsync();

foreach (var line in processed)
{
    Console.WriteLine(line);
}

// TPL tasks can coordinate producer/consumer workflows.
// Channel<T> helps avoid starting thousands of tasks at once.
// This is different from plain Parallel.ForEach.
// This pattern is useful for background processing.
// Bounded channels can add backpressure in real systems.
