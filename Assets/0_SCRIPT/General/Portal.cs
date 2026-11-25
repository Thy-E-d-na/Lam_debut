using UnityEngine;

public class Portal : InteractableObject, I_Interactable
{
    private PlayerTeleporter teleporter;
    private SoulBag bag;
    private GameObject player;
    [SerializeField] private Transform testDestination;
    [SerializeField] private string blockedDescription;
    private bool IsBlocked => bag != null && bag.Count > 0;
    public bool CanInteract => !IsBlocked;
    private void Start()
    {
        player = GameObject.Find("Player");
        teleporter = player.GetComponent<PlayerTeleporter>();
        bag = player.GetComponent<SoulBag>();
    }
    public void Interact()
    {
        if (IsBlocked) return;
        teleporter.TeleportTo(testDestination);
    }
    public override string GetDescription()
    {
        if (IsBlocked) return blockedDescription;
        else return base.GetDescription();
    }
}
