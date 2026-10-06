using UnityEngine;

public interface ICameraController 
{
    public bool isCamActive { get; }
    public void DisableCam();
    public void EnableCam();
}
