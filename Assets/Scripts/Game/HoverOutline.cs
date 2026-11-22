using UnityEngine;
using RoamMoon.SimpleOutline;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class HoverOutline : MonoBehaviour
{
    [Tooltip("SpriteOutlineEffect yang diatur saat hover. Kosongkan untuk mencari pada objek ini atau child.")]
    [SerializeField] private SpriteOutlineEffect _targetOutline;

    [Tooltip("Sembunyikan outline saat Desk View / kamera Scene Pasport & Ticket aktif. Aktifkan untuk paspor dan tiket.")]
    [SerializeField] private bool _ignoreInDeskView;

    [Tooltip("Pastikan outline tersembunyi saat play dimulai.")]
    [SerializeField] private bool _hideOnStart = true;

    private bool _isHovering;
    private bool _isReady;
    private Color _originalColor;
    private float _originalThickness;

    private void Awake()
    {
        if (_targetOutline == null)
            _targetOutline = GetComponent<SpriteOutlineEffect>();

        if (_targetOutline == null)
            _targetOutline = GetComponentInChildren<SpriteOutlineEffect>(true);

        if (_targetOutline == null)
        {
            Debug.LogWarning("[HoverOutline] Tidak ada SpriteOutlineEffect pada " + name + ".", this);
            enabled = false;
            return;
        }

        if (_targetOutline.GetComponent<SpriteRenderer>() == null)
        {
            Debug.LogWarning(
                "[HoverOutline] SpriteOutlineEffect pada " + _targetOutline.name +
                " tidak memiliki SpriteRenderer.", this);
            enabled = false;
            return;
        }

        _isReady = true;
        _originalColor = _targetOutline.OutlineColor;
        _originalThickness = _targetOutline.Thickness;

        if (!_targetOutline.enabled)
            _targetOutline.enabled = true;

        if (_hideOnStart)
            Hide();
    }

    private void OnEnable()
    {
        if (_isReady && _hideOnStart)
            Hide();
    }

    private void OnDisable()
    {
        _isHovering = false;

        if (_isReady)
            Hide();
    }

    private void OnMouseEnter()
    {
        _isHovering = true;
        Refresh();
    }

    private void OnMouseExit()
    {
        _isHovering = false;
        Refresh();
    }

    private void Update()
    {
        if (_isHovering)
            Refresh();
    }

    private void Refresh()
    {
        if (!_isReady)
            return;

        if (_isHovering && !IsBlocked())
            Show();
        else
            Hide();
    }

    private bool IsBlocked()
    {
        return _ignoreInDeskView && DeskViewController.IsViewOpen;
    }

    private void Show()
    {
        if (_targetOutline == null)
            return;

        _targetOutline.Thickness = _originalThickness;
        _targetOutline.OutlineColor = _originalColor;
    }

    private void Hide()
    {
        if (_targetOutline == null)
            return;

        _targetOutline.Thickness = 0f;

        if (_targetOutline.OutlineColor.a > 0f)
            _targetOutline.OutlineColor = new Color(
                _originalColor.r,
                _originalColor.g,
                _originalColor.b,
                0f);
    }
}
