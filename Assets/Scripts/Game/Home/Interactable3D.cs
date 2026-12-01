using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class Interactable3D : MonoBehaviour
{
    [SerializeField] private GameObject _outlineObject;
    [SerializeField] private string _label;
    [SerializeField] private UnityEvent _onInteract = new UnityEvent();

    private MeshRenderer _meshRenderer;
    private MaterialPropertyBlock _propertyBlock;

    public string Label => _label;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _propertyBlock = new MaterialPropertyBlock();
        SetHighlight(0f);
    }

    private void OnMouseEnter()
    {
        SetHighlight(1f);
        _outlineObject.SetActive(true);
    }

    private void OnMouseExit()
    {
        SetHighlight(0f);
        _outlineObject.SetActive(false);
    }

    private void OnMouseDown()
    {
        if (!Input.GetMouseButton(0))
            return;

        if (PhoneManager.IsInputTerkunci || Time.timeScale == 0f)
            return;

        SetHighlight(0f);
        _onInteract.Invoke();
    }

    private void SetHighlight(float value)
    {
        if (_meshRenderer == null)
            return;

        _meshRenderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetFloat("_Highlight", value);
        _meshRenderer.SetPropertyBlock(_propertyBlock);
    }
}
