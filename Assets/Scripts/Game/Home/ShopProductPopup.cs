using TMPro;
using UnityEngine;

public class ShopProductPopup : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _priceText;
    [SerializeField] private TMP_Text _stockText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private TMP_Text _quantityText;

    private int _currentIndex = -1;
    private int _quantity = 1;

    private void Awake()
    {
        if (_panel != null)
            _panel.SetActive(false);
    }

    public void Show(int index)
    {
        ShopItem item = ShopStockController.Instance != null
            ? ShopStockController.Instance.GetItem(index)
            : null;

        if (item == null)
            return;

        _currentIndex = index;
        _quantity = 1;

        RefreshView();

        if (_panel != null)
            _panel.SetActive(true);
    }

    public void RefreshView()
    {
        ShopItem item = ShopStockController.Instance != null && _currentIndex >= 0
            ? ShopStockController.Instance.GetItem(_currentIndex)
            : null;

        if (item == null)
            return;

        _quantity = Mathf.Clamp(_quantity, 1, Mathf.Max(1, item.stock));

        if (_nameText != null) _nameText.text = item.displayName;
        if (_priceText != null) _priceText.text = "Harga: " + item.price + " / pcs";
        if (_stockText != null) _stockText.text = "Stok: " + item.stock;
        if (_descriptionText != null) _descriptionText.text = item.description ?? string.Empty;
        if (_quantityText != null) _quantityText.text = "Jumlah: " + _quantity + "   Total: " + (item.price * _quantity);
    }

    public void IncreaseQuantity()
    {
        _quantity++;
        RefreshView();
    }

    public void DecreaseQuantity()
    {
        _quantity--;
        RefreshView();
    }

    public void AddToCart()
    {
        if (_currentIndex < 0 || ShopCartController.Instance == null)
            return;

        ShopCartController.Instance.Add(_currentIndex, _quantity);
        RefreshView();
        Close();
    }

    public void Close()
    {
        _currentIndex = -1;

        if (_panel != null)
            _panel.SetActive(false);
    }
}
