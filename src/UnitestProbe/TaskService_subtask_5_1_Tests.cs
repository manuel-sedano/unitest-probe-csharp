using System.Reflection;
using Xunit;

namespace UnitestProbe;

public class TaskService_subtask_5_1_Tests
{
    [Fact(DisplayName = "subtask-5-1-01: updating a title retains the original item id")]
    public void UpdateTitle_KnownNewItem_ReplacesTitleWithoutAddingOrChangingId()
    {
        var service = new TaskService();
        var added = service.Add("first title");

        UpdateTitle(service, added.Id, "replacement title");

        var listed = Assert.Single(service.List());
        Assert.Equal("replacement title", listed.Title);
        Assert.Equal(added.Id, listed.Id);
    }

    [Fact(DisplayName = "subtask-5-1-02: updating a completed item retains completion and id")]
    public void UpdateTitle_CompletedItem_PreservesCompletionAndId()
    {
        var service = new TaskService();
        var added = service.Add("to be completed");
        Complete(service, added.Id);

        UpdateTitle(service, added.Id, "completed item renamed");

        var listed = Assert.Single(service.List());
        Assert.Equal("completed item renamed", listed.Title);
        Assert.Equal(added.Id, listed.Id);
        Assert.True(listed.Completed);
    }

    [Fact(DisplayName = "subtask-5-1-03: updating an unknown id fails without changing items")]
    public void UpdateTitle_UnknownId_ThrowsKeyNotFoundAndDoesNotChangeList()
    {
        var service = new TaskService();
        var first = service.Add("first");
        var second = service.Add("second");
        var before = service.List().ToArray();

        Assert.Throws<KeyNotFoundException>(() => UpdateTitle(service, "missing-id", "replacement"));

        Assert.Equal(before, service.List());
        Assert.Equal(new[] { first, second }, service.List());
    }

    [Fact(DisplayName = "subtask-5-1-04: updating with blank titles fails without changing the item")]
    public void UpdateTitle_EmptyOrWhitespaceTitle_ThrowsArgumentExceptionAndPreservesItem()
    {
        var service = new TaskService();
        var added = service.Add("original title");
        Complete(service, added.Id);
        var before = Assert.Single(service.List());

        Assert.Throws<ArgumentException>(() => UpdateTitle(service, added.Id, string.Empty));
        Assert.Equal(before, Assert.Single(service.List()));

        Assert.Throws<ArgumentException>(() => UpdateTitle(service, added.Id, "   "));
        Assert.Equal(before, Assert.Single(service.List()));
    }

    private static void UpdateTitle(TaskService service, string id, string title)
    {
        InvokeRequiredMethod(service, "UpdateTitle", id, title);
    }

    private static void Complete(TaskService service, string id)
    {
        InvokeRequiredMethod(service, "Complete", id);
    }

    private static void InvokeRequiredMethod(TaskService service, string methodName, params object[] arguments)
    {
        var method = typeof(TaskService).GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.NotNull(method);

        try
        {
            method.Invoke(service, arguments);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            throw exception.InnerException;
        }
    }
}
