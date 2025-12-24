namespace Test;

internal class Item
{
    public string Name { get; }
    public int Weight { get; }

    public Item(string name, int weight)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Weight = weight;
    }
}
