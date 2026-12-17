using UnityEngine;
using System.Collections;
public class ItemUseSound : MonoBehaviour //put on Player
{
    [SerializeField] private SoundData takeOutSound;
    [SerializeField] private SoundData storeSound;
    [SerializeField] private float useDelay = 0.3f;

    private ItemData pendingUse; // item waiting for its use sound

    private void Start()
    {
        CoreMngt.CoreInstance.OnItemUsed += HandleItemUsed;
        CoreMngt.CoreInstance.OnItemStored += HandleItemStored;
    }

    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance == null) return;
        CoreMngt.CoreInstance.OnItemUsed -= HandleItemUsed;
        CoreMngt.CoreInstance.OnItemStored -= HandleItemStored;
    }

    private void HandleItemUsed(ItemData item)
    {
        if (item == null) return;
        if (takeOutSound != null) SoundMngt.Play(takeOutSound);
        if (item.useSound == null) return;

        pendingUse = item;
        CancelInvoke(nameof(PlayPendingUse));
        Invoke(nameof(PlayPendingUse), useDelay);
    }

    private void PlayPendingUse()
    {
        if (pendingUse != null) SoundMngt.Play(pendingUse.useSound);
        pendingUse = null;
    }

    private void HandleItemStored(ItemData item)
    {
        if (storeSound != null) SoundMngt.Play(storeSound);
    }
}
