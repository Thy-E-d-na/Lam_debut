using UnityEngine;
using UnityEngine.AI;
public class FishingAimController : MonoBehaviour
{
    private Room1Controller room1;
    private Transform reticle;
    private Transform player;
    [SerializeField] private float moveSpeed = 50f;
    [SerializeField] private float heightTolerance = 105f;
    [SerializeField] private float horizontalTolerance = 0.5f;

    [Header("Castline")]
    [SerializeField] private LineRenderer aimLine;
    [SerializeField] private Transform lineStart;
    [SerializeField] private int segments = 50; //apex lines
    [SerializeField] private float nearApex = 20f; //apex max height
    [SerializeField] private float farApex = 4f; //min height
    [SerializeField] private float maxAimDistance = 100f;
    public float currentApex { get; private set; }
    public bool IsAdjusting { get; private set; }
    public Vector3 StartPoint => lineStart.position;
    private void Start()
    {
        room1 = FindAnyObjectByType<Room1Controller>();
        player = GameObject.FindWithTag("Player").transform;
        reticle = room1.Reticle;
       aimLine.positionCount = segments;
    }
    private void Update()
    {
        bool aiming = room1.currentPhase == FishingPhase.Aiming;
        aimLine.enabled = aiming;
        if (!aiming)
        {
            IsAdjusting = false;
            return;
        }
        float dist = Vector3.Distance(lineStart.position, reticle.position);
        float apex = Mathf.Lerp(nearApex, farApex, Mathf.Clamp01(dist/maxAimDistance));
        currentApex = apex;

        for(int i = 0; i < segments; i++)
        {
            float t = i / (segments - 1f);
            aimLine.SetPosition(i, ArcPath.GetPoint(lineStart.position,reticle.position,apex,t));
        }
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        IsAdjusting = h != 0f || v != 0f;
        Vector3 dir = player.right * h + player.forward * v;
        Vector3 next = reticle.position + dir * moveSpeed * Time.deltaTime;
        int mask = 1 << NavMesh.GetAreaFromName("River");
        if (NavMesh.SamplePosition(next, out NavMeshHit hit, heightTolerance, mask))
        {
            float space = new Vector2(hit.position.x - next.x, hit.position.z - next.z).magnitude;
            if (space <= horizontalTolerance) reticle.position = new Vector3(next.x, reticle.position.y, next.z);
            else return;
        }
       
    }
}
