using Xunit;

namespace UnitestProbe;

public class TaskServiceDuplicateTitlePolicySubtask8_2Tests
{
    [Fact(DisplayName = "subtask-8-2-01: duplicate non-blank titles are accepted as independent incomplete tasks")]
    public void Subtask_8_2_01_AddingSameNonBlankTitleTwice_ReturnsIndependentIncompleteTasks()
    {
        var service = new TaskService();

        var first = service.Add("duplicate title");
        var second = service.Add("duplicate title");

        Assert.Equal("duplicate title", first.Title);
        Assert.Equal("duplicate title", second.Title);
        Assert.False(string.IsNullOrWhiteSpace(first.Id));
        Assert.False(string.IsNullOrWhiteSpace(second.Id));
        Assert.NotEqual(first.Id, second.Id);
        Assert.False(first.Completed);
        Assert.False(second.Completed);
    }

    [Fact(DisplayName = "subtask-8-2-02: listing retains duplicate-title tasks in insertion order")]
    public void Subtask_8_2_02_ListingAfterAddingDuplicateTitles_ContainsBothCreatedTasksInInsertionOrder()
    {
        var service = new TaskService();

        var first = service.Add("duplicate title");
        var second = service.Add("duplicate title");

        var items = service.List();

        Assert.Equal(2, items.Count);
        Assert.Same(first, items[0]);
        Assert.Same(second, items[1]);
    }
}
