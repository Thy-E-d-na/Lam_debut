using UnityEngine;

public class Merchant : InteractableObject, I_Interactable
{
    [SerializeField] private ShopMenuUI shopMenu;
    public bool CanInteract => true;
    public void Interact()
    {
        shopMenu.Open();
    }

}
