using UnityEngine;

public class BillBoardingUI : MonoBehaviour
{
    [SerializeField] private Camera mainCam;
    private void Reset()
    {
        mainCam = Camera.main;
    }
    private void Update()
    {
        Quaternion rotation = mainCam.transform.rotation;
        transform.LookAt(worldPosition: transform.position + rotation * Vector3.forward, worldUp: rotation * Vector3.up);
    }
}
