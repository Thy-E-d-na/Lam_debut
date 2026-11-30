using UnityEngine;

public class FinPortal : InteractableObject, I_Interactable
{

    private PlayerTeleporter teleporter;
    private GameObject player;
    [SerializeField] private Transform testDestination;
   
    public bool CanInteract => true;
    private void Start()
    {
        player = GameObject.Find("Player");
        teleporter = player.GetComponent<PlayerTeleporter>();        
    }
    public void Interact()
    {
        teleporter.TeleportTo(testDestination);
    }
}
