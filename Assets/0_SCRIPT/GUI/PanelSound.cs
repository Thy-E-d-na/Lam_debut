using UnityEngine;

public class PanelSound : MonoBehaviour
{
    [SerializeField] private SoundData openSound;
    [SerializeField] private SoundData closeSound;
    private bool isQuitting;
    private void OnApplicationQuit() => isQuitting = true;
    private void OnEnable()
    {
        if (Time.timeSinceLevelLoad < 0.1f) return;
        if (openSound == null || SoundMngt.SoundInstance == null) return;
        SoundMngt.Play(openSound);
    }

    private void OnDisable()
    {
        if (isQuitting) return;
        if (Time.timeSinceLevelLoad < 0.1f) return;
        if (closeSound == null || SoundMngt.SoundInstance == null) return;
        SoundMngt.Play(closeSound);
    }
}
