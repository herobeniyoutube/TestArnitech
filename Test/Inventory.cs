namespace Test;

internal class Inventory
{
    private readonly int _maxWeight = 100;
    private readonly Dictionary<string, Stack<int>> _items = new(StringComparer.OrdinalIgnoreCase);
    private int _currentWeight = 0;
    private readonly object _inventoryLock = new();

    public IReadOnlyList<Item> Items
    {
        get
        {
            lock (_inventoryLock)
            {
                return _items
                    .Select(x => new Item(x.Key, x.Value.Sum()))
                    .ToList();
            }
        }
    }

    public void AddItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_inventoryLock)
        {
            if (item.Weight + _currentWeight > _maxWeight)
            {
                throw new ArgumentException("Cannot add new item due to max weight restrictions");
            }

            if (_items.TryGetValue(item.Name, out var weights))
            {
                weights.Push(item.Weight);
                _currentWeight += item.Weight;
                return;
            }

            _items[item.Name] = new Stack<int>([item.Weight]);
            _currentWeight += item.Weight;
        }
    }

    public bool RemoveItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_inventoryLock)
        {
            if (!_items.TryGetValue(item.Name, out var weights))
            {
                throw new ArgumentException($"Item {item.Name} not found");
            }

            var removedWeight = weights.Pop();
            _currentWeight -= removedWeight;

            if (weights.Count > 0)
            {
                return false;
            }

            _items.Remove(item.Name);
            return true;
        }
    }

    public Item? FindItem(string name)
    {
        lock (_inventoryLock)
        {
            if (_items.TryGetValue(name, out var weights))
            {
                return new Item(name, weights.Sum());
            }
        }

        return null;
    }

    public IEnumerable<Item> FindItems(string word)
    {
        ArgumentNullException.ThrowIfNull(word);

        lock (_inventoryLock)
        {
            return _items
                .Where(x => x.Key.Contains(word, StringComparison.OrdinalIgnoreCase))
                .Select(x => new Item(x.Key, x.Value.Sum()))
                .ToList();
        }
    }
}
