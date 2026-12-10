namespace UnitestProbe;

public sealed record TaskItem(string Id, string Title, bool Completed = false);

public sealed class TaskService
{
    private readonly List<TaskItem> _items = new();

    public TaskItem Add(string title)
    {
        var item = new TaskItem(Guid.NewGuid().ToString("N"), title);
        _items.Add(item);
        return item;
    }

    public void Complete(string id)
    {
        var index = FindIndex(id);
        var item = _items[index];
        _items[index] = item with { Completed = true };
    }

    public void UpdateTitle(string id, string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be blank.", nameof(title));
        }

        var index = FindIndex(id);
        var item = _items[index];
        _items[index] = item with { Title = title };
    }

    public IReadOnlyList<TaskItem> List() => _items;

    private int FindIndex(string id)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            throw new KeyNotFoundException($"Task with id '{id}' was not found.");
        }

        return index;
    }
}
