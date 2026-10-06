using UnityEngine;
using System.Collections.Generic;

public class Room1Controller : MonoBehaviour, IRoomController
{
    public List<CameraMngt> cams = new List<CameraMngt>();
    CameraMngt[] allCams;
    public bool isFishingSessionActive = false;
    GameObject player;
    private void Start()
    {
        allCams = FindObjectsByType<CameraMngt>();
        cams.AddRange(allCams);
        player = GameObject.FindGameObjectWithTag("Player");
    }
    public void ResetRoom()
    {
        // Implement the logic to reset the room state here
        Debug.Log("Room 1 has been reset.");
    }
    public void Freeze()
    {
        // Implement the logic to freeze the room state here
        Debug.Log("Room 1 has been frozen.");
    }
    public void StartFishing()
    {
        foreach (var cam in cams)
        { 
            if(cam.isCamActive) cam.DisableCam();
        }
        isFishingSessionActive = true;
        player.GetComponent<basicMovement>().SetState(PlayerState.Fishing);
    }
    public void StopFishing()
    {
        foreach (var cam in cams)
        {
            if (cam.isCamActive)
                cam.EnableCam();
        }
        isFishingSessionActive = false;
        player.GetComponent<basicMovement>().SetState(PlayerState.Normal);
    }

}
