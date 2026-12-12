using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class CartEntry
{
    public int itemIndex;
    public int quantity;
}

public class ShopCartController : MonoBehaviour
{
    public static ShopCartController Instance;

    [SerializeField]
    private List<CartEntry> _entries = new List<CartEntry>();

    [SerializeField]
    private TMP_Text[] _rowLabels = new TMP_Text[3];

    [SerializeField]
    private TMP_Text _totalText;

    [SerializeField]
    private Button buttonCheckout;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private int _selectedRow;

    private void Start()
    {
        buttonCheckout.interactable = false;
        Refresh();
    }

    public void OpenCheckoutButton()
    {
        if (GetTotal() < 0)
        {
            buttonCheckout.interactable = false;
            return;
        }
        buttonCheckout.interactable = true;
    }

    public void CloseCheckoutButton() => buttonCheckout.interactable = false;

    public void SelectRow0() => _selectedRow = 0;

    public void SelectRow1() => _selectedRow = 1;

    public void SelectRow2() => _selectedRow = 2;

    public void DecreaseSelected() => ChangeQuantity(_selectedRow, -1);

    public void IncreaseSelected() => ChangeQuantity(_selectedRow, 1);

    public void RemoveSelected() => Remove(_selectedRow);

    public void Add(int itemIndex)
    {
        Add(itemIndex, 1);
    }

    public void Add(int itemIndex, int amount)
    {
        if (amount <= 0 || ShopStockController.Instance == null)
            return;

        if (!ShopStockController.Instance.HasStock(itemIndex))
            return;

        ShopItem item = ShopStockController.Instance.GetItem(itemIndex);
        int allowed = Mathf.Min(amount, item.stock - GetCartQuantity(itemIndex));
        if (allowed <= 0)
            return;

        CartEntry entry = _entries.Find(e => e.itemIndex == itemIndex);
        if (entry == null)
        {
            entry = new CartEntry { itemIndex = itemIndex, quantity = 0 };
            _entries.Add(entry);
        }

        entry.quantity += allowed;
        Refresh();
    }

    public bool TryAddOne(int itemIndex)
    {
        int before = GetCartQuantity(itemIndex);
        Add(itemIndex, 1);
        return GetCartQuantity(itemIndex) > before;
    }

    public bool TryRemoveOne(int itemIndex)
    {
        CartEntry entry = _entries.Find(e => e.itemIndex == itemIndex);
        if (entry == null)
            return false;

        entry.quantity--;
        if (entry.quantity <= 0)
            _entries.Remove(entry);

        Refresh();
        return true;
    }

    private int GetCartQuantity(int itemIndex)
    {
        CartEntry entry = _entries.Find(e => e.itemIndex == itemIndex);
        return entry != null ? entry.quantity : 0;
    }

    public void SetActiveTrue() => gameObject.SetActive(true);
    public void SetActiveFalse() => gameObject.SetActive(false);

    public void ToggleShow()
    {
        if (gameObject.activeInHierarchy)
            gameObject.SetActive(false);
        else
            gameObject.SetActive(true);
    }

    public void ChangeQuantity(int row, int delta)
    {
        if (row < 0 || row >= _entries.Count)
            return;

        CartEntry entry = _entries[row];
        if (ShopStockController.Instance != null)
        {
            ShopItem item = ShopStockController.Instance.GetItem(entry.itemIndex);
            if (item != null && delta > 0 && entry.quantity >= item.stock)
                return;
        }

        entry.quantity += delta;
        if (entry.quantity <= 0)
            _entries.RemoveAt(row);

        Refresh();
    }

    public void Remove(int row)
    {
        if (row < 0 || row >= _entries.Count)
            return;

        _entries.RemoveAt(row);
        Refresh();
    }

    public void DecreaseRow0() => ChangeQuantity(0, -1);

    public void IncreaseRow0() => ChangeQuantity(0, 1);

    public void RemoveRow0() => Remove(0);

    public void DecreaseRow1() => ChangeQuantity(1, -1);

    public void IncreaseRow1() => ChangeQuantity(1, 1);

    public void RemoveRow1() => Remove(1);

    public void DecreaseRow2() => ChangeQuantity(2, -1);

    public void IncreaseRow2() => ChangeQuantity(2, 1);

    public void RemoveRow2() => Remove(2);

    public void Checkout()
    {
        if (ShopStockController.Instance == null || SaveManager.Instance == null)
            return;

        int total = GetTotal();
        int cash =
            SaveManager.Instance.GetSaveData() != null
                ? SaveManager.Instance.GetSaveData().playerCash
                : 0;

        if (cash < total)
            return;

        if (!SaveManager.Instance.SpendMoney(total))
            return;

        foreach (CartEntry entry in _entries)
        {
            ShopItem item = ShopStockController.Instance.GetItem(entry.itemIndex);
            if (item == null)
                continue;

            ShopStockController.Instance.ReduceStock(entry.itemIndex, entry.quantity);
            HomeInventory.AddPersistentItem(
                new HomeItem
                {
                    id = item.id,
                    displayName = item.displayName,
                    amount = entry.quantity,
                    effect = item.effect,
                    value = 30,
                }
            );
        }

        _entries.Clear();
        SaveManager.Instance.SaveGame();
        Refresh();
    }

    private int GetTotal()
    {
        int total = 0;
        foreach (CartEntry entry in _entries)
        {
            ShopItem item =
                ShopStockController.Instance != null
                    ? ShopStockController.Instance.GetItem(entry.itemIndex)
                    : null;

            if (item != null)
                total += item.price * entry.quantity;
        }

        return total;
    }

    private void Refresh()
    {
        for (int i = 0; i < _rowLabels.Length; i++)
        {
            if (_rowLabels[i] == null)
                continue;

            if (i >= _entries.Count)
            {
                _rowLabels[i].text = "-";
                continue;
            }

            CartEntry entry = _entries[i];
            ShopItem item =
                ShopStockController.Instance != null
                    ? ShopStockController.Instance.GetItem(entry.itemIndex)
                    : null;

            _rowLabels[i].text =
                item != null
                    ? item.displayName
                        + " x"
                        + entry.quantity
                        + "  ("
                        + (item.price * entry.quantity)
                        + ")"
                    : "-";
        }

        if (_totalText != null)
            _totalText.text = "Total: " + GetTotal();
    }
}
