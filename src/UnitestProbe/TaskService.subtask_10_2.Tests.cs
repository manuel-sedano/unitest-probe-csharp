using Xunit;

namespace UnitestProbe;

/// <summary>
/// Runnable-suite coverage owned by subtask-10-2.
/// </summary>
public sealed class TaskServiceSubtask102Tests
{
    [Fact(DisplayName = "subtask-10-2-01: Add appends the supplied title to the list")]
    public void Subtask_10_2_01_Add_AppendsItem()
    {
        var service = new TaskService();

        var added = service.Add("native command task");
        var items = service.List();

        Assert.Equal("native command task", added.Title);
        Assert.Contains(added, items);
    }
}
