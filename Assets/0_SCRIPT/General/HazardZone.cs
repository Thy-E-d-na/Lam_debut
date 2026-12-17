using UnityEngine;

public class HazardZone : MonoBehaviour
{
    [SerializeField] private EndingType deathReason = EndingType.Drowned;
    [SerializeField] private bool bubbleProtects = true;
    public bool BubbleProtects => bubbleProtects;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        Hit(other.gameObject);
    }
    public void Hit(GameObject player)
    {
        var barrier = player.GetComponentInParent<BubbleBarrier>();
        bool safe = bubbleProtects && barrier != null && barrier.IsProtected;
        if (safe) return;

        if (CoreMngt.CoreInstance != null) CoreMngt.CoreInstance.HazardDeath(deathReason);
    }
}
