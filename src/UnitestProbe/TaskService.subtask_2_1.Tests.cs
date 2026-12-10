using Xunit;

namespace UnitestProbe;

public class TaskServiceSubtask2_1Tests
{
    [Fact(DisplayName = "subtask-2-1-01: Add creates and returns a task for a valid title")]
    public void Add_ValidTitle_ReturnsTaskWithTitleIdAndIncompleteState()
    {
        var service = new TaskService();

        var item = service.Add("Plan trip");

        Assert.Equal("Plan trip", item.Title);
        Assert.False(string.IsNullOrWhiteSpace(item.Id));
        Assert.False(item.Completed);
    }

    [Fact(DisplayName = "subtask-2-1-02: Add persists the exact created task in the in-memory service")]
    public void Add_ValidTitle_PersistsReturnedTask()
    {
        var service = new TaskService();

        var created = service.Add("Buy groceries");

        var stored = Assert.Single(service.List());
        Assert.Equal(created.Id, stored.Id);
        Assert.Equal(created.Title, stored.Title);
        Assert.Equal(created.Completed, stored.Completed);
    }

    [Fact(DisplayName = "subtask-2-1-03: Add generates distinct IDs for separate tasks")]
    public void Add_SeparateTasks_GeneratesDistinctIdsAndPersistsBoth()
    {
        var service = new TaskService();

        var first = service.Add("First task");
        var second = service.Add("Second task");

        Assert.False(string.IsNullOrWhiteSpace(first.Id));
        Assert.False(string.IsNullOrWhiteSpace(second.Id));
        Assert.NotEqual(first.Id, second.Id);
        Assert.Contains(service.List(), item => item == first);
        Assert.Contains(service.List(), item => item == second);
    }

    [Fact(DisplayName = "subtask-2-1-04: Add rejects blank titles")]
    public void Add_BlankTitles_ThrowsValidationFailureAndDoesNotPersist()
    {
        var service = new TaskService();

        Assert.Throws<ArgumentException>(() => service.Add(string.Empty));
        Assert.Throws<ArgumentException>(() => service.Add("   "));

        Assert.Empty(service.List());
    }
}
