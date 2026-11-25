using UnityEngine;

public class ScaleInteract : InteractableObject, I_Interactable
{
    [SerializeField] private Room3Controller room3; 
    [SerializeField, TextArea] private string emptyBagDescription;
    public override string GetDescription() => room3.HasSouls ? base.GetDescription() : emptyBagDescription;
    public bool CanInteract => room3.isInRoom3 && room3.HasSouls;
    public void Interact() => room3.StartSorting();
}
