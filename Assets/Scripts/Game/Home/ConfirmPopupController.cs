using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ConfirmPopupController : MonoBehaviour
{
    public static ConfirmPopupController Instance;

    [SerializeField] private GameObject _panel;
    [SerializeField] private string _message = "Pergi Berbelanja?";
    [SerializeField] private string _sceneOnYes = "Shop_agent";
    [SerializeField] private Button _yesButton;
    [SerializeField] private Button _noButton;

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
            _panel.SetActive(false);

        if (_yesButton != null)
            _yesButton.onClick.AddListener(OnYes);

        if (_noButton != null)
            _noButton.onClick.AddListener(Hide);
    }

    public void ShowShopConfirm()
    {
        if (_panel != null)
            _panel.SetActive(true);
    }

    public void Hide()
    {
        if (_panel != null)
            _panel.SetActive(false);
    }

    private void OnYes()
    {
        if (string.IsNullOrEmpty(_sceneOnYes))
            return;
        SceneManager.LoadScene(_sceneOnYes);
    }
}
