using System;
using UnityEngine;

public class FinPortal : InteractableObject, I_Interactable
{

    [SerializeField] private Portal[] destinations;

    private PlayerTeleporter teleporter;
    private PortalMenuUI menu;

    public static event Action<FinPortal> OnPlayerUsedPortal;
    public Portal[] Destinations => destinations;
    public bool CanInteract => true;

    private void Start()
    {
        teleporter = FindAnyObjectByType<PlayerTeleporter>();
        menu = FindAnyObjectByType<PortalMenuUI>();
    }

    public void Interact()
    {
        if (destinations.Length == 1)
        {
            teleporter.TeleportTo(destinations[0].ArrivalPoint);
            NotifyUsed();
        }
        else
        {
            menu.Open(destinations, NotifyUsed);
        }
    }

    private void NotifyUsed() => OnPlayerUsedPortal?.Invoke(this);
}
