using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public static Timer Singleton;

    public CanvasGroup transitionPanel;

    public float elapsedTime = 0f;
    public float endTime = 0f;

    public bool isRunning = false;
    public TextMeshProUGUI timerText;

    [Header("Display Settings")]
    [Tooltip("Jam awal tampilan")]
    public float displayStartHour = 8f;

    [Tooltip("Jam akhir tampilan")]
    public float displayEndHour = 22f;

    [Tooltip("Jam tampilan saat warna timer berubah menjadi merah")]
    public float redDisplayHour = 20f;

    [Tooltip("Warna timer ketika jam tampilan sudah mencapai redDisplayHour")]
    public Color redDisplayColor = Color.red;

    [Tooltip("Durasi waktu real-time dalam menit (default 10 menit)")]
    public float realTimeDurationMinutes = 10f;

    private float realTimeSeconds;
    private Color defaultTimerColor;

    void Awake()
    {
        if (timerText != null)
            defaultTimerColor = timerText.color;

        if (Singleton == null)
        {
            Singleton = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        GameEvent.StartTranstionDayToRecap += CloseDay;
    }

    void OnDisable()
    {
        GameEvent.StartTranstionDayToRecap -= CloseDay;
    }

    void Start()
    {
        if (transitionPanel != null)
        {
            transitionPanel.alpha = 0;
            transitionPanel.blocksRaycasts = false;
            transitionPanel.interactable = false;
        }
        // StartTimerDefault();
    }

    void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;

            if (endTime > 0 && elapsedTime >= endTime)
            {
                elapsedTime = endTime;
                EndTimer();
            }
        }

        if (timerText != null && isRunning)
        {
            timerText.text = FormatDisplayTime();
            UpdateTimerColor();
        }
    }

    string FormatDisplayTime()
    {
        float currentHour = GetCurrentDisplayHour();

        int hours = Mathf.FloorToInt(currentHour);
        float minutesFloat = (currentHour - hours) * 60f;
        int minutes = Mathf.FloorToInt(minutesFloat);

        return string.Format("{0:00}.{1:00}", hours, minutes);
    }

    float GetCurrentDisplayHour()
    {
        float totalDisplayHours = displayEndHour - displayStartHour;
        float progress = Mathf.Clamp01(elapsedTime / realTimeSeconds);
        return displayStartHour + (totalDisplayHours * progress);
    }

    void UpdateTimerColor()
    {
        timerText.color = GetCurrentDisplayHour() >= redDisplayHour
            ? redDisplayColor
            : defaultTimerColor;
    }

    public void StartTimer(float realTimeMinutes = 10f)
    {
        realTimeSeconds = realTimeMinutes * 60f;
        elapsedTime = 0f;
        endTime = realTimeSeconds;
        isRunning = true;
    }

    public void StartTimerDefault()
    {
        StartTimer(realTimeDurationMinutes);
    }

    [ContextMenu("End Timer")]
    public void EndTimer()
    {
        isRunning = false;
        GameManager.Instance.isCanSpawnNpc = false;
        // AudioManager.Instance.PlaySfxTimerEnd();
        Debug.Log("Timer end in: " + elapsedTime + " second");
    }

    void CloseDay()
    {
        transitionPanel.blocksRaycasts = true;
        transitionPanel.interactable = true;
        transitionPanel.DOFade(1, 0.5f);
    }
}
