namespace TplExamples;

public static class SampleData
{
    public static List<TaskItem> CreateTasks(int count = 12)
    {
        var tasks = new List<TaskItem>(capacity: count);

        for (var i = 1; i <= count; i++)
        {
            tasks.Add(new TaskItem
            {
                Id = i,
                Title = $"Task {i}",
                Priority = (i % 5) + 1,
                EstimatedHours = (i % 8) + 1,
                IsCompleted = i % 3 == 0
            });
        }

        return tasks;
    }
}
