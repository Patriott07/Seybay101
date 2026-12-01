using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FamilyStatusPopup : MonoBehaviour
{
    public static FamilyStatusPopup Instance;

    [SerializeField] private Camera _camera;
    [SerializeField] private RectTransform _panel;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _moodText;
    [SerializeField] private Image _fillStarving;
    [SerializeField] private Image _fillSick;
    [SerializeField] private Image _fillMutation;
    [SerializeField] private TMP_Text _valueStarving;
    [SerializeField] private TMP_Text _valueSick;
    [SerializeField] private TMP_Text _valueMutation;
    [SerializeField] private Vector2 _screenOffset = new Vector2(24f, 0f);

    private FamilyMemberView _current;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        if (_panel != null)
            _panel.gameObject.SetActive(false);
    }

    public void Show(FamilyMemberView source)
    {
        if (source == null)
            return;

        _current = source;
        var status = source.Status;

        if (_nameText != null)
            _nameText.text = status.name;

        if (_moodText != null)
            _moodText.text = status.mood.ToString();

        SetBar(_fillStarving, _valueStarving, status.starving);
        SetBar(_fillSick, _valueSick, status.sick);
        SetBar(_fillMutation, _valueMutation, status.mutasi);

        if (_panel != null)
            _panel.gameObject.SetActive(true);

        UpdatePosition();
    }

    public void Hide(FamilyMemberView source)
    {
        if (_current != source)
            return;

        _current = null;

        if (_panel != null)
            _panel.gameObject.SetActive(false);
    }

    public void Refresh(FamilyMemberView source)
    {
        if (_current == source)
            Show(source);
    }

    private void LateUpdate()
    {
        if (_current != null)
            UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (_panel == null || _current == null)
            return;

        Camera cam = _camera != null ? _camera : Camera.main;
        if (cam == null)
            return;

        Vector3 screen = cam.WorldToScreenPoint(_current.AnchorPosition);
        _panel.position = new Vector2(screen.x + _screenOffset.x, screen.y + _screenOffset.y);
    }

    private static void SetBar(Image fill, TMP_Text label, int value)
    {
        float normalized = Mathf.Clamp01(value / 100f);

        if (fill != null)
            fill.fillAmount = normalized;

        if (label != null)
            label.text = value.ToString();
    }
}
