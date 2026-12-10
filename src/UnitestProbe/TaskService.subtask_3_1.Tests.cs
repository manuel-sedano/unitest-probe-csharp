using Xunit;

namespace UnitestProbe;

public class TaskServiceSubtask31Tests
{
    [Fact(DisplayName = "subtask-3-1-01")]
    public void List_ReturnsStoredTasksInInsertionOrder()
    {
        var service = new TaskService();
        var first = service.Add("first");
        var second = service.Add("second");

        var listed = service.List();

        Assert.Equal(new[] { first, second }, listed);
    }

    [Fact(DisplayName = "subtask-3-1-02")]
    public void List_ReturnsSnapshotThatIsNotChangedByLaterAdds()
    {
        var service = new TaskService();
        var first = service.Add("first");
        var snapshot = service.List();

        var second = service.Add("second");

        Assert.Equal(new[] { first }, snapshot);
        Assert.Equal(new[] { first, second }, service.List());
    }

    [Fact(DisplayName = "subtask-3-1-03")]
    public void List_DoesNotExposeACollectionThatCanMutateStoredTasks()
    {
        var service = new TaskService();
        service.Add("stored");
        var snapshot = service.List();
        var callerItem = new TaskItem("caller-item", "caller added");

        if (snapshot is ICollection<TaskItem> mutableSnapshot)
        {
            try
            {
                mutableSnapshot.Add(callerItem);
            }
            catch (NotSupportedException)
            {
                // A read-only collection cannot be used to alter the service state.
            }
        }

        Assert.DoesNotContain(callerItem, service.List());
    }
}
