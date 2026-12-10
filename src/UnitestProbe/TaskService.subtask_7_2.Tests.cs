using Xunit;

namespace UnitestProbe;

public class TaskServiceSubtask_7_2Tests
{
    [Fact(DisplayName = "task-7-2-01")]
    public void Task_7_2_01_Add_RejectsBlankTitlesWithoutAddingTasks()
    {
        var service = new TaskService();

        foreach (var blankTitle in new[] { "", " \t " })
        {
            Assert.Throws<ArgumentException>(() => service.Add(blankTitle));
            Assert.Empty(service.List());
        }
    }

    [Fact(DisplayName = "task-7-2-02")]
    public void Task_7_2_02_Rename_RejectsBlankTitlesAndPreservesOriginalTitle()
    {
        var service = new TaskService();
        var task = service.Add("original title");

        foreach (var blankTitle in new[] { "", " \t " })
        {
            Assert.Throws<ArgumentException>(() => service.Rename(task.Id, blankTitle));
            Assert.Equal("original title", Assert.Single(service.List()).Title);
        }
    }
}
