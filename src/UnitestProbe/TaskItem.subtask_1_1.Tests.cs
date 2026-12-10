using Xunit;

namespace UnitestProbe;

public class TaskItemSubtask1_1Tests
{
    [Fact(DisplayName = "subtask-1-1-TC-01")]
    public void TaskItem_UsesDefaultCompletedValueWhenOmitted()
    {
        var item = new TaskItem("task-123", "Buy groceries");

        Assert.Equal("task-123", item.Id);
        Assert.Equal("Buy groceries", item.Title);
        Assert.False(item.Completed);
    }

    [Fact(DisplayName = "subtask-1-1-TC-02")]
    public void Add_ReturnsTaskWithGeneratedIdentityAndIncompleteStatus()
    {
        var service = new TaskService();

        var item = service.Add("Buy groceries");

        Assert.Equal("Buy groceries", item.Title);
        Assert.False(string.IsNullOrWhiteSpace(item.Id));
        Assert.False(item.Completed);
    }
}
