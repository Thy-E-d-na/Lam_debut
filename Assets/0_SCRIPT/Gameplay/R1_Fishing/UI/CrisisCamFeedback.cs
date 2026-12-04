using Unity.Cinemachine;
using UnityEngine;

public class CrisisCamFeedback : MonoBehaviour
{
    CrisisSequence crisis;
    [SerializeField] float arrowForce = 0.3f;
    CinemachineImpulseSource cine;
    private void Start()
    {
        crisis = GetComponent<CrisisSequence>();
        crisis.OnArrowCorrect += HandleArrowCorrect;
        crisis.OnReelPass += HandleReelPass;
        cine = GetComponent<CinemachineImpulseSource>();
    }
    private void OnDestroy()
    {
        if(crisis != null)
        {
            crisis.OnArrowCorrect -= HandleArrowCorrect;
            crisis.OnReelPass -= HandleReelPass;
        }
    }
    void HandleArrowCorrect(KeyCode key)
    {
        
        switch(key)
        {
            case KeyCode.UpArrow:
                cine.GenerateImpulse(Vector3.up * arrowForce);
                break;
            case KeyCode.DownArrow:
                cine.GenerateImpulse(Vector3.down * arrowForce);
                break;
            case KeyCode.LeftArrow:
                cine.GenerateImpulse(Vector3.left * arrowForce);
                break;
            case KeyCode.RightArrow:
                cine.GenerateImpulse(Vector3.right * arrowForce);
                break;
        }
    }
    void HandleReelPass()
    {

    }
}
