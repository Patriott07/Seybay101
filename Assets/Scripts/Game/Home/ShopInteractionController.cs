using DG.Tweening;
using TMPro;
using UnityEngine;

public class ShopInteractionController : MonoBehaviour
{
    [Header("Tooltip")]
    [SerializeField] private GameObject _tooltipPanel;
    [SerializeField] private RectTransform _tooltipRect;
    [SerializeField] private CanvasGroup _tooltipGroup;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _stockText;
    [SerializeField] private TMP_Text _controlsText;
    [SerializeField] private RectTransform _canvasRect;
    [SerializeField] private Vector2 _tooltipOffset = new Vector2(28f, -28f);

    [Header("Floating feedback")]
    [SerializeField] private TMP_Text _floatingText;
    [SerializeField] private RectTransform _floatingRect;
    [SerializeField] private CanvasGroup _floatingGroup;
    [SerializeField] private Vector2 _floatingOffset = new Vector2(32f, 0f);
    [SerializeField] private float _floatingHoldDuration = 1f;
    [SerializeField] private float _floatingFadeDuration = 0.45f;
    [SerializeField] private float _floatingRiseDistance = 40f;

    private Interactable3D _hoveredInteractable;
    private int _hoveredItemIndex = -1;

    private void OnEnable()
    {
        Interactable3D.HoverChanged += HandleHoverChanged;
        Interactable3D.Clicked += HandleClicked;
    }

    private void OnDisable()
    {
        Interactable3D.HoverChanged -= HandleHoverChanged;
        Interactable3D.Clicked -= HandleClicked;
        HideTooltip();
        HideFloatingFeedback();
    }

    private void Awake()
    {
        HideLegacyPopupControls();
        HideTooltip();
        HideFloatingFeedback();
    }

    private void Update()
    {
        if (_hoveredInteractable != null && _hoveredItemIndex >= 0)
            PositionAtCursor(_tooltipRect, _tooltipOffset);
    }

    private void HandleHoverChanged(Interactable3D interactable, bool isHovered)
    {
        if (interactable == null || interactable.InteractionIndex < 0)
            return;

        if (!isHovered)
        {
            if (_hoveredInteractable == interactable)
                HideTooltip();
            return;
        }

        ShopItem item = ShopStockController.Instance != null
            ? ShopStockController.Instance.GetItem(interactable.InteractionIndex)
            : null;

        if (item == null)
            return;

        _hoveredInteractable = interactable;
        _hoveredItemIndex = interactable.InteractionIndex;
        if (_nameText != null)
            _nameText.text = item.displayName;
        if (_stockText != null)
            _stockText.text = "Stok: " + item.stock;
        if (_controlsText != null)
            _controlsText.text = "+  Tambah     −  Kurang";

        if (_tooltipPanel != null)
            _tooltipPanel.SetActive(true);
        if (_tooltipGroup != null)
        {
            _tooltipGroup.alpha = 1f;
            _tooltipGroup.blocksRaycasts = false;
            _tooltipGroup.interactable = false;
        }

        PositionAtCursor(_tooltipRect, _tooltipOffset);
    }

    private void HandleClicked(Interactable3D interactable, bool isAdd)
    {
        if (interactable == null || interactable.InteractionIndex < 0)
            return;

        ShopCartController cart = ShopCartController.Instance;
        if (cart == null)
            return;

        bool changed = isAdd
            ? cart.TryAddOne(interactable.InteractionIndex)
            : cart.TryRemoveOne(interactable.InteractionIndex);

        if (!changed)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfxClick();

        ShopItem item = ShopStockController.Instance != null
            ? ShopStockController.Instance.GetItem(interactable.InteractionIndex)
            : null;
        if (item != null)
            ShowFloatingFeedback((isAdd ? "+1 " : "-1 ") + item.displayName);

        RefreshTooltip(interactable.InteractionIndex);
    }

    private void RefreshTooltip(int itemIndex)
    {
        ShopItem item = ShopStockController.Instance != null
            ? ShopStockController.Instance.GetItem(itemIndex)
            : null;
        if (item != null && _hoveredItemIndex == itemIndex && _stockText != null)
            _stockText.text = "Stok: " + item.stock;
    }

    private void PositionAtCursor(RectTransform target, Vector2 offset)
    {
        if (target == null || _canvasRect == null)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvasRect,
            (Vector2)Input.mousePosition + offset,
            null,
            out Vector2 localPoint
        );
        target.anchoredPosition = localPoint;
    }

    private void ShowFloatingFeedback(string message)
    {
        if (_floatingText == null || _floatingRect == null || _floatingGroup == null || _canvasRect == null)
            return;

        _floatingRect.DOKill();
        _floatingGroup.DOKill();
        PositionAtCursor(_floatingRect, _floatingOffset);
        _floatingText.text = message;
        _floatingGroup.alpha = 1f;
        _floatingGroup.blocksRaycasts = false;
        _floatingGroup.interactable = false;

        float startY = _floatingRect.anchoredPosition.y;
        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(_floatingHoldDuration);
        sequence.Join(_floatingRect.DOAnchorPosY(startY + _floatingRiseDistance, _floatingFadeDuration));
        sequence.Join(_floatingGroup.DOFade(0f, _floatingFadeDuration));
        sequence.OnComplete(HideFloatingFeedback);
    }

    private void HideTooltip()
    {
        _hoveredInteractable = null;
        _hoveredItemIndex = -1;
        if (_tooltipPanel != null)
            _tooltipPanel.SetActive(false);
    }

    private void HideFloatingFeedback()
    {
        if (_floatingRect != null)
            _floatingRect.DOKill();
        if (_floatingGroup != null)
        {
            _floatingGroup.DOKill();
            _floatingGroup.alpha = 0f;
        }
    }

    private void HideLegacyPopupControls()
    {
        if (_tooltipPanel == null)
            return;

        string[] names = { "Price", "Description", "Add To Cart", "Close", "Quantity Minus", "Quantity Plus" };
        foreach (string name in names)
        {
            Transform child = _tooltipPanel.transform.Find(name);
            if (child != null)
                child.gameObject.SetActive(false);
        }
    }
}
