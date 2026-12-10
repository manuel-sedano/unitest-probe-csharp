namespace UnitestProbe;

public sealed record TaskItem(string Id, string Title, bool Completed = false);

public sealed class TaskService
{
    private readonly List<TaskItem> _items = new();

    public TaskItem Add(string title)
    {
        ValidateTitle(title);

        var item = new TaskItem(Guid.NewGuid().ToString("N"), title);
        _items.Add(item);
        return item;
    }

    public IReadOnlyList<TaskItem> List() => _items;

    public void Complete(string id)
    {
        var index = FindIndex(id);
        _items[index] = _items[index] with { Completed = true };
    }

    public void Rename(string id, string title)
    {
        ValidateTitle(title);

        var index = FindIndex(id);
        _items[index] = _items[index] with { Title = title };
    }

    public void Delete(string id)
    {
        _items.RemoveAt(FindIndex(id));
    }

    private int FindIndex(string id)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            throw new KeyNotFoundException($"No task exists with id '{id}'.");
        }

        return index;
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cannot be blank.", nameof(title));
        }
    }
}
