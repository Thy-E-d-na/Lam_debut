using UnityEngine;

public class RodAimPose : MonoBehaviour
{
    [SerializeField] private Transform rodHolder;    
    [SerializeField] private float maxY, pitchNear, pitchFar, smoothSpeed;
    Vector3 yaw, pitch;
    private Room1Controller room;
    private Transform player;
    private FishingAimController aim;
    private Transform reticle;
    private void Start()
    {
        room = FindAnyObjectByType<Room1Controller>();
        aim = FindAnyObjectByType<FishingAimController>();
        player = GameObject.FindWithTag("Player").transform;
        reticle = GameObject.Find("reticle").transform;
        

    }
    private void Update()
    {
        if(room == null || room.currentPhase != FishingPhase.Aiming) return;
        var dist = Vector3.Distance(reticle.position, player.position);//x
        var dir = reticle.position - player.position; //y
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        transform.Rotate(Vector3.up * v + dir * smoothSpeed * Time.deltaTime);
        transform.Rotate(Vector3.right * h * dist * smoothSpeed * Time.deltaTime);


    }
}
//private void Update()
//{
//    bool aiming = room1.currentPhase == FishingPhase.Aiming;
//    aimLine.enabled = aiming;
//    if (!aiming) return;
//    float dist = Vector3.Distance(lineStart.position, reticle.position);
//    float apex = Mathf.Lerp(nearApex, farApex, Mathf.Clamp01(dist / maxAimDistance));
//    currentApex = apex;
//    for (int i = 0; i < segments; i++)
//    {
//        float t = i / (segments - 1f);
//        aimLine.SetPosition(i, ArcPath.GetPoint(lineStart.position, reticle.position, apex, t));
//    }
//    float h = Input.GetAxisRaw("Horizontal");
//    float v = Input.GetAxisRaw("Vertical");
//    Vector3 dir = player.right * h + player.forward * v;
//    Vector3 next = reticle.position + dir * moveSpeed * Time.deltaTime;
//    int mask = 1 << NavMesh.GetAreaFromName("River");
//    if (NavMesh.SamplePosition(next, out NavMeshHit hit, heightTolerance, mask))
//    {
//        float space = new Vector2(hit.position.x - next.x, hit.position.z - next.z).magnitude;
//        if (space <= horizontalTolerance) reticle.position = new Vector3(next.x, reticle.position.y, next.z);
//        else return;
//    }

//}