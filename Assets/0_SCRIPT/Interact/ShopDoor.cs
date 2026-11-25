using UnityEngine;

public class ShopDoor : MonoBehaviour, I_Interactable
{
    public bool CanInteract => GameMngt.gmInstance.currentState == GameState.Shop;
    public void Interact()
    {
        GameMngt.gmInstance.LeaveShop();
    }

}
