using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShopItem
{
    public string id;
    public string displayName;
    [TextArea(2, 4)] public string description;
    public int price;
    public int stock;
    public HomeItemEffect effect;
}

public class ShopStockController : MonoBehaviour
{
    public static ShopStockController Instance;

    [SerializeField] private List<ShopItem> _items = new List<ShopItem>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public IReadOnlyList<ShopItem> Items => _items;

    public ShopItem GetItem(int index)
    {
        return index >= 0 && index < _items.Count ? _items[index] : null;
    }

    public bool HasStock(int index)
    {
        ShopItem item = GetItem(index);
        return item != null && item.stock > 0;
    }

    public void ReduceStock(int index, int amount)
    {
        ShopItem item = GetItem(index);
        if (item == null)
            return;

        item.stock = Mathf.Max(0, item.stock - amount);
    }
}
