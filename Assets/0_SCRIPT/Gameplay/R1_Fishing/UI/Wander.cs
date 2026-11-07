using UnityEngine;

public class Wander : MonoBehaviour
{
    [SerializeField] private float clusterR = 10f;
    [SerializeField] private float wanderSpeed = 0.7f;
    [SerializeField] private float arriveDist = 0.2f;
    private Vector2 target;
    private float speedMul;
    private void Start()
    {
        speedMul = Random.Range(0.7f, 1.3f);
        target = Random.insideUnitCircle * clusterR;
    }
    private void Update()
    {
        Vector3 pos = transform.localPosition;
        Vector2 cur = new Vector2(pos.x, pos.z);
        cur = Vector2.MoveTowards(cur, target, wanderSpeed * speedMul * Time.deltaTime);
        if (Vector2.Distance(cur, target) < arriveDist)
        {
            target = Random.insideUnitCircle * clusterR;
        }
        pos.x = cur.x; pos.z = cur.y;
        transform.localPosition = pos;
    }
}
