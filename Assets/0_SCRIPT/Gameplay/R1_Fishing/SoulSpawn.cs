using System.Drawing;
using UnityEngine;

public class SoulSpawn : MonoBehaviour
{
    [SerializeField] private GameObject fishSoul;
    [SerializeField] private int fishCount = 5;
    [SerializeField] private float spawnRadius = 20f;
    private BaitCaster baitCaster;
<<<<<<< HEAD
    private ObjectPool<GameObject> fishPool;
    private List<GameObject> activeFish = new List<GameObject>();

    private void Awake()
    {
        fishPool = new ObjectPool<GameObject>(
            createFunc: () =>
        {
            var f = Instantiate(fishSoul);
            f.SetActive(false);
            return f;
        },
            actionOnRelease: f => f.SetActive(false),
            actionOnDestroy: f => Destroy(f),
            defaultCapacity: fishCount,
            maxSize: fishCount);
    }
    private void Start()
    {
        var temp = new List<GameObject>();
        for (int i = 0; i < fishCount; i++)
        {
            temp.Add(fishPool.Get());          
        }
        foreach (var f in temp)
        {
            fishPool.Release(f);
        }
=======
    private void Start()
    {
>>>>>>> parent of 90bf70d (someUI)
        baitCaster = GetComponent<BaitCaster>();
        baitCaster.OnBaitLand += HandleBaitLanded;
    }
    void HandleBaitLanded(Vector3 p)
    {
<<<<<<< HEAD
        ReleaseAll();

        int agentType = fishSoul.GetComponent<NavMeshAgent>().agentTypeID;
        var filter = new NavMeshQueryFilter
        {
            agentTypeID = agentType,
            areaMask = 1 << NavMesh.GetAreaFromName("River")
        };

        int sampleFail = 0;
        int gapFail = 0;
        for (int i = 0; i < fishCount; i++)
        {
            for(int j = 0; j < 10; j++)
            {
                Vector2 r = Random.insideUnitCircle * spawnRadius;
                Vector3 candidate = new Vector3(p.x + r.x, p.y, p.z + r.y);
                if(!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 120f, filter))
                {
                    sampleFail++;
                    continue;
                }
                float space = new Vector2(hit.position.x - candidate.x, hit.position.z - candidate.z).magnitude;
                if (space > 0.5f)
                {
                    gapFail++;
                    continue;
                }
                var fish = fishPool.Get();
                fish.transform.position = hit.position;
                fish.SetActive(true);
                activeFish.Add(fish);
                break;
            }
        }

    }

    private void ReleaseAll()
    {
        foreach (var f in activeFish)
        {
            fishPool.Release(f);
        }
        activeFish.Clear();
=======
        Debug.Log("Spawn " + fishCount + " fish around " + p);
>>>>>>> parent of 90bf70d (someUI)
    }
    private void OnDestroy()
    {
        baitCaster.OnBaitLand -= HandleBaitLanded;
    }
}
