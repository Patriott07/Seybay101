using UnityEngine;

public class DocPropagandaClick : MonoBehaviour
{
    [SerializeField] private GameObject _paperObject;
    [SerializeField] private PaperPropagandaController _paperController;
    [SerializeField] private BoxCollider2D _collider;

    private void Awake()
    {
        if (_collider == null)
            _collider = GetComponent<BoxCollider2D>();
    }

    private void OnMouseDown()
    {
        if (!Input.GetMouseButton(0))
            return;

        if (!CanClick())
            return;

        if (_paperObject != null && _paperObject.activeSelf)
            return;

        if (_paperObject == null || _paperController == null || _collider == null)
        {
            Debug.LogWarning("[DocPropagandaClick] Referensi belum lengkap.", this);
            return;
        }

        _paperObject.SetActive(true);
        _paperController.SpawnFrom(transform.position);
        SetClickable(false);
    }

    private bool CanClick()
    {
        return _collider != null &&
               _collider.enabled &&
               !PhoneManager.IsInputTerkunci &&
               Time.timeScale > 0f;
    }

    public void SetClickable(bool canClick)
    {
        if (_collider != null)
            _collider.enabled = canClick;
    }
}
