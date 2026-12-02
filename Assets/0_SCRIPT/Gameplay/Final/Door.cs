using UnityEngine;

public class Door : InteractableObject, I_Interactable
{
    [SerializeField] private string revealedDescription;
    [SerializeField] private Transform destination;
    [SerializeField] private GameObject fakeDoorModel;
    [SerializeField] private GameObject realDoorModel;

    private PlayerTeleporter teleporter;
    private bool revealed;

    public bool CanInteract => true;

    private void Start()
    {
        teleporter = FindAnyObjectByType<PlayerTeleporter>();
        if (realDoorModel != null) realDoorModel.SetActive(false);
    }

    public override string GetDescription()
    {
        return revealed ? revealedDescription : base.GetDescription();
    }

    public void Interact()
    {
        if (!revealed)
        {
            revealed = true;
            if (fakeDoorModel != null) fakeDoorModel.SetActive(false);
            if (realDoorModel != null) realDoorModel.SetActive(true);
            return;
        }

        teleporter.TeleportTo(destination);
    }
}
