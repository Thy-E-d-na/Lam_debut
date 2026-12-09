using UnityEngine;
using System.Collections;
public class ItemUseSound : MonoBehaviour //put on Player
{
    [SerializeField] private SoundData takeOutSound; // same for every item
    [SerializeField] private float useDelay = 0.3f;  // seconds between the two sounds (0 = play together)

    private void Start()
    {
        CoreMngt.CoreInstance.OnItemUsed += HandleItemUsed;
    }

    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null) CoreMngt.CoreInstance.OnItemUsed -= HandleItemUsed;
    }

    private void HandleItemUsed(ItemData item)
    {
        if (item == null) return;
        StartCoroutine(PlayItemSounds(item));
    }

    private IEnumerator PlayItemSounds(ItemData item)
    {
        // 1. Take the item out of the bag
        if (takeOutSound != null) SoundMngt.Play(takeOutSound);

        // 2. Use the item (its own sound), after a short gap
        if (item.useSound == null) yield break;
        if (useDelay > 0f) yield return new WaitForSeconds(useDelay);
        SoundMngt.Play(item.useSound);
    }
}
