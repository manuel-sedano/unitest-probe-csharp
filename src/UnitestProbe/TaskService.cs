namespace UnitestProbe;
public sealed record TaskItem(string Id, string Title, bool Completed = false);
public sealed class TaskService {
    private readonly List<TaskItem> _items = new();
    public TaskItem Add(string title) {
        var item = new TaskItem(Guid.NewGuid().ToString("N"), title);
        _items.Add(item);
        return item;
    }
    public IReadOnlyList<TaskItem> List() => _items;

    public bool Remove(string id) {
        var item = _items.Find(item => item.Id == id);
        if (item is null) {
            return false;
        }

        _items.Remove(item);
        return true;
    }
}
