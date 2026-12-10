using Xunit;

namespace UnitestProbe;

public class TaskServiceSubtask1_2Tests
{
    [Fact(DisplayName = "subtask-1-2-01")]
    public void Add_ToNewService_ReturnsIncompleteTaskAndListsIt()
    {
        var service = new TaskService();

        var item = service.Add("Buy groceries");

        Assert.False(string.IsNullOrWhiteSpace(item.Id));
        Assert.Equal("Buy groceries", item.Title);
        Assert.False(item.Completed);
        Assert.Contains(item, service.List());
    }

    [Fact(DisplayName = "subtask-1-2-02")]
    public void List_AfterAddingMultipleTasks_ExposesAllOwnedTasks()
    {
        var service = new TaskService();
        var first = service.Add("Buy groceries");
        var second = service.Add("Write report");

        var items = service.List();

        Assert.Equal(2, items.Count);
        Assert.Collection(
            items,
            item =>
            {
                Assert.Equal(first.Id, item.Id);
                Assert.Equal("Buy groceries", item.Title);
                Assert.False(item.Completed);
            },
            item =>
            {
                Assert.Equal(second.Id, item.Id);
                Assert.Equal("Write report", item.Title);
                Assert.False(item.Completed);
            });
    }

    [Fact(DisplayName = "subtask-1-2-03")]
    public void Complete_KnownTask_MarksItCompleteWithoutChangingIdentityOrTitle()
    {
        var service = new TaskService();
        var created = service.Add("Buy groceries");

        service.Complete(created.Id);

        var completed = Assert.Single(service.List());
        Assert.Equal(created.Id, completed.Id);
        Assert.Equal("Buy groceries", completed.Title);
        Assert.True(completed.Completed);
    }

    [Fact(DisplayName = "subtask-1-2-04")]
    public void Rename_KnownTask_ChangesOnlyItsTitle()
    {
        var service = new TaskService();
        var created = service.Add("Buy groceries");

        service.Rename(created.Id, "Buy fruit");

        var renamed = Assert.Single(service.List());
        Assert.Equal(created.Id, renamed.Id);
        Assert.Equal("Buy fruit", renamed.Title);
        Assert.False(renamed.Completed);
    }

    [Fact(DisplayName = "subtask-1-2-05")]
    public void Delete_KnownTask_RemovesOnlyTheMatchingTask()
    {
        var service = new TaskService();
        var retained = service.Add("Buy groceries");
        var deleted = service.Add("Write report");

        service.Delete(deleted.Id);

        var remaining = Assert.Single(service.List());
        Assert.Equal(retained, remaining);
    }

    [Fact(DisplayName = "subtask-1-2-06")]
    public void Operations_OnUnknownId_ThrowKeyNotFoundExceptionAndDoNotChangeTasks()
    {
        var service = new TaskService();
        var existing = service.Add("Buy groceries");
        const string unknownId = "unknown-task-id";

        Assert.Throws<KeyNotFoundException>(() => service.Complete(unknownId));
        Assert.Throws<KeyNotFoundException>(() => service.Rename(unknownId, "Changed title"));
        Assert.Throws<KeyNotFoundException>(() => service.Delete(unknownId));

        Assert.Equal(new[] { existing }, service.List());
    }

    [Fact(DisplayName = "subtask-1-2-07")]
    public void AddAndRename_WithBlankTitles_ThrowArgumentExceptionAndPreserveExistingTask()
    {
        var service = new TaskService();
        var existing = service.Add("Buy groceries");
        var blankTitles = new[] { "", "   ", "\t\r\n" };

        foreach (var title in blankTitles)
        {
            Assert.Throws<ArgumentException>(() => service.Add(title));
            Assert.Throws<ArgumentException>(() => service.Rename(existing.Id, title));
        }

        Assert.Equal(new[] { existing }, service.List());
    }
}
