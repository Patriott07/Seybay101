using UnityEngine;
using UnityEngine.SceneManagement;

public class DayAdvanceController : MonoBehaviour
{
    [SerializeField] private string _homeScene = "Home_agent";

    public void NextDay()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.GetSaveData() != null)
        {
            SaveManager.Instance.AdvanceDay();
            SaveManager.Instance.SaveGame();
        }

        SceneManager.LoadScene(_homeScene);
    }
}
