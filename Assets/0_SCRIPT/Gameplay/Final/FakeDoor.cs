using UnityEngine;

public class FakeDoor : MonoBehaviour, I_Interactable
{
    [SerializeField] GameObject realDoor;
    [SerializeField] float fadeDuration = 1.5f;
    bool isFading;
    public bool CanInteract => !isFading;
    public void Interact()
    {
        gameObject.SetActive(false);
    }
}
