using System.Reflection;
using System.Runtime.ExceptionServices;
using Xunit;

namespace UnitestProbe;

public class TaskServiceCompletionSubtask_4_1Tests
{
    [Fact(DisplayName = "subtask-4-1-01: completing an existing task retains its identity and title")]
    public void Subtask_4_1_01_CompleteExistingTask_SetsCompletedAndRetainsIdentity()
    {
        var service = new TaskService();
        var added = service.Add("write tests");

        InvokeCompletionOperation(service, added.Id);

        var listed = Assert.Single(service.List());
        Assert.True(listed.Completed);
        Assert.Equal(added.Id, listed.Id);
        Assert.Equal(added.Title, listed.Title);
    }

    [Fact(DisplayName = "subtask-4-1-02: completing a task affects only the requested task")]
    public void Subtask_4_1_02_CompleteRequestedTask_LeavesOtherTaskIncomplete()
    {
        var service = new TaskService();
        var selected = service.Add("selected");
        var other = service.Add("other");

        InvokeCompletionOperation(service, selected.Id);

        var items = service.List();
        Assert.Equal(2, items.Count);
        Assert.True(Assert.Single(items, item => item.Id == selected.Id).Completed);
        Assert.False(Assert.Single(items, item => item.Id == other.Id).Completed);
    }

    [Fact(DisplayName = "subtask-4-1-03: completing an unknown ID fails without changing tasks")]
    public void Subtask_4_1_03_CompleteUnknownTask_ThrowsAndDoesNotAlterItems()
    {
        var service = new TaskService();
        service.Add("first");
        service.Add("second");
        var before = service.List().ToArray();

        Assert.ThrowsAny<Exception>(() => InvokeCompletionOperation(service, "unknown-task-id"));

        Assert.Equal(before, service.List());
    }

    private static void InvokeCompletionOperation(TaskService service, string taskId)
    {
        var operation = typeof(TaskService)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .SingleOrDefault(method =>
                (method.Name.Contains("Complete", StringComparison.OrdinalIgnoreCase) ||
                 method.Name.Contains("Toggle", StringComparison.OrdinalIgnoreCase)) &&
                method.GetParameters() is [{ ParameterType: var parameterType }] &&
                parameterType == typeof(string));

        if (operation is null)
        {
            throw new InvalidOperationException(
                "TaskService must expose a public complete- or toggle-by-ID operation that accepts a string ID.");
        }

        try
        {
            operation.Invoke(service, [taskId]);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }
}
