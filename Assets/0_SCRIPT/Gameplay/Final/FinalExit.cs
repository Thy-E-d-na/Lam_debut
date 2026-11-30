using UnityEngine;

public class FinalExit : MonoBehaviour, I_Interactable
{
    public bool CanInteract => true;
    FinalEncounterController controller;
    private void Start()
    {
        controller = FindAnyObjectByType<FinalEncounterController>();
    }
    public void Interact()
    {
        controller.ReachExit();
    }
}
