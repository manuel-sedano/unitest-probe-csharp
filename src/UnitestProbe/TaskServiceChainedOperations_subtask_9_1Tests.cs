using System.Reflection;
using Xunit;

namespace UnitestProbe;

public class TaskServiceChainedOperations_subtask_9_1Tests
{
    [Fact(DisplayName = "subtask-9-1-chain-add-complete-rename-delete")]
    public void AddCompleteRenameDelete_OnSameTask_PreservesCompletionUntilDeletion()
    {
        var service = new TaskService();

        var added = service.Add("initial title");

        Assert.False(string.IsNullOrWhiteSpace(added.Id));
        Assert.False(added.Completed);

        InvokeRequired(service, "Complete", added.Id);
        InvokeRequired(service, "Rename", added.Id, "renamed title");

        var renamed = Assert.Single(service.List(), item => item.Id == added.Id);
        Assert.True(renamed.Completed);
        Assert.Equal("renamed title", renamed.Title);

        InvokeRequired(service, "Delete", added.Id);

        Assert.DoesNotContain(service.List(), item => item.Id == added.Id);
    }

    private static void InvokeRequired(TaskService service, string methodName, params string[] arguments)
    {
        var parameterTypes = arguments.Select(_ => typeof(string)).ToArray();
        var method = typeof(TaskService).GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.Public,
            binder: null,
            types: parameterTypes,
            modifiers: null);

        Assert.True(method is not null, $"TaskService must expose {methodName} with the required parameters.");
        method!.Invoke(service, arguments);
    }
}
