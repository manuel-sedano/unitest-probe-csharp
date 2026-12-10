using Xunit;

namespace UnitestProbe;

public class TaskServiceDuplicateTitlePolicySubtask8_1Tests
{
    [Fact(DisplayName = "subtask-8-1-01: duplicate non-blank titles create independent incomplete tasks")]
    public void Subtask_8_1_01_AddingSameNonBlankTitle_CreatesTwoIncompleteTasksWithDistinctIds()
    {
        var service = new TaskService();

        service.Add("same title");
        service.Add("same title");

        var items = service.List();

        Assert.Equal(2, items.Count);
        Assert.All(items, item =>
        {
            Assert.Equal("same title", item.Title);
            Assert.False(string.IsNullOrWhiteSpace(item.Id));
            Assert.False(item.Completed);
        });
        Assert.NotEqual(items[0].Id, items[1].Id);
    }

    [Fact(DisplayName = "subtask-8-1-02: duplicate-title tasks are retained as separate records in insertion order")]
    public void Subtask_8_1_02_AddingDuplicateTitles_RetainsReturnedRecordsInInsertionOrder()
    {
        var service = new TaskService();

        var firstAdded = service.Add("duplicate");
        var secondAdded = service.Add("duplicate");

        var items = service.List();

        Assert.Equal(2, items.Count);
        Assert.Equal(firstAdded, items[0]);
        Assert.Equal(secondAdded, items[1]);
        Assert.NotEqual(firstAdded.Id, secondAdded.Id);
    }
}
