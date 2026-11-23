using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ContentChat
{
    [TextArea(2, 4)]
    public string textChat;
    public AudioClip clip;
    public bool isMC = true;
    public List<ChatChoice> choices = new List<ChatChoice>();
}

public class Manager_Chat : MonoBehaviour
{
    public static Manager_Chat Instance;

    [Header("Data Percakapan")]
    public ChatTopic currentTopic;
    public List<ContentChat> historyChat = new List<ContentChat>();

    [Header("UI Bubble Statis")]
    public RectTransform bubbleRoot;
    public Image bubbleBackground;
    public TMP_Text bubbleText;
    public Color npcBubbleColor = Color.white;
    public Color playerBubbleColor = new Color(0.82f, 0.9f, 1f, 1f);

    [Header("Typing")]
    [Min(0.01f)]
    public float typingDuration = 0.2f;
    public AudioClip typingSfx;

    [Header("Opsi Balasan Player")]
    public List<ChatHoldOption> choiceButtons = new List<ChatHoldOption>();

    [Tooltip("Balasan singkat NPC setelah player menyelesaikan hold pada sebuah opsi.")]
    public string choiceFeedbackText = "...";

    [Tooltip("Berapa lama balasan NPC ditampilkan sebelum dialog ditutup.")]
    public float choiceFeedbackDelay = 0.8f;

    [Tooltip("Jeda sebelum UI chat disembunyikan setelah baris terakhir selesai.")]
    public float hideDelayAfterLastLine = 0.5f;

    [Header("Kontrol Lama (fallback)")]
    public KeyCode tombolLanjut = KeyCode.Space;
    public bool izinkanKlikMouse = true;
    public float delaySebelumMulai = 0.2f;

    [Min(0.1f)]
    public float durasiHoldSpaceMC = 0.6f;
    public Image progressHoldSpaceMC;
    public GameObject objekProgressHoldMC;

    private Coroutine _chatRoutine;
    private Coroutine _typingRoutine;
    private bool _skipTyping;
    private bool _choiceSelected;
    private ChatChoice _selectedChoice;
    private AudioSource _audioSource;
    private Action[] _choiceHandlers = Array.Empty<Action>();

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
            Debug.LogWarning("[Manager_Chat] AudioSource belum ada di objek ini.", this);

