namespace UnitestProbe;
public sealed record TaskItem(string Id, string Title, bool Completed = false);
public sealed class TaskService {
    private readonly List<TaskItem> _items = new();
    public TaskItem Add(string title) {
        if (string.IsNullOrWhiteSpace(title)) {
            throw new ArgumentException("Title cannot be blank.", nameof(title));
        }

        var item = new TaskItem(Guid.NewGuid().ToString("N"), title);
        _items.Add(item);
        return item;
    }
    public IReadOnlyList<TaskItem> List() => _items;
}
