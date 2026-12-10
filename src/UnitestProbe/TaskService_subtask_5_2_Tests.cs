using Xunit;

namespace UnitestProbe;

public class TaskService_subtask_5_2_Tests
{
    [Fact(DisplayName = "subtask-5-2-01: renaming a completed task preserves completion")]
    public void UpdateTitle_CompletedTask_ChangesTitleAndPreservesCompleted()
    {
        var service = new TaskService();
        var added = service.Add("draft title");
        service.Complete(added.Id);

        service.UpdateTitle(added.Id, "renamed title");

        var renamed = Assert.Single(service.List());
        Assert.Equal(added.Id, renamed.Id);
        Assert.Equal("renamed title", renamed.Title);
        Assert.True(renamed.Completed);
    }

    [Fact(DisplayName = "subtask-5-2-02: renaming changes only the selected task")]
    public void UpdateTitle_SelectedTask_LeavesOtherTaskUnchanged()
    {
        var service = new TaskService();
        var selected = service.Add("selected original");
        var unchanged = service.Add("other original");
        service.Complete(unchanged.Id);
        var expectedUnchanged = Assert.Single(service.List().Where(item => item.Id == unchanged.Id));

        service.UpdateTitle(selected.Id, "selected renamed");

        var listedSelected = Assert.Single(service.List().Where(item => item.Id == selected.Id));
        var listedUnchanged = Assert.Single(service.List().Where(item => item.Id == unchanged.Id));
        Assert.Equal("selected renamed", listedSelected.Title);
        Assert.Equal(expectedUnchanged, listedUnchanged);
    }

    [Fact(DisplayName = "subtask-5-2-03: renaming an unknown id fails without changing the list")]
    public void UpdateTitle_UnknownId_ThrowsKeyNotFoundExceptionAndPreservesList()
    {
        var service = new TaskService();
        service.Add("first task");
        service.Add("second task");
        var before = service.List().ToArray();

        Assert.Throws<KeyNotFoundException>(() => service.UpdateTitle("unknown-task-id", "new title"));

        Assert.Equal(before, service.List());
    }

    [Fact(DisplayName = "subtask-5-2-04: renaming with blank titles fails and retains task state")]
    public void UpdateTitle_BlankTitle_ThrowsArgumentExceptionAndPreservesTitleAndCompletion()
    {
        var service = new TaskService();
        var added = service.Add("original title");
        service.Complete(added.Id);
        var before = Assert.Single(service.List());

        Assert.Throws<ArgumentException>(() => service.UpdateTitle(added.Id, string.Empty));
        Assert.Equal(before, Assert.Single(service.List()));

        Assert.Throws<ArgumentException>(() => service.UpdateTitle(added.Id, "  \t  "));
        Assert.Equal(before, Assert.Single(service.List()));
    }
}
