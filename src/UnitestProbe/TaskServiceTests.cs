using Xunit;
namespace UnitestProbe;
public class TaskServiceTests {
    [Fact]
    public void Add_AppendsItem() {
        var service = new TaskService();
        var item = service.Add("demo");
        Assert.Equal("demo", item.Title);
        Assert.Single(service.List());
    }
}
