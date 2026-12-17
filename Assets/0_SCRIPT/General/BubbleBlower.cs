using UnityEngine;

public class BubbleBlower : MonoBehaviour
{
    [SerializeField] private BubbleBoat bubblePrefab;
    [SerializeField] private float spawnDistance = 1.5f;
    [SerializeField] private float spawnHeight = 1f;

    private void Start()
    {
        if (CoreMngt.CoreInstance != null) CoreMngt.CoreInstance.OnItemUsed += HandleItemUsed;
    }

    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null) CoreMngt.CoreInstance.OnItemUsed -= HandleItemUsed;
    }

    private void HandleItemUsed(ItemData item)
    {
        if (item.type != ItemType.Bubble) return;
        Vector3 pos = transform.position + transform.forward * spawnDistance + Vector3.up * spawnHeight;
        Instantiate(bubblePrefab, pos, Quaternion.identity);
    }
}
