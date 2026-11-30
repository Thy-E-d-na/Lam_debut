using UnityEngine;

public class Portal : InteractableObject, I_Interactable
{
    private PlayerTeleporter teleporter;
    private SoulBag bag;
    private GameObject player;
    [SerializeField] private string blockedDescription;
    private bool IsBlocked => bag != null && bag.Count > 0;
    public bool CanInteract => !IsBlocked;
    private void Start()
    {
        player = GameObject.Find("Player");
        teleporter = player.GetComponent<PlayerTeleporter>();
        bag = player.GetComponent<SoulBag>();
        menu = FindAnyObjectByType<PortalMenuUI>();
    }
    public void Interact()
    {
        if (!CanInteract) return;
        menu.Open(destinations);
    }
    public override string GetDescription()
    {
        if (IsBlocked) return blockedDescription;
        else return base.GetDescription();
    }
    #region -----------Menu----------
    [SerializeField] private string portalName;
    [SerializeField] private Transform arrivalPoint;
    [SerializeField] private Portal[] destinations;
    [SerializeField] private PortalMenuUI menu;
    public string PortalName => portalName;
    public Transform ArrivalPoint => arrivalPoint;

    #endregion
}
