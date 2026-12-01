using DG.Tweening;
using UnityEngine;

public class HomeRoomNavigator : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private Transform[] _roomAnchors;
    [SerializeField] private float _moveDuration = 0.6f;

    private int _currentIndex;
    private bool _isMoving;

    public int CurrentIndex => _currentIndex;

    private void Start()
    {
        if (_camera == null)
            _camera = Camera.main;

        if (_roomAnchors == null || _roomAnchors.Length == 0 || _camera == null)
        {
            Debug.LogWarning("[HomeRoomNavigator] Camera atau room anchors belum diisi.", this);
            return;
        }

        _currentIndex = 0;
        _camera.transform.position = _roomAnchors[_currentIndex].position;
    }

    public void MoveNext()
    {
        Move(1);
    }

    public void MovePrevious()
    {
        Move(-1);
    }

    private void Move(int direction)
    {
        if (_isMoving || _camera == null || _roomAnchors == null || _roomAnchors.Length == 0)
            return;

        if (PhoneManager.IsInputTerkunci || Time.timeScale == 0f)
            return;

        int target = Mathf.Clamp(_currentIndex + direction, 0, _roomAnchors.Length - 1);
        if (target == _currentIndex)
            return;

        _isMoving = true;
        _currentIndex = target;

        _camera.transform.DOKill();
        _camera.transform.DOMove(_roomAnchors[target].position, _moveDuration)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => _isMoving = false);
    }
}
