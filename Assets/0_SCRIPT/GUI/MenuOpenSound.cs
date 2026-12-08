using UnityEngine;

public class MenuOpenSound : MonoBehaviour
{
    [SerializeField] private SoundData openSound;

    private void OnEnable()
    {
        if (Time.timeSinceLevelLoad < 0.1f) return;
        if (openSound == null || SoundMngt.SoundInstance == null) return;
        SoundMngt.Play(openSound);
    }
}
