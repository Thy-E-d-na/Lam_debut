using UnityEngine;

public class RodAim : MonoBehaviour
{
    [SerializeField] float nearPitch = -40f;
    [SerializeField] float farPitch = -10f;
    [SerializeField] float maxDistance = 20f;

    [SerializeField] Vector3 readyPosition;
    [SerializeField] Vector3 readyRotation;
    Vector3 defaultLocalPos;

    private Room1Controller room1;
    Transform reticle;

    Quaternion defaultLocalRot;
   
    [SerializeField] Vector3 rotationOffset;
    private void Awake()
    {
        defaultLocalRot = transform.localRotation;
        defaultLocalPos = transform.localPosition;
    }
    private void Start()
    {
        room1 = FindAnyObjectByType<Room1Controller>();
        if(room1 != null)
        {
            reticle = room1.Reticle;
        }
    }
    private void LateUpdate()
    {
        if (room1 != null && room1.isFishingSessionActive && room1.currentPhase == FishingPhase.Ready)
        {
            transform.localPosition = readyPosition;
            transform.localRotation = Quaternion.Euler(readyRotation); return;
        }
        transform.localPosition = defaultLocalPos;
        if (room1 == null || room1.currentPhase != FishingPhase.Aiming) 
        { 
            transform.localRotation = defaultLocalRot; return; 
        }
        Vector3 dir = reticle.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;
        float t = Mathf.Clamp01(dir.magnitude / maxDistance);
        float pitch = Mathf.Lerp(nearPitch, farPitch, t);
        transform.rotation = Quaternion.LookRotation(dir) * Quaternion.Euler(pitch, 0f, 0f) * Quaternion.Euler(rotationOffset);

    }

    
}
