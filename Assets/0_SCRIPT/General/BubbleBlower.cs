using UnityEngine;

public class BubbleBlower : MonoBehaviour
{
    [SerializeField] private BubbleBoat bubblePrefab;

    private BubbleBarrier barrier;
    private BubbleBoat current;

    private void Start()
    {
        barrier = GetComponent<BubbleBarrier>();
        if (CoreMngt.CoreInstance != null) CoreMngt.CoreInstance.OnItemUsed += HandleItemUsed;
    }

    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null) CoreMngt.CoreInstance.OnItemUsed -= HandleItemUsed;
    }

    private void HandleItemUsed(ItemData item)
    {
        if (item.type != ItemType.Bubble || barrier == null) return;

        if (current != null) current.Pop();
        current = Instantiate(bubblePrefab);
        current.Attach(barrier);
    }
}
