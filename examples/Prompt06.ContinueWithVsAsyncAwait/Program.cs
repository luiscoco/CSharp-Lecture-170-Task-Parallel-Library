using TplExamples;

Console.WriteLine("Prompt 6 - ContinueWith vs async/await");

// ContinueWith is part of lower-level TPL continuation style.
var continueWithResult = await ContinuationDemo.RunWithContinueWithAsync();
Console.WriteLine(continueWithResult);

var continueWithFailure = await ContinuationDemo.RunWithContinueWithAsync(shouldFail: true);
Console.WriteLine(continueWithFailure);

// async/await usually makes continuation logic clearer.
// Exception handling is easier with try/catch around await.
var asyncAwaitResult = await ContinuationDemo.RunWithAsyncAwaitAsync();
Console.WriteLine(asyncAwaitResult);

var asyncAwaitFailure = await ContinuationDemo.RunWithAsyncAwaitAsync(shouldFail: true);
Console.WriteLine(asyncAwaitFailure);

// Continuation scheduling can be tricky with ContinueWith.
// Students should normally prefer async/await for application code.
