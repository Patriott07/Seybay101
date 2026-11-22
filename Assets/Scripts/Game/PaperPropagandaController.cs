using DG.Tweening;
using UnityEngine;

public class PaperPropagandaController : MonoBehaviour
{
    [SerializeField] private Transform _deskTarget;
    [SerializeField] private Transform _npcTarget;
    [SerializeField] private Transform _documentTransform;
    [SerializeField] private SpriteRenderer _sprite;
    [SerializeField] private DocPropagandaClick _documentClick;
    [SerializeField] private float _spawnDuration = 0.6f;
    [SerializeField] private float _actionDuration = 0.5f;
    [SerializeField] private int _activeSortingOrder = 20;

    private bool _isAnimating;
    private bool _isMouseOver;
    private int _initialSortingOrder;

    private void Awake()
    {
        if (_sprite == null)
            _sprite = GetComponent<SpriteRenderer>();

        if (_sprite != null)
            _initialSortingOrder = _sprite.sortingOrder;
    }

    public void SpawnFrom(Vector3 startPosition)
    {
        if (_sprite == null || _deskTarget == null)
        {
            Debug.LogWarning("[PaperPropagandaController] Referensi belum lengkap.", this);
            Finish(false);
            return;
        }

        transform.position = startPosition;
        _sprite.sortingOrder = _activeSortingOrder;
        _sprite.color = new Color(_sprite.color.r, _sprite.color.g, _sprite.color.b, 0f);

        Sequence sequence = DOTween.Sequence();
        sequence.Join(transform.DOMove(_deskTarget.position, _spawnDuration).SetEase(Ease.OutQuad));
        sequence.Join(_sprite.DOFade(1f, _spawnDuration).SetEase(Ease.OutQuad));
        sequence.OnComplete(() => _isAnimating = false);

        _isAnimating = true;
    }

    private void OnMouseEnter()
    {
        _isMouseOver = true;
    }

    private void OnMouseExit()
    {
        _isMouseOver = false;
    }

    private void OnMouseDown()
    {
        if (!Input.GetMouseButton(0))
            return;

        if (!CanInteract())
            return;

        GiveToNpc();
    }

    private void Update()
    {
        if (_isMouseOver &&
            Input.GetMouseButtonDown(1) &&
            CanInteract())
        {
            Cancel();
        }
    }

    private bool CanInteract()
    {
        return !_isAnimating &&
               !PhoneManager.IsInputTerkunci &&
               Time.timeScale > 0f;
    }

    private void GiveToNpc()
    {
        if (_npcTarget == null)
        {
            Debug.LogWarning("[PaperPropagandaController] Target NPC belum diisi.", this);
            return;
        }

        _isAnimating = true;
        transform.DOKill();

        Sequence sequence = DOTween.Sequence();
        sequence.Join(transform.DOMove(_npcTarget.position, _actionDuration).SetEase(Ease.InQuad));
        sequence.Join(_sprite.DOFade(0f, _actionDuration).SetEase(Ease.InQuad));
        sequence.OnComplete(() => Finish(true));
    }

    private void Cancel()
    {
        if (_documentTransform == null)
        {
            Debug.LogWarning("[PaperPropagandaController] Transform dokumen belum diisi.", this);
            return;
        }

        _isAnimating = true;
        transform.DOKill();

        Sequence sequence = DOTween.Sequence();
        sequence.Join(transform.DOMove(_documentTransform.position, _actionDuration).SetEase(Ease.OutQuad));
        sequence.Join(_sprite.DOFade(0f, _actionDuration).SetEase(Ease.InQuad));
        sequence.OnComplete(() => Finish(false));
    }

    private void Finish(bool wasGiven)
    {
        if (_sprite != null)
        {
            _sprite.sortingOrder = _initialSortingOrder;
            _sprite.color = new Color(_sprite.color.r, _sprite.color.g, _sprite.color.b, 1f);
        }

        gameObject.SetActive(false);

        if (_documentClick != null)
            _documentClick.SetClickable(true);

        if (wasGiven && GameEvent.OnPaperPropagandaGiven != null)
            GameEvent.OnPaperPropagandaGiven.Invoke();
    }

    private void OnDisable()
    {
        transform.DOKill();
        _isAnimating = false;
        _isMouseOver = false;
    }
}
