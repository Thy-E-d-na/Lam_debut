using UnityEngine;

public class CameraMngt : MonoBehaviour
{
    [SerializeField] private GameObject areaCam;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            areaCam.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            areaCam.SetActive(false);
        }
    }
}
