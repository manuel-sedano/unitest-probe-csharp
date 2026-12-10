using Xunit;

namespace UnitestProbe;

public class TaskServiceSubtask32Tests
{
    [Fact(DisplayName = "subtask-3-2-01")]
    public void List_NewService_ReturnsEmptyCollection()
    {
        var service = new TaskService();

        var listed = service.List();

        Assert.Empty(listed);
    }

    [Fact(DisplayName = "subtask-3-2-02")]
    public void List_AfterThreeAdds_ReturnsAllTasksInInsertionOrder()
    {
        var service = new TaskService();
        var first = service.Add("write report");
        var second = service.Add("review pull request");
        var third = service.Add("deploy release");

        var listed = service.List();

        Assert.Equal(3, listed.Count);
        Assert.Equal(new[] { first, second, third }, listed);
    }
}
