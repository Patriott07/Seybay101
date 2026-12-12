using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class Interactable3D : MonoBehaviour
{
    [SerializeField] private GameObject _outlineObject;
    [SerializeField] private string _label;
    [SerializeField] private int _interactionIndex = -1;
    [SerializeField] private UnityEvent _onInteract = new UnityEvent();

    private MeshRenderer _meshRenderer;
    private MaterialPropertyBlock _propertyBlock;

    public static event Action<Interactable3D, bool> HoverChanged;
    public static event Action<Interactable3D, bool> Clicked;

    public string Label => _label;
    public int InteractionIndex => _interactionIndex;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _propertyBlock = new MaterialPropertyBlock();
        SetHighlight(0f);
    }

    private void OnMouseEnter()
    {
        SetHighlight(1f);
        if (_outlineObject != null)
            _outlineObject.SetActive(true);

        HoverChanged?.Invoke(this, true);
    }

    private void OnMouseExit()
    {
        SetHighlight(0f);
        if (_outlineObject != null)
            _outlineObject.SetActive(false);

        HoverChanged?.Invoke(this, false);
    }

    private void OnMouseDown()
    {
        if (!Input.GetMouseButton(0))
            return;

        if (PhoneManager.IsInputTerkunci || Time.timeScale == 0f)
            return;

        SetHighlight(0f);

        if (_interactionIndex >= 0)
        {
            Clicked?.Invoke(this, true);
            return;
        }

        _onInteract.Invoke();
    }

    private void OnMouseOver()
    {
        if (_interactionIndex < 0 || !Input.GetMouseButtonDown(1))
            return;

        if (PhoneManager.IsInputTerkunci || Time.timeScale == 0f)
            return;

        Clicked?.Invoke(this, false);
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
