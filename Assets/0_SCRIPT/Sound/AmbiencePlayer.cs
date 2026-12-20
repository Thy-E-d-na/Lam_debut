using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class AmbiencePlayer : MonoBehaviour
{
    [SerializeField] private SoundData[] sounds;
    [SerializeField] private bool randomStart = true; // NEW: untick for music, so it starts from the beginning

    // The AudioSource already on this object (added by RequireComponent).
    // Used only as a settings template: set 3D settings on it in the Inspector. It never plays.
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        foreach (SoundData sound in sounds)
        {
            if (sound == null || sound.Clip == null)
            {
                Debug.LogError("SoundData or AudioClip is not assigned on " + gameObject.name);
                continue;
            }

            // One new AudioSource per cue, so every layer can loop at the same time.
            AudioSource source = gameObject.AddComponent<AudioSource>();

            // New AudioSources start with default settings (2D), so copy the 3D settings from the template.
            source.spatialBlend = audioSource.spatialBlend;
            source.minDistance = audioSource.minDistance;
            source.maxDistance = audioSource.maxDistance;
            source.rolloffMode = audioSource.rolloffMode;
            source.dopplerLevel = audioSource.dopplerLevel;

            // Per-layer values come from the cue.
            source.clip = sound.Clip;
            source.volume = sound.Volume;
            source.outputAudioMixerGroup = SoundMngt.GetMixerGroup(sound.Category);

            // Start each layer at a random point so layers don't play in sync (ambience only).
            if (randomStart) source.time = Random.Range(0f, sound.Clip.length); // CHANGED

            // Ambience always loops.
            source.loop = true;
            source.Play();
        }
    }
}
