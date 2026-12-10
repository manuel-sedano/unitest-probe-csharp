namespace UnitestProbe;
public sealed record TaskItem(string Id, string Title, bool Completed = false);
public sealed class TaskService {
    private readonly List<TaskItem> _items = new();
    public TaskItem Add(string title) {
        var item = new TaskItem(Guid.NewGuid().ToString("N"), title);
        _items.Add(item);
        return item;
    }
    public TaskItem Complete(string id) {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0) {
            throw new KeyNotFoundException($"Task with ID '{id}' was not found.");
        }

        var completed = _items[index] with { Completed = true };
        _items[index] = completed;
        return completed;
    }
    public IReadOnlyList<TaskItem> List() => _items;
}
