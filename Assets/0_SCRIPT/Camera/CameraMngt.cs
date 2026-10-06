using UnityEngine;

public class CameraMngt : MonoBehaviour, ICameraController
{
    [SerializeField] private GameObject areaCam;
    public bool isCamActive { get; set;}
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            areaCam.SetActive(true);
            isCamActive = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            areaCam.SetActive(false);
            isCamActive = false;
        }
    }
    public void DisableCam()
    {
        areaCam.SetActive(false);
    }
    public void EnableCam()
    {
        areaCam.SetActive(true);
    }
}
