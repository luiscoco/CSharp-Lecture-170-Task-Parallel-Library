# Task Parallel Library Practice

This workspace contains separate folders for the lecture prompts.

## Structure

- `src/TplExamples`: shared task-management domain models and reusable demo methods.
- `examples/Prompt01.TplPlayground` through `examples/Prompt18.TplMistakes`: runnable console demos.
- `tests/TplExamples.Tests`: dependency-free console test runner for prompt 19.
- `docs/Prompt20.FinalReview.md`: final review and teaching notes for prompt 20.

## Run

Build everything:

```powershell
dotnet build TplPractice.slnx
```

Run one demo:

```powershell
dotnet run --project examples\Prompt01.TplPlayground
```

Run the tests:

```powershell
dotnet run --project tests\TplExamples.Tests
```

The examples print thread IDs, task statuses, elapsed timings, winner providers, exception messages, and validation results. Exact timing and thread IDs vary by machine.
