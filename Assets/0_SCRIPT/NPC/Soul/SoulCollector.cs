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
    }
    void HandleCatch()
    {
        Vector3 pos = transform.position + transform.forward * spawnDist;
        var soul = Instantiate(collectedSoulPrefab,pos,Quaternion.identity);
        bag.ReturnBag(soul);
        Debug.Log(bag.souls.Count);
    }
    private void OnDestroy()
    {
        crisis.OnCatch -= HandleCatch;
    }
}
