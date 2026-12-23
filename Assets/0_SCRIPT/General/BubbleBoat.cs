using UnityEngine;

public class BubbleBoat : InteractableObject
{
    [SerializeField] private Vector3 offsetOnPlayer = new Vector3(0f, 1f, 0f);
    [SerializeField] private float lifeOutsideWater = 5f;
    [SerializeField] private float waterCheckRadius = 0.3f;
    [SerializeField] private ParticleSystem vfx;

    private BubbleBarrier barrier;
    private float timeLeft;

    public void Attach(BubbleBarrier owner)
    {
        barrier = owner;
        transform.SetParent(owner.transform);
        transform.localPosition = offsetOnPlayer;
        transform.localRotation = Quaternion.identity;
        timeLeft = lifeOutsideWater;
        barrier.SetProtected(true);
    }

    private void Update()
    {
        bool underwater = IsInWater();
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

    public void Pop()
    {
        if (!enabled) return;
        enabled = false;
        if (barrier != null) barrier.SetProtected(false);
        Destroy(gameObject);
    }

    private void UpdateVfx(bool underwater)
    {
        if (vfx == null) return;
        var main = vfx.main;
        main.loop = underwater;
        if (underwater && !vfx.isPlaying) vfx.Play();
    }
}
