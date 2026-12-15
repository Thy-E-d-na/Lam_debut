using UnityEngine;

public class SoulCollector : MonoBehaviour
{

    [SerializeField] private SoulData collectedSoulPrefab;
    [SerializeField] private CrisisSequence crisis;
    [SerializeField] private float spawnDist = 1.0f;
    private SoulBag bag;

    private void Start()
    {
        bag = GetComponent<SoulBag>();
        crisis.OnCatch += HandleCatch;
        RestoreSouls();
    }
    void HandleCatch()
    {
        Vector3 pos = transform.position + transform.forward * spawnDist;
        var soul = Instantiate(collectedSoulPrefab,pos,Quaternion.identity);
        bag.ReturnBag(soul);
    }
    private void OnDestroy()
    {
        crisis.OnCatch -= HandleCatch;
    }
    private void RestoreSouls()
    {
        if (SaveMngt.SaveInstance == null) return;

        foreach (SavedSoul s in SaveMngt.SaveInstance.TakePendingSouls())
        {
            SoulData soul = Instantiate(collectedSoulPrefab, s.pos, Quaternion.identity);
            if (s.weighed) soul.SetData(new SortedSoul(s.tag, s.karma));
            bag.ReturnBag(soul);
        }
    }
}
