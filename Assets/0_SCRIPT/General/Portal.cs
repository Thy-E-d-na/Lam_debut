using UnityEngine;

public class Portal : MonoBehaviour, I_Interactable
{
    [SerializeField] private PlayerTeleporter teleporter;
    [SerializeField] private Transform testDestination;
    public void Interact()
    {
        teleporter.TeleportTo(testDestination);
    }

}
