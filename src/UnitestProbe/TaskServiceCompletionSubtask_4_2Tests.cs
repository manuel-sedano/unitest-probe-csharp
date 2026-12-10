using Xunit;

namespace UnitestProbe;

public class TaskServiceCompletionSubtask_4_2Tests
{
    [Fact(DisplayName = "subtask-4-2-01: completing an existing task sets completed while retaining identity and title")]
    public void Subtask_4_2_01_CompleteExistingTask_SetsCompletedAndRetainsIdentityAndTitle()
    {
        var service = new TaskService();
        var added = service.Add("write unit tests");

        var completed = service.Complete(added.Id);

        var listed = Assert.Single(service.List());
        Assert.True(completed.Completed);
        Assert.True(listed.Completed);
        Assert.Equal(added.Id, listed.Id);
        Assert.Equal(added.Title, listed.Title);
    }

    [Fact(DisplayName = "subtask-4-2-02: completing an unknown task ID throws explicitly without altering tasks")]
    public void Subtask_4_2_02_CompleteUnknownTask_ThrowsKeyNotFoundAndDoesNotAlterTaskList()
    {
        var service = new TaskService();
        var existing = service.Add("keep unchanged");

        Assert.Throws<KeyNotFoundException>(() => service.Complete("unknown-task-id"));

        var listed = Assert.Single(service.List());
        Assert.Equal(existing, listed);
        Assert.False(listed.Completed);
    }
}
