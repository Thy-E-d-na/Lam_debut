using UnityEngine;

public interface I_Interactable
{
    bool CanInteract { get; }
    public void Interact();
}
