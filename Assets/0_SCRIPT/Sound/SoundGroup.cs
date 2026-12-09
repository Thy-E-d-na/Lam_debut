using UnityEngine;

// One cue made of several clips: each Play picks one at random (never the same one twice in a row).
[CreateAssetMenu(fileName = "NewSoundGroup", menuName = "Audio/Sound Group")]
public class SoundGroup : ScriptableObject
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField, Range(0, 1)] private float volume = 1f;
    [SerializeField] private SoundCategory category;

    [System.NonSerialized] private int lastIndex = -1; // runtime only, not saved in the asset

    public float Volume => volume;
    public SoundCategory Category => category;

    public AudioClip PickClip()
    {
        if (clips == null || clips.Length == 0) return null;

        int i = Random.Range(0, clips.Length);
        if (clips.Length > 1 && i == lastIndex) i = (i + 1) % clips.Length;
        lastIndex = i;
        return clips[i];
    }
}
