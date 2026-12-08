using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(AudioSource))]
public class InteractWarnHUD : MonoBehaviour
{
    [SerializeField] private GameObject eye;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Volume redVolume;
    [SerializeField] private AnimationCurve pulseCurve;
    [SerializeField] private SoundData warnSound;
    [SerializeField] private Volume flickerVolume;
    [SerializeField] private float flickerCycle = 1f;
    [SerializeField] private float fadeOutTime = 0.4f;
    [SerializeField] private float[] slowFactors = { 0.6f, 0.5f, 0.4f };
    [SerializeField] private float[] eyeDurations = { 3f, 4f, 5f };
    [SerializeField] private float[] redStrengths = { 0.35f, 0.55f, 0.8f };

    private SpeedModifier speed;
    private AudioSource audioSource;
    private void Start()
    {
        CoreMngt.CoreInstance.OnSoulTalked += Play;
        speed = FindObjectOfType<SpeedModifier>();
        redVolume.weight = 0f;
        audioSource = GetComponent<AudioSource>();
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.OnPauseChanged += HandlePause;
    }
    void Play(int count)
    {
        int i = Mathf.Clamp(count - 1, 0, eyeDurations.Length - 1);
        StopAllCoroutines();
        StartCoroutine(WarningRoutine(i));
    }
    IEnumerator WarningRoutine(int i)
    {
        group.alpha = redStrengths[i];
        eye.SetActive(true);
        speed.ApplySlow(slowFactors[i], eyeDurations[i]);
        float startVolume = audioSource.volume;
        float fadeStart = eyeDurations[i] - fadeOutTime;
        if (warnSound != null && warnSound.Clip != null)
        {
            audioSource.clip = warnSound.Clip;
            audioSource.volume = warnSound.Volume;
            // Same mixer routing as every other sound: the cue's category decides the group.
            audioSource.outputAudioMixerGroup = SoundMngt.GetMixerGroup(warnSound.Category);
            audioSource.Play();
        }
        float t = 0f;
        while (t < eyeDurations[i])
        {
            t += Time.deltaTime;
            redVolume.weight = pulseCurve.Evaluate(t) * redStrengths[i];
            flickerVolume.weight = (1f - Mathf.Cos(t * 2f * Mathf.PI / flickerCycle)) * 0.5f * redStrengths[i];

            if (t > fadeStart)
            {
                audioSource.volume = Mathf.Lerp(startVolume, 0f, (t - fadeStart) / fadeOutTime);
            }
            yield return null;
        }
        audioSource.Stop();
        redVolume.weight = 0f;
        flickerVolume.weight = 0f;
        group.alpha = 0f;
        audioSource.Stop();
        eye.SetActive(false);

        CoreMngt.CoreInstance.TryTriggerFinalEvent();
    }
    private void HandlePause(bool paused)
    {
        if (paused) audioSource.Pause();
        else audioSource.UnPause();
    }
    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null)
        {
            CoreMngt.CoreInstance.OnSoulTalked -= Play;
        }
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.OnPauseChanged -= HandlePause;
    }
}
