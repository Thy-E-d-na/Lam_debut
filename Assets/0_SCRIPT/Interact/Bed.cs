using UnityEngine;

public class Bed : MonoBehaviour, I_Interactable
{
    public void Interact()
    {
        GameMngt.gmInstance.Sleep();
    }
}
