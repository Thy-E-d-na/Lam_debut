using UnityEngine;

public class BubbleBoat : InteractableObject, I_Interactable
{
    [SerializeField] private Vector3 offsetOnPlayer = new Vector3(0f, 1f, 0f);
    [SerializeField] private BaitFloating bob;
    private BubbleBarrier barrier;
    private bool occupied;
    [SerializeField] private float lifeOutsideWater = 5f;
    [SerializeField] private float waterCheckRadius = 0.3f;
    [SerializeField] private ParticleSystem vfx;
    private float timeLeft;
    public bool CanInteract => !occupied && barrier != null;

    private void Start()
    {
        barrier = FindAnyObjectByType<BubbleBarrier>();
        timeLeft = lifeOutsideWater;
    }
    private void Update()
    {
        bool underwater = occupied && IsInWater();
        UpdateVfx(underwater);

        if (underwater)
        {
            timeLeft = lifeOutsideWater;
            return;
        }
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) Pop();
    }

    private bool IsInWater()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, waterCheckRadius, ~0, QueryTriggerInteraction.Collide);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out HazardZone zone) && zone.BubbleProtects) return true;
        }
        return false;
    }

    private void Pop()
    {
        if (occupied && barrier != null) barrier.SetProtected(false);
        Destroy(gameObject);
    }
    private void UpdateVfx(bool underwater)
    {
        if (vfx == null) return;
        var main = vfx.main;
        main.loop = underwater;
        if (underwater && !vfx.isPlaying) vfx.Play();
    }
    public void Interact()
    {
        if (!CanInteract) return;
        occupied = true;
        bob.enabled = false;

        Transform player = barrier.transform;
        player.position = transform.position - offsetOnPlayer;
        Physics.SyncTransforms();

        transform.SetParent(player);
        transform.localPosition = offsetOnPlayer;
        GetComponent<Collider>().enabled = false;
        barrier.SetProtected(true);
    }
}
