
using Godot;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public sealed class Catalog<T> : IReadOnlyCollection<T>, IEnumerable<T> where T : GameData
{
    private readonly Dictionary<string, T> _items = new();

    public Catalog(IEnumerable<T> items)
    {
        foreach(var item in items)
        {
            if (!_items.TryAdd(item.Id, item))
                GD.PushError($"{typeof(T).Name}: Id duplicado '{item.Id}' ({item.ResourcePath})");
        }
    }

    public int Count => _items.Count;

    public IReadOnlyList<T> All()
    {
        return _items.Values.ToList().AsReadOnly();
    }

    public T GetById(string id) => _items[id];

    public bool TryGetById(string id, out T? item) => _items.TryGetValue(id, out item);

    public IEnumerator<T> GetEnumerator()
    {
        return _items.Values.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _items.Values.GetEnumerator();
    }
}