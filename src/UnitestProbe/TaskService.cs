namespace UnitestProbe;
public sealed record TaskItem(string Id, string Title, bool Completed = false);
public sealed class TaskService {
    private readonly List<TaskItem> _items = new();

    public TaskItem Add(string title) {
        ValidateTitle(title);

        var item = new TaskItem(Guid.NewGuid().ToString("N"), title);
        _items.Add(item);
        return item;
    }

    public TaskItem Rename(string id, string title) {
        ValidateTitle(title);

        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0) {
            throw new KeyNotFoundException($"Task with id '{id}' was not found.");
        }

        var renamedItem = _items[index] with { Title = title };
        _items[index] = renamedItem;
        return renamedItem;
    }

    public IReadOnlyList<TaskItem> List() => _items;

    private static void ValidateTitle(string title) {
        if (string.IsNullOrWhiteSpace(title)) {
            throw new ArgumentException("Task title cannot be empty or whitespace.", nameof(title));
        }
    }
}
