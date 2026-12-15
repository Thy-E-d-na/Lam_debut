using UnityEngine;

public class BubbleBoat : InteractableObject, I_Interactable
{
    [SerializeField] private Vector3 offsetOnPlayer = new Vector3(0f, 1f, 0f);
    [SerializeField] private BaitFloating bob;
    private BubbleBarrier barrier;
    private bool occupied;

    public bool CanInteract => !occupied && barrier != null;

    private void Start() => barrier = FindAnyObjectByType<BubbleBarrier>();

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
