using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryPanelController : MonoBehaviour
{
    public static InventoryPanelController Instance;

    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text[] _labels = new TMP_Text[3];
    [SerializeField] private Button[] _buttons = new Button[3];

    private FamilyDialogueController _dialogue;
    private FamilyMemberView _member;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        for (int i = 0; i < _buttons.Length; i++)
        {
            int index = i;
            if (_buttons[i] != null)
                _buttons[i].onClick.AddListener(() => OnItemClicked(index));
        }

        if (_panel != null)
            _panel.SetActive(false);
    }

    public void Show(FamilyDialogueController dialogue, FamilyMemberView member)
    {
        _dialogue = dialogue;
        _member = member;

        Refresh();

        if (_panel != null)
            _panel.SetActive(true);
    }

    public void Hide()
    {
        if (_panel != null)
            _panel.SetActive(false);
    }

    private void Refresh()
    {
        var items = HomeInventory.Instance != null ? HomeInventory.Instance.Items : null;

        for (int i = 0; i < _labels.Length; i++)
        {
            bool hasItem = items != null && i < items.Count;
            if (_labels[i] != null)
                _labels[i].text = hasItem ? items[i].displayName + " x" + items[i].amount : "-";

            if (i < _buttons.Length && _buttons[i] != null)
                _buttons[i].interactable = hasItem;
        }
    }

    private void OnItemClicked(int index)
    {
        var items = HomeInventory.Instance != null ? HomeInventory.Instance.Items : null;
        if (items == null || index >= items.Count || _member == null)
            return;

        HomeItem item = items[index];
        _member.ApplyItem(item);
        HomeInventory.Instance.Consume(item);

        Hide();

        if (_dialogue != null)
            _dialogue.Close();
    }
}
