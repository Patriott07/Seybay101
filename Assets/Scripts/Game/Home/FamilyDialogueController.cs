using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FamilyDialogueController : MonoBehaviour
{
    public static FamilyDialogueController Instance;

    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _bodyText;
    [SerializeField] private TMP_Text _giveButtonLabel;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _typingSfx;
    [SerializeField] private float _typingDuration = 0.2f;

    private Coroutine _typingRoutine;
    private FamilyMemberView _activeMember;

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
    }

    public void StartDialogue(FamilyMemberView member)
    {
        if (member == null)
            return;

        _activeMember = member;
        var status = member.Status;

        if (_nameText != null)
            _nameText.text = status.name;

        if (_giveButtonLabel != null)
            _giveButtonLabel.text = "Give " + status.name + " something";

        if (_panel != null)
            _panel.SetActive(true);

        if (_typingRoutine != null)
            StopCoroutine(_typingRoutine);

        _typingRoutine = StartCoroutine(TypeLine(BuildLine(status)));
    }

    public void OnGive()
    {
        if (InventoryPanelController.Instance != null)
            InventoryPanelController.Instance.Show(this, _activeMember);
    }

    public void OnLeave()
    {
        Close();
    }

    public void Close()
    {
        if (_typingRoutine != null)
        {
            StopCoroutine(_typingRoutine);
            _typingRoutine = null;
        }

        if (_panel != null)
            _panel.SetActive(false);

        if (InventoryPanelController.Instance != null)
            InventoryPanelController.Instance.Hide();

        _activeMember = null;
    }

    private string BuildLine(Schema.data.FamilyMemberStatus status)
    {
        if (status.starving > 50)
            return "Aku lapar sekali... apakah ada makanan yang bisa dimakan?";

        if (status.sick > 40)
            return "Batukku makin parah. Obatnya sudah hampir habis.";

        if (status.mutasi > 30)
            return "Lihat lenganku... bintiknya makin banyak hari ini.";

        if (status.mood == Schema.data.FamilyMood.Rebellious)
            return "Aku masih benci Azura. Tapi kita harus tetap bertahan.";

        return "Kami di sini. Jangan terlalu memikirkan kami, ya.";
    }

    private IEnumerator TypeLine(string line)
    {
        if (_bodyText == null)
            yield break;

        _bodyText.text = string.Empty;

        if (_typingSfx != null && _audioSource != null)
            _audioSource.PlayOneShot(_typingSfx);

        float perCharacter = Mathf.Max(0.001f, _typingDuration / Mathf.Max(1, line.Length));

        for (int i = 0; i < line.Length; i++)
        {
            _bodyText.text += line[i];
            yield return new WaitForSecondsRealtime(perCharacter);
        }

        _typingRoutine = null;
    }
}
