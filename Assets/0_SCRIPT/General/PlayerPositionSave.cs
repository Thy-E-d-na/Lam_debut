using UnityEngine;

public class PlayerPositionSave : MonoBehaviour
{
    private void Start()
    {
        if (SaveMngt.SaveInstance == null) return;

        SaveMngt.SaveInstance.RegisterPlayer(transform);
        SaveMngt.SaveInstance.ApplyPendingPosition(transform);
    }

    private void OnDestroy()
    {
        if (SaveMngt.SaveInstance != null) SaveMngt.SaveInstance.UnregisterPlayer(transform);
    }
}
