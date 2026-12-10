using Xunit;

namespace UnitestProbe;

public class TaskServiceTests
{
    [Fact(DisplayName = "subtask-10-1-01: Task service tests use the colocated UnitestProbe convention")]
    public void Subtask_10_1_01_TaskServiceTests_UsesUnitestProbeTestConvention()
    {
        Assert.Equal(typeof(TaskService).Namespace, typeof(TaskServiceTests).Namespace);
        Assert.EndsWith("Tests", nameof(TaskServiceTests));
    }

    [Fact(DisplayName = "subtask-10-1-02: Add creates a default incomplete task visible in the list")]
    public void Subtask_10_1_02_Add_ReturnsDefaultIncompleteItemIncludedInList()
    {
        var service = new TaskService();

        var item = service.Add("demo");

        Assert.False(string.IsNullOrWhiteSpace(item.Id));
        Assert.Equal("demo", item.Title);
        Assert.False(item.Completed);
        Assert.Contains(item, service.List());
    }
}
