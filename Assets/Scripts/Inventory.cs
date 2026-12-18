using System.Collections.Generic;
using UnityEngine;

public sealed class Inventory : MonoBehaviour
{
    [SerializeField, Min(1)] private int capacity = 4;
    private readonly List<ItemData> items = new List<ItemData>();
    public int Count => items.Count;
    public int Capacity => Mathf.Max(1, capacity);
    public bool TryAdd(ItemData item)
    {
        if (item == null || Count >= Capacity) return false;
        items.Add(item);
        return true;
    }
    public int Total(ItemKind kind)
    {
        int result = 0;
        foreach (ItemData item in items)
            if (item != null && item.Kind == kind) result += item.Amount;
        return result;
    }
    public void Deliver(out int cabbage, out int repair)
    {
        cabbage = Total(ItemKind.Cabbage);
        repair = Total(ItemKind.Repair);
        items.Clear();
    }
}