        HideBubble();
        HideChoices();
    }

    void OnDisable()
    {
           Debug.LogWarning("[CHAT DEBUG] Manager_Chat DISABLED!", this);
        BersihkanChat();
    }

    public void OnAccept() => ClearHistory();

    public void OnReject() => ClearHistory();

    public void ClearHistory()
    {
        historyChat.Clear();
        BersihkanChat();

        if (PhoneManager.Instance != null)
            PhoneManager.Instance.SegarkanHistoryJikaTerbuka();
    }

    public void BersihkanChat()
    {
        Debug.LogWarning("[CHAT DEBUG] BersihkanChat dipanggil!", this);
        if (_chatRoutine != null)
        {
            StopCoroutine(_chatRoutine);
            _chatRoutine = null;
        }

        if (_typingRoutine != null)
        {
            StopCoroutine(_typingRoutine);
            _typingRoutine = null;
        }

        UnsubscribeChoices();

        if (_audioSource != null && _audioSource.isPlaying)
            _audioSource.Stop();

        if (progressHoldSpaceMC != null)
            progressHoldSpaceMC.fillAmount = 0f;

        if (objekProgressHoldMC != null)
            objekProgressHoldMC.SetActive(false);

        HideBubble();
        HideChoices();
    }

    public void MulaiChatBaru()
    {
        BersihkanChat();
        _chatRoutine = StartCoroutine(RunConversation());
    }

    IEnumerator RunConversation()
    {
        yield return new WaitForSeconds(delaySebelumMulai);

        if (currentTopic == null)
        {
            Debug.LogWarning("[Manager_Chat] ChatTopic belum di-assign di Inspector.", this);
            _chatRoutine = null;
            yield break;
        }

        if (!currentTopic.ShouldSpeak())
        {
            _chatRoutine = null;
            yield break;
        }

        List<ContentChat> chats = currentTopic.GetRandomMessage();
        if (chats == null || chats.Count == 0)
        {
            Debug.LogWarning("[Manager_Chat] List messages di ChatTopic kosong.", this);
            _chatRoutine = null;
            yield break;
        }

        for (int i = 0; i < chats.Count; i++)
        {
            ContentChat chat = chats[i];
            if (chat == null)
                continue;

            historyChat.Add(chat);
            if (PhoneManager.Instance != null)
                PhoneManager.Instance.SegarkanHistoryJikaTerbuka();

            if (chat.isMC && chat.choices != null && chat.choices.Count > 0)
            {
                _selectedChoice = null;
                yield return ShowChoices(chat.choices);

                if (_selectedChoice != null)
                    yield return ShowChoiceFeedback();
            }
            else
            {
                yield return ShowBubbleLine(chat);
            }
        }

        yield return new WaitForSecondsRealtime(Mathf.Max(0f, hideDelayAfterLastLine));
        HideBubble();
        HideChoices();
        _chatRoutine = null;
    }

    IEnumerator ShowBubbleLine(ContentChat chat)
    {
        ShowBubble(chat.isMC);
        PlayVoice(chat.clip);
        PlayTypingSfx();

        _skipTyping = false;
        _typingRoutine = StartCoroutine(TypeText(chat.textChat ?? string.Empty));

        yield return WaitForNextInput();

        _skipTyping = true;
        if (_typingRoutine != null)
        {
            StopCoroutine(_typingRoutine);
            _typingRoutine = null;
        }

        if (bubbleText != null)
            bubbleText.text = chat.textChat ?? string.Empty;

        if (chat.isMC && (chat.choices == null || chat.choices.Count == 0))
            yield return HoldSpaceFallback();
    }

    IEnumerator TypeText(string text)
    {
        if (bubbleText == null)
            yield break;

        bubbleText.text = string.Empty;
        if (string.IsNullOrEmpty(text))
            yield break;

        float perCharacter = Mathf.Max(0.001f, typingDuration / text.Length);

        for (int i = 0; i < text.Length; i++)
        {
            if (_skipTyping)
                break;

            bubbleText.text += text[i];
            yield return new WaitForSecondsRealtime(perCharacter);
        }
    }

    IEnumerator ShowChoiceFeedback()
    {
        foreach (ChatHoldOption option in choiceButtons)
        {
            if (option != null)
                option.SetInteractable(false);
        }

        HideChoices();

        string feedback = string.IsNullOrEmpty(choiceFeedbackText) ? "..." : choiceFeedbackText;
        var line = new ContentChat
        {
            textChat = feedback,
            isMC = false
        };

        historyChat.Add(line);
        if (PhoneManager.Instance != null)
            PhoneManager.Instance.SegarkanHistoryJikaTerbuka();

        ShowBubble(false);
        PlayTypingSfx();

        _skipTyping = false;
        _typingRoutine = StartCoroutine(TypeText(feedback));
        yield return new WaitForSecondsRealtime(Mathf.Max(typingDuration, 0.01f));

        _skipTyping = true;
        if (_typingRoutine != null)
        {
            StopCoroutine(_typingRoutine);
            _typingRoutine = null;
        }

        if (bubbleText != null)
            bubbleText.text = feedback;

        yield return new WaitForSecondsRealtime(Mathf.Max(0f, choiceFeedbackDelay));
    }

    IEnumerator WaitForNextInput()
    {
        yield return new WaitUntil(() => !Input.GetKey(tombolLanjut));

        while (true)
        {
            if (Input.GetKeyDown(tombolLanjut) || (izinkanKlikMouse && Input.GetMouseButtonDown(0)))
                yield break;

            yield return null;
        }
    }

    IEnumerator HoldSpaceFallback()
    {
        if (objekProgressHoldMC != null)
            objekProgressHoldMC.SetActive(true);

        if (progressHoldSpaceMC != null)
            progressHoldSpaceMC.fillAmount = 0f;

        yield return new WaitUntil(() => !Input.GetKey(tombolLanjut));

        float elapsed = 0f;
        while (elapsed < durasiHoldSpaceMC)
        {
            yield return null;

            if (!Input.GetKey(tombolLanjut))
            {
                elapsed = 0f;
                if (progressHoldSpaceMC != null)
                    progressHoldSpaceMC.fillAmount = 0f;
                continue;
            }

            elapsed += Time.deltaTime;
            if (progressHoldSpaceMC != null)
                progressHoldSpaceMC.fillAmount = Mathf.Clamp01(elapsed / durasiHoldSpaceMC);
        }

        if (progressHoldSpaceMC != null)
            progressHoldSpaceMC.fillAmount = 0f;

        if (objekProgressHoldMC != null)
            objekProgressHoldMC.SetActive(false);
    }

    IEnumerator ShowChoices(List<ChatChoice> choices)
    {
        Debug.Log("[CHAT DEBUG] ShowChoices dimulai!");

        // HideBubble();
        PlayTypingSfx();

        int count = Mathf.Min(choices.Count, choiceButtons.Count);
        if (count == 0)
        {
            Debug.LogWarning("[Manager_Chat] Belum ada ChatHoldOption di scene.", this);
            yield break;
        }

        _choiceSelected = false;
        _selectedChoice = null;
        _choiceHandlers = new Action[count];

        for (int i = 0; i < count; i++)
        {
            ChatHoldOption option = choiceButtons[i];
            if (option == null)
                continue;

            option.Configure(choices[i].text ?? string.Empty);
            option.gameObject.SetActive(true);
            option.SetInteractable(true);

            int index = i;
            Action handler = null;
            handler = () =>
            {
                _selectedChoice = choices[index];
                _choiceSelected = true;
                option.HoldCompleted -= handler;
            };

            _choiceHandlers[index] = handler;
            option.HoldCompleted += handler;
        }

        yield return new WaitUntil(() => _choiceSelected);

        Debug.LogWarning("[CHAT DEBUG] Choice berhasil dipilih!");

        UnsubscribeChoices();
        HideChoices();

        if (_selectedChoice != null)
        {
            historyChat.Add(new ContentChat { textChat = _selectedChoice.text, isMC = true });

            if (PhoneManager.Instance != null)
                PhoneManager.Instance.SegarkanHistoryJikaTerbuka();
        }
    }

    void UnsubscribeChoices()
    {
        for (int i = 0; i < _choiceHandlers.Length; i++)
        {
            if (_choiceHandlers[i] == null || i >= choiceButtons.Count)
                continue;

            ChatHoldOption option = choiceButtons[i];
            if (option != null)
                option.HoldCompleted -= _choiceHandlers[i];
        }

        _choiceHandlers = Array.Empty<Action>();
    }

    void ShowBubble(bool isPlayer)
    {
        if (bubbleRoot != null)
            bubbleRoot.gameObject.SetActive(true);

        if (bubbleBackground != null)
            bubbleBackground.color = isPlayer ? playerBubbleColor : npcBubbleColor;

        if (bubbleText != null)
            bubbleText.text = string.Empty;
    }

    void HideBubble()
    {
        if (bubbleRoot != null)
            bubbleRoot.gameObject.SetActive(false);
    }

    void HideChoices()
    {
        foreach (ChatHoldOption option in choiceButtons)
        {
            if (option != null && option.gameObject != null)
                option.gameObject.SetActive(false);
        }
    }

    void PlayVoice(AudioClip clip)
    {
        if (clip == null || _audioSource == null)
            return;

        _audioSource.Stop();
        _audioSource.clip = clip;
        _audioSource.Play();
    }

    void PlayTypingSfx()
    {
        if (typingSfx != null && _audioSource != null)
            _audioSource.PlayOneShot(typingSfx);
    }
}
