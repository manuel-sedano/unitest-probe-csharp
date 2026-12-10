using Xunit;

namespace UnitestProbe;

public class TaskService_subtask_6_2Tests
{
    [Fact(DisplayName = "subtask-6-2-01")]
    public void Remove_existing_task_shrinks_list_and_retains_other_tasks()
    {
        var service = new TaskService();
        var retained = service.Add("retain");
        var selectedForDeletion = service.Add("delete");
        var anotherRetained = service.Add("also retain");

        var deleted = service.Remove(selectedForDeletion.Id);

        var remaining = service.List();
        Assert.True(deleted);
        Assert.Equal(2, remaining.Count);
        Assert.DoesNotContain(remaining, item => item.Id == selectedForDeletion.Id);
        Assert.Contains(remaining, item => item.Id == retained.Id);
        Assert.Contains(remaining, item => item.Id == anotherRetained.Id);
    }

    [Fact(DisplayName = "subtask-6-2-02")]
    public void Remove_unknown_task_id_returns_explicit_failure()
    {
        var service = new TaskService();
        service.Add("existing");

        var deleted = service.Remove("unknown-task-id");

        Assert.False(deleted);
    }
}
