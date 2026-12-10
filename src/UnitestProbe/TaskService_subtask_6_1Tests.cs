using System.Reflection;
using Xunit;

namespace UnitestProbe;

public class TaskService_subtask_6_1Tests
{
    [Fact(DisplayName = "task-6-1-01")]
    public void Remove_existing_task_removes_only_that_task_and_reports_success()
    {
        var service = new TaskService();
        var retained = service.Add("retained");
        var removed = service.Add("removed");
        var beforeCount = service.List().Count;

        var result = InvokeDelete(service, removed.Id);

        Assert.Null(result.Exception);
        AssertSuccessfulDeletion(result.ReturnValue);
        var remaining = service.List();
        Assert.Equal(beforeCount - 1, remaining.Count);
        Assert.DoesNotContain(remaining, item => item.Id == removed.Id);
        Assert.Contains(remaining, item => item.Id == retained.Id);
    }

    [Fact(DisplayName = "task-6-1-02")]
    public void Remove_unknown_id_reports_failure_without_mutating_tasks()
    {
        var service = new TaskService();
        var existing = service.Add("existing");
        var before = service.List().ToArray();

        var result = InvokeDelete(service, "unknown-task-id");

        AssertExplicitUnknownIdFailure(result);
        Assert.Equal(before, service.List());
        Assert.Contains(service.List(), item => item.Id == existing.Id);
    }

    [Fact(DisplayName = "task-6-1-03")]
    public void Remove_by_id_preserves_other_tasks_titles_and_completion_values()
    {
        var service = new TaskService();
        var first = service.Add("same title");
        var removed = service.Add("remove this one");
        var last = service.Add("same title");

        var result = InvokeDelete(service, removed.Id);

        Assert.Null(result.Exception);
        AssertSuccessfulDeletion(result.ReturnValue);
        var remaining = service.List();
        Assert.Equal(2, remaining.Count);
        Assert.DoesNotContain(remaining, item => item.Id == removed.Id);
        Assert.Collection(
            remaining,
            item => Assert.Equal(first, item),
            item => Assert.Equal(last, item));
        Assert.All(remaining, item => Assert.False(item.Completed));
    }

    private static DeleteInvocationResult InvokeDelete(TaskService service, string id)
    {
        var operation = typeof(TaskService).GetMethod("Remove", new[] { typeof(string) })
            ?? typeof(TaskService).GetMethod("Delete", new[] { typeof(string) });

        Assert.True(
            operation is not null,
            "TaskService must expose a public Remove(string) or Delete(string) operation for deletion by id.");

        try
        {
            return new DeleteInvocationResult(operation.Invoke(service, new object[] { id }), null);
        }
        catch (TargetInvocationException exception)
        {
            return new DeleteInvocationResult(null, exception.InnerException ?? exception);
        }
    }

    private static void AssertSuccessfulDeletion(object? returnValue)
    {
        if (returnValue is bool succeeded)
        {
            Assert.True(succeeded);
            return;
        }

        Assert.Null(returnValue);
    }

    private static void AssertExplicitUnknownIdFailure(DeleteInvocationResult result)
    {
        if (result.Exception is not null)
        {
            return;
        }

        Assert.IsType<bool>(result.ReturnValue);
        Assert.False((bool)result.ReturnValue!);
    }

    private sealed record DeleteInvocationResult(object? ReturnValue, Exception? Exception);
}
