using TMPro;
using UnityEngine;

public class MoneyHud : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    private void LateUpdate()
    {
        if (_text == null)
            return;

        int money = SaveManager.Instance != null && SaveManager.Instance.GetSaveData() != null
            ? SaveManager.Instance.GetSaveData().playerCash
            : 0;

        _text.text = "Uang: " + money;
    }
}
