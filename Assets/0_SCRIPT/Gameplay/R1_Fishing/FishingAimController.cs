using UnityEngine;

public class FishingAimController : MonoBehaviour
{
    private Room1Controller room1;
    private Transform reticle;
    private Transform player;
    [SerializeField] private float moveSpeed = 50f;

    private void Start()
    {
        room1 = FindAnyObjectByType<Room1Controller>();
        player = GameObject.FindWithTag("Player").transform;
        reticle = room1.Reticle;
    }
    private void Update()
    {
        if (room1.currentPhase != FishingPhase.Aiming) return;
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = player.right * h + player.forward * v;
        reticle.position += dir * moveSpeed * Time.deltaTime;
    }
}
