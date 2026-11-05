using UnityEngine;
using System.Collections.Generic;
using System;

public enum FishingPhase
{
    Ready,
    Aiming,
    Casting,
    Crisis,
}
#region ||------ -------||

#endregion
public class Room1Controller : MonoBehaviour, IRoomController
{
    public List<CameraMngt> cams = new List<CameraMngt>();
    CameraMngt[] allCams;
    public bool isFishingSessionActive = false;
    GameObject player;
    public Vector3 CastPoint;
  
    [SerializeField] private CrisisSequence crisis;
    [SerializeField] private GameObject reticle;
    [SerializeField] private float reticleStartDistance = 50f;
    [SerializeField] private GameObject crisisCam;

    #region ||-------EVENTS------||
    public event Action OnCastStart;
    public event Action OnSessionEnd;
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
<<<<<<< HEAD
            aimingCam.SetActive(true);
=======
>>>>>>> parent of 90bf70d (someUI)
        }  
        else if (currentPhase == FishingPhase.Aiming && Input.GetKeyDown(KeyCode.Space))
        {
            CastPoint = reticle.transform.position;
            SetPhase(FishingPhase.Casting);
            crisisCam.gameObject.SetActive(true);
            OnCastStart?.Invoke();
        }
<<<<<<< HEAD
        else if(currentPhase == FishingPhase.Aiming && Input.GetKeyDown(KeyCode.Backspace)) 
        {
            SetPhase(FishingPhase.Ready);
        }
=======
>>>>>>> parent of 90bf70d (someUI)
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


    public FishingPhase currentPhase { get; private set; } = FishingPhase.Ready;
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
        currentPhase = FishingPhase.Ready;
        OnSessionEnd?.Invoke();
        crisisCam.gameObject.SetActive(false);
    }

}
