namespace DSharp.Utils;

public class DWeightedList<T>
{
    private readonly List<DWeightedListItem<T>> _items = new();
    
    public T Add(T item, int weight = 50)
    {
        var weightedItem = new DWeightedListItem<T>
        {
            Item = item,
            Weight = weight
        };
        _items.Add(weightedItem);
        return item;
    }

    public int Count()
    {
        return _items.Count;
    }
    
    public IEnumerable<T> Items()
    {
        return _items.OrderBy(item => item.Weight)
            .Select(item => item.Item)
            .ToList(); 
    }
}