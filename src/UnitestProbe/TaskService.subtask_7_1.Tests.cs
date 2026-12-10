using System.Reflection;
using Xunit;

namespace UnitestProbe;

public class TaskServiceSubtask_7_1Tests
{
    [Fact(DisplayName = "subtask-7-1-01")]
    public void Subtask_7_1_01_Add_RejectsEmptyTitleWithoutAddingTask()
    {
        var service = new TaskService();

        Assert.Throws<ArgumentException>(() => service.Add(""));

        Assert.Empty(service.List());
    }

    [Fact(DisplayName = "subtask-7-1-02")]
    public void Subtask_7_1_02_Add_RejectsWhitespaceOnlyTitleWithoutAddingTask()
    {
        var service = new TaskService();

        Assert.Throws<ArgumentException>(() => service.Add("   "));

        Assert.Empty(service.List());
    }

    [Fact(DisplayName = "subtask-7-1-03")]
    public void Subtask_7_1_03_Rename_RejectsEmptyTitleAndPreservesOriginalTitle()
    {
        var service = new TaskService();
        var task = service.Add("original title");

        var exception = Assert.Throws<TargetInvocationException>(
            () => GetRenameMethod().Invoke(service, [task.Id, ""]));

        Assert.IsType<ArgumentException>(exception.InnerException);
        Assert.Equal("original title", Assert.Single(service.List()).Title);
    }

    [Fact(DisplayName = "subtask-7-1-04")]
    public void Subtask_7_1_04_Rename_RejectsWhitespaceOnlyTitleAndPreservesOriginalTitle()
    {
        var service = new TaskService();
        var task = service.Add("original title");

        var exception = Assert.Throws<TargetInvocationException>(
            () => GetRenameMethod().Invoke(service, [task.Id, " \t "]));

        Assert.IsType<ArgumentException>(exception.InnerException);
        Assert.Equal("original title", Assert.Single(service.List()).Title);
    }

    private static MethodInfo GetRenameMethod()
    {
        var renameMethod = typeof(TaskService).GetMethod("Rename", [typeof(string), typeof(string)]);
        Assert.NotNull(renameMethod);
        return renameMethod!;
    }
}
