using Xunit;

namespace UnitestProbe;

public class TaskServiceEdgeFlows_subtask_9_2Tests
{
    [Fact(DisplayName = "subtask-9-2-01")]
    public void ChainedLifecycle_RenamesCompletesAndDeletesOnlyRequestedTasks()
    {
        var service = new TaskService();
        var taskToKeep = service.Add("draft report");
        var taskToDelete = service.Add("buy supplies");

        service.Rename(taskToKeep.Id, "submit report");
        service.Complete(taskToKeep.Id);
        service.Delete(taskToDelete.Id);

        var remaining = Assert.Single(service.List());
        Assert.False(string.IsNullOrWhiteSpace(taskToKeep.Id));
        Assert.Equal(taskToKeep.Id, remaining.Id);
        Assert.Equal("submit report", remaining.Title);
        Assert.True(remaining.Completed);
        Assert.DoesNotContain(service.List(), item => item.Id == taskToDelete.Id);
    }

    [Fact(DisplayName = "subtask-9-2-02")]
    public void BlankRenameAfterSuccessfulUpdate_ThrowsAndPreservesCollectionSnapshot()
    {
        var service = new TaskService();
        var first = service.Add("first");
        var second = service.Add("second");
        service.Rename(first.Id, "first updated");
        service.Complete(second.Id);
        var beforeFailedRename = service.List().ToArray();

        Assert.Throws<ArgumentException>(() => service.Rename(first.Id, "   "));

        Assert.Equal(beforeFailedRename, service.List());
    }

    [Fact(DisplayName = "subtask-9-2-03")]
    public void CompleteUnknownIdAfterValidUpdates_ThrowsAndPreservesCollectionSnapshot()
    {
        var service = new TaskService();
        var first = service.Add("first");
        var second = service.Add("second");
        service.Rename(first.Id, "first updated");
        service.Complete(second.Id);
        var beforeUnknownIdOperation = service.List().ToArray();

        Assert.Throws<KeyNotFoundException>(() => service.Complete("missing-task-id"));

        Assert.Equal(beforeUnknownIdOperation, service.List());
    }
}
