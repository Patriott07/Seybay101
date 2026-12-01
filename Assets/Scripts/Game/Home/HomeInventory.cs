using System.Collections.Generic;
using UnityEngine;

public class HomeInventory : MonoBehaviour
{
    public static HomeInventory Instance;
    private static List<HomeItem> _savedItems = new List<HomeItem>();

    [SerializeField] private List<HomeItem> _items = new List<HomeItem>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        if (_savedItems.Count > 0)
            _items = new List<HomeItem>(_savedItems);
        else
            _savedItems = new List<HomeItem>(_items);
    }

    private void Start()
    {
        RestoreFromSave();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            _savedItems = new List<HomeItem>(_items);
    }

    public IReadOnlyList<HomeItem> Items => _items;

    public static IReadOnlyList<HomeItem> SavedItems => _savedItems;

    public void RestoreFromSave()
    {
        if (SaveManager.Instance == null || SaveManager.Instance.GetSaveData() == null)
            return;

        var saved = SaveManager.Instance.GetSaveData().inventory;
        if (saved == null || saved.Count == 0)
            return;

        _items.Clear();
        foreach (var entry in saved)
        {
            _items.Add(new HomeItem
            {
                id = entry.id,
                displayName = entry.displayName,
                amount = entry.amount,
                effect = (HomeItemEffect)entry.effect,
                value = entry.value
            });
        }

        _savedItems = new List<HomeItem>(_items);
    }

    public static void AddPersistentItem(HomeItem item)
    {
        if (item != null)
            _savedItems.Add(item);
    }

    public void Consume(HomeItem item)
    {
        if (item == null)
            return;

        item.amount--;
        if (item.amount <= 0)
            _items.Remove(item);

        _savedItems = new List<HomeItem>(_items);
    }

    public void AddItem(HomeItem item)
    {
        if (item == null)
            return;

        _items.Add(item);
        _savedItems = new List<HomeItem>(_items);
    }
}
