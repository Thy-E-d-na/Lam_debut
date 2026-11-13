using UnityEngine;

public class ScaleZone : MonoBehaviour
{
    private Room3Controller room3;
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            room3 = FindObjectOfType<Room3Controller>();
            room3.StopSorting();
        }
    }

}
