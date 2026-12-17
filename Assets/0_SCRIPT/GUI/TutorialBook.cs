using UnityEngine;

public class TutorialBook : InteractableObject, I_Interactable
{
    private TutorialReader reader;

    public bool CanInteract => reader != null && !TutorialState.IsOpen;

    private void Start() => reader = FindAnyObjectByType<TutorialReader>();

    public void Interact()
    {
        if (CanInteract) reader.Open();
    }
}
