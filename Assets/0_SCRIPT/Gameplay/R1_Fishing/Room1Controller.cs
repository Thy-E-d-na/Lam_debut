using UnityEngine;
using System.Collections.Generic;







public enum FishingPhase
{
    Ready,
    Aiming,
    Casting,
    Crisis,
}


public class Room1Controller : MonoBehaviour, IRoomController
{
    public List<CameraMngt> cams = new List<CameraMngt>();
    CameraMngt[] allCams;
    public bool isFishingSessionActive = false;
    GameObject player;
    [SerializeField] private CrisisSequence crisis;

    [SerializeField] private GameObject reticle;
    [SerializeField] private float reticleStartDistance = 50f;

    #region dk event
    private void HandleCrisisStart() => SetPhase(FishingPhase.Crisis); //what happen as crisis flag from CrisisSequence call

    private void HandleCrisisEnd()
    {
        if (CoreMngt.CoreInstance.HasRod) SetPhase(FishingPhase.Aiming);
        else StopFishing();
    }
    private void OnDestroy()
    {
        crisis.OnCrisisStart -= HandleCrisisStart;
        crisis.OnCrisisEnd -= HandleCrisisEnd;
    }


    #endregion

    public FishingPhase currentPhase { get; private set; } = FishingPhase.Ready;

    public Transform Reticle => reticle.transform;
    private void Start()
    {
        allCams = FindObjectsByType<CameraMngt>();
        cams.AddRange(allCams);
        player = GameObject.FindGameObjectWithTag("Player");

        //event 
        crisis.OnCrisisStart += HandleCrisisStart;
        crisis.OnCrisisEnd += HandleCrisisEnd;
    }
    private void Update()
    {
        if (!isFishingSessionActive) return;
        if(currentPhase == FishingPhase.Ready && Input.GetKeyDown(KeyCode.Space))
        {
            SetPhase(FishingPhase.Aiming);
        }
    }

    #region interface
    public void ResetRoom()
    {
        Debug.Log("Room 1 has been reset.");
    }
    public void Freeze()
    {
        Debug.Log("Room 1 has been frozen.");
    }
    #endregion

    public void SetPhase(FishingPhase phase)
    {
        currentPhase = phase;
        if (phase == FishingPhase.Ready)
        {
            player.GetComponent<basicMovement>().SetState(PlayerState.Fishing);
        }
        else
        {
            player.GetComponent<basicMovement>().SetState(PlayerState.FishingLocked);
        }
        Debug.Log("Phase: " + phase);
        reticle.SetActive(phase == FishingPhase.Aiming);
        Vector3 pos = player.transform.position + player.transform.forward * reticleStartDistance;
        pos.y = 105f;
        reticle.transform.position = pos;
    }
  
    public void StartFishing()
    {
        foreach (var cam in cams)
        {
            if (cam.isCamActive) cam.DisableCam();
        }
        isFishingSessionActive = true;
        SetPhase(FishingPhase.Ready);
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
        reticle.SetActive(false);
    }

}
