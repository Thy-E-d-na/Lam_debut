using System.Collections;
using UnityEngine;

public class PlayerTeleporter : MonoBehaviour
{
    [SerializeField] private ScreenFader fader;
    [SerializeField] private float blackHoldTime = 1f;
    private bool isTeleporting;
    public void TeleportTo(Transform target)
    {
        if (isTeleporting) return;
        else StartCoroutine(TeleportRoutine(target));
    }

    IEnumerator TeleportRoutine(Transform target)
    {
        isTeleporting = true;
        yield return fader.Fade(1f);
        TryGetComponent(out CharacterController cc);
        if (cc != null) cc.enabled = true;
        transform.SetPositionAndRotation(target.position, target.rotation);
        Physics.SyncTransforms();
        yield return new WaitForSeconds(blackHoldTime);
        yield return fader.Fade(0f);
        isTeleporting = false;
    }
}
