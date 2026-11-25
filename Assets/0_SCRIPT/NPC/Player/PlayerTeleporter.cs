using System.Collections;
using UnityEngine;

public class PlayerTeleporter : MonoBehaviour
{
    [SerializeField] private ScreenFader fader;
    [SerializeField] private float blackHoldTime = 1f;
    private bool isTeleporting;
    public void TeleportTo(Transform target, float fadeTime = -1f, float holdTime = -1f)
    {
        if (isTeleporting) return;
        else StartCoroutine(TeleportRoutine(target, fadeTime, holdTime));
    }

    IEnumerator TeleportRoutine(Transform target, float fadeTime, float holdTime)
    {
        isTeleporting = true;
        yield return fader.Fade(1f, fadeTime);
        TryGetComponent(out CharacterController cc);
        if (cc != null) cc.enabled = true;
        transform.SetPositionAndRotation(target.position, target.rotation);
        Physics.SyncTransforms();
        yield return new WaitForSeconds(holdTime > 0 ? holdTime : blackHoldTime);
        yield return fader.Fade(0f, fadeTime);
        isTeleporting = false;
    }
}
