using UnityEngine;

public class ShopDoor : MonoBehaviour, I_Interactable
{
    public void Interact()
    {
        GameMngt.gmInstance.LeaveShop();
    }

}
