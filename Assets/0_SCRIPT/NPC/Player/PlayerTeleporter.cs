using System.Collections;
using UnityEngine;

public class PlayerTeleporter : MonoBehaviour
{
    [SerializeField] private ScreenFader fader;
    [SerializeField] private float blackHoldTime = 1f;
    private bool isTeleporting;
    public void TeleportTo(Transform target, float fadeTime = -1f, float holdTime = -1f)
    {
        if (target == null)
        {
            Debug.LogWarning("TeleportTo: target is not assigned");
            return;
        }
        if (isTeleporting) return;
        StartCoroutine(TeleportRoutine(target, fadeTime, holdTime));
    }

    IEnumerator TeleportRoutine(Transform target, float fadeTime, float holdTime)
    {
        isTeleporting = true;
        yield return fader.Fade(1f, fadeTime);
        TryGetComponent(out CharacterController cc);
      
        Vector3 pos = GroundedPosition(target.position, cc);
        transform.SetPositionAndRotation(pos, target.rotation);
        Physics.SyncTransforms();
        
        yield return new WaitForSeconds(holdTime > 0 ? holdTime : blackHoldTime);
        yield return fader.Fade(0f, fadeTime);
        isTeleporting = false;
    }
    private Vector3 GroundedPosition(Vector3 point, CharacterController cc)
    {
        Vector3 origin = point + Vector3.up * 1.5f;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 5f, ~0, QueryTriggerInteraction.Ignore))
        {
            // put the bottom of the capsule on the ground
            float offset = cc != null ? cc.height * 0.5f - cc.center.y + cc.skinWidth : 0.1f;
            return hit.point + Vector3.up * offset;
        }
        return point;   // no ground found: keep the original point
    }
}
