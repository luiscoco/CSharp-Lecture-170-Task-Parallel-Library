using TplExamples;

Console.WriteLine("Prompt 5 - Task.WhenAny for fallback scenarios");

// This pattern is useful for fallback, timeout, and racing scenarios.
// Losing tasks may continue unless cancelled.
var winner = await ProviderRaceDemo.LoadFastestProviderAsync();

Console.WriteLine($"Winning provider: {winner.ProviderName}");
Console.WriteLine($"Returned data: {winner.Data}");
