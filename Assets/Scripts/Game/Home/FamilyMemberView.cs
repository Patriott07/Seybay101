using Schema.data;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FamilyMemberView : MonoBehaviour
{
    [SerializeField] private FamilyMemberStatus _status;
    [SerializeField] private float _popupHeightOffset = 1.4f;

    public FamilyMemberStatus Status => _status;

    public Vector3 AnchorPosition => transform.position + Vector3.up * _popupHeightOffset;

    private void OnMouseEnter()
    {
        if (FamilyStatusPopup.Instance != null)
            FamilyStatusPopup.Instance.Show(this);
    }

    private void OnMouseExit()
    {
        if (FamilyStatusPopup.Instance != null)
            FamilyStatusPopup.Instance.Hide(this);
    }

    private void OnMouseDown()
    {
        if (!Input.GetMouseButton(0))
            return;

        if (FamilyDialogueController.Instance != null)
            FamilyDialogueController.Instance.StartDialogue(this);
    }

    public void ApplyItem(HomeItem item)
    {
        if (item == null)
            return;

        switch (item.effect)
        {
            case HomeItemEffect.ReduceHunger:
                _status.starving = Mathf.Clamp(_status.starving - item.value, 0, 100);
                break;
            case HomeItemEffect.ReduceSick:
                _status.sick = Mathf.Clamp(_status.sick - item.value, 0, 100);
                break;
            case HomeItemEffect.ReduceMutation:
                _status.mutasi = Mathf.Clamp(_status.mutasi - item.value, 0, 100);
                break;
            case HomeItemEffect.ImproveMood:
                _status.mood = FamilyMood.Happy;
                break;
        }

        if (FamilyStatusPopup.Instance != null)
            FamilyStatusPopup.Instance.Refresh(this);
    }
}
