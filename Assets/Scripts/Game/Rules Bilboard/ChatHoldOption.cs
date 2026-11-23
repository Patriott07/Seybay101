using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChatHoldOption : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private Image _background;
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _label;
    [SerializeField] private Color _startColor = Color.white;
    [SerializeField] private Color _endColor = Color.gray;
    [Min(0.1f)] [SerializeField] private float _holdDuration = 0.6f;
    [SerializeField] private float _minWidth = 280f;
    [SerializeField] private float _maxWidth = 820f;
    [SerializeField] private float _widthPadding = 80f;

    public event Action HoldCompleted;

    private bool _isHolding;
    private bool _interactable = true;
    private float _elapsed;
    private RectTransform _buttonRect;

    void Awake()
    {
        _buttonRect = GetComponent<RectTransform>();
    }

    public void Configure(string text)
    {
        string value = text ?? string.Empty;

        if (_label != null)
            _label.text = value;

        if (_buttonRect != null)
        {
            float fontSize = _label != null && _label.fontSize > 0f ? _label.fontSize : 24f;
            float estimated = value.Length * fontSize * 0.55f;
            float width = Mathf.Clamp(estimated + _widthPadding, _minWidth, _maxWidth);
            _buttonRect.sizeDelta = new Vector2(width, _buttonRect.sizeDelta.y);
        }

        ResetProgress();
    }

    public void SetInteractable(bool value)
    {
        _interactable = value;
        if (!value)
            ResetProgress();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!_interactable)
            return;

        if (PhoneManager.IsInputTerkunci || Time.timeScale == 0f)
            return;

        _isHolding = true;
        _elapsed = 0f;
    }

    public void OnPointerUp(PointerEventData eventData) => ResetProgress();

    public void OnPointerExit(PointerEventData eventData) => ResetProgress();

    private void Update()
    {
        if (!_isHolding)
            return;

        _elapsed += Time.unscaledDeltaTime;
        float progress = Mathf.Clamp01(_elapsed / _holdDuration);

        if (_fill != null)
            _fill.fillAmount = progress;

        if (_background != null)
            _background.color = Color.Lerp(_startColor, _endColor, progress);

        if (_elapsed < _holdDuration)
            return;

        ResetProgress();
        if (HoldCompleted != null)
            HoldCompleted.Invoke();
    }

    private void ResetProgress()
    {
        _isHolding = false;
        _elapsed = 0f;

        if (_fill != null)
            _fill.fillAmount = 0f;

        if (_background != null)
            _background.color = _startColor;
    }

    private void OnDisable()
    {
        ResetProgress();
    }
}
