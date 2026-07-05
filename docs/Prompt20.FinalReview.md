# Prompt 20 - Final TPL Code Quality Review

## Concise Review

The examples explain TPL as a higher-level model over low-level threading and consistently treat `Task` as an operation, not a dedicated thread. `Task` and `Task<T>` are used for work without and with return values. `Task.Run` is limited to CPU-bound teaching examples and the anti-pattern notes call out why it is not needed for naturally asynchronous I/O.

`Task.WhenAll` is used for independent dashboard loads and channel coordination. `Task.WhenAny` correctly awaits the winning task and cancels/observes losing provider tasks. Cancellation is cooperative and token-based, and exceptions are observed with `await` and individual task inspection.

Parallel loops are used for CPU-bound independent scoring work. Shared counters are shown broken first, then fixed with `Interlocked`, `lock`, and a no-shared-state approach. Concurrent collections are used correctly, with `List<T>` shown only as commented unsafe code. PLINQ is framed as useful for CPU-bound LINQ-to-Objects queries over larger collections, not automatically faster.

Advanced topics are clearly marked: `TaskScheduler`, attached child tasks, and `TaskCompletionSource`. The examples are small enough for a Udemy lecture and avoid exact timing or exact thread ID assertions in tests.

## Naming Improvements

- `TaskFoundationDemo.CreateTaskItemAsync` is intentionally literal for teaching `Task<T>`.
- `DashboardLoader.LoadDashboardWithWhenAllAsync` makes the composition style obvious.
- `ProviderRaceDemo.LoadFastestProviderAsync` names the `Task.WhenAny` scenario directly.
- `ParallelLoopDemo.CompareScoring` makes it clear that performance claims are measured.

## Teaching Notes

- Emphasize that `Task` is the unit of work/result/cancellation/exception, while scheduling details are handled by TPL.
- Explain `Task.Run` as a CPU-bound escape hatch for application code, not a way to make I/O asynchronous.
- Show `Task.WhenAll` after students already understand single `Task` awaits.
- Discuss cancellation as a normal outcome, not an error path.
- For parallel loops, repeat that shared state is the central risk.
- Treat `ContinueWith`, attached children, and custom schedulers as historical/advanced context. Prefer `async`/`await` and `Task.WhenAll` for normal application code.

## Plain-English TPL Explanation

The Task Parallel Library is .NET's higher-level programming model for asynchronous and parallel work. Instead of manually creating and coordinating threads, you create `Task` objects that represent operations. A task can complete successfully, return a value, be cancelled, or fail with an exception. TPL also provides composition tools such as `Task.WhenAll`, racing tools such as `Task.WhenAny`, and CPU data-parallel tools such as `Parallel.ForEach` and PLINQ.

For most application code, `async` and `await` are the clearest way to work with tasks. For CPU-bound independent work, `Task.Run`, `Parallel.For`, `Parallel.ForEach`, and PLINQ can help, but they should be measured and designed carefully because parallel code introduces overhead and thread-safety concerns.
