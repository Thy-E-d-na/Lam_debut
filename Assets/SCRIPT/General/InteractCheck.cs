using UnityEngine;
using UnityEngine.Events;

public class InteractCheck : MonoBehaviour
{



    private Transform waterSurface;
    [SerializeField] private float waterInteractRange = 5f; //needed for player able to interact with water
    [SerializeField] private float soulInteractRange = 1.5f;
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            Collider[] arr = Physics.OverlapSphere(transform.position, soulInteractRange);
            foreach (Collider col in arr)
            {
                if (col.CompareTag("Soul"))
                {
                    if(col.TryGetComponent(out InteractableSoul interact))
                    {
                        interact.Interact();
                    }
                }
            }
        }
        
    }
}
