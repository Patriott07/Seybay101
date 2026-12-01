using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopExitController : MonoBehaviour
{
    [SerializeField] private string _homeScene = "Home_agent";

    public void ReturnHome()
    {
        SceneManager.LoadScene(_homeScene);
    }
}
