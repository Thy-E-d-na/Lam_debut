using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;

public class SoulSpawn : MonoBehaviour
{
    [SerializeField] private GameObject fishSoul;
    [SerializeField] private int fishCount = 5;
    [SerializeField] private float spawnRadius = 20f;
    private BaitCaster baitCaster;
    private List<GameObject> pool = new List<GameObject>();

    private static Dictionary<GameObject, ObjectPool<GameObject>> objPools;
    private static Dictionary<GameObject, GameObject> _clonePrefabMap;

    private void Awake()
    {
         objPools = new Dictionary<GameObject, ObjectPool<GameObject>>();
        _clonePrefabMap = new Dictionary<GameObject, GameObject>();
        SetUp();
    }

    void SetUp()
    {

    }
    private void Start()
    {
        for (int i = 0; i < fishCount; i++)
        {
            var fish = Instantiate(fishSoul);
            fish.gameObject.SetActive(false);
            pool.Add(fish);
        }
        baitCaster = GetComponent<BaitCaster>();
        baitCaster.OnBaitLand += HandleBaitLanded;
    }
    void HandleBaitLanded(Vector3 p)
    {
        int agentType = fishSoul.GetComponent<NavMeshAgent>().agentTypeID;
        Vector2 r = Random.insideUnitCircle * spawnRadius;
        Vector3 candidate = new Vector3(p.x + r.x, p.y, p.z + r.y);
        var filter = new NavMeshQueryFilter { agentTypeID = agentType, areaMask = 1 << NavMesh.GetAreaFromName("River") };
        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 120f, filter) && Vector2.Distance(hit.position,candidate) <= 0.5f)
        {
            
        }
    }
    private void OnDestroy()
    {
        baitCaster.OnBaitLand -= HandleBaitLanded;
    }
}
