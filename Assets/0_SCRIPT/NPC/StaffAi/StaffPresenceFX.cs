using UnityEngine;
using UnityEngine.Rendering;

public class StaffPresenceFX : MonoBehaviour
{
    [SerializeField] Transform staff;
    [SerializeField] Volume volume;
    [SerializeField] float farDistance = 25f;
    [SerializeField] float nearDistance = 3f;
    [SerializeField] float fogDensityNormal = 0f;
    [SerializeField] float fogDensityMax = 0.15f;
    [SerializeField] AnimationCurve curve = AnimationCurve.Linear(0, 0, 1, 1);

    [Header("Danger sound")]                   // NEW
    [SerializeField] SoundData dangerLoop;     // NEW: gets louder together with the screen effect
    AudioSource dangerSource;                  // NEW

    void Start()                               // NEW
    {
        SetupDangerLoop();
    }

    void Update()
    {
        float t = 0f;
        if (staff != null && staff.gameObject.activeInHierarchy)
        {
            float dist = Vector3.Distance(transform.position, staff.position);
            t = Mathf.InverseLerp(farDistance, nearDistance, dist);
            t = curve.Evaluate(t);
        }
        ApplyEffect(t);
        ApplyDangerSound(t);                   // NEW
    }

    void ApplyEffect(float t)
    {
        volume.weight = t;
        RenderSettings.fogDensity = Mathf.Lerp(fogDensityNormal, fogDensityMax, t);
    }

    void SetupDangerLoop()                     // NEW
    {
        dangerSource = gameObject.AddComponent<AudioSource>();
        dangerSource.playOnAwake = false;
        dangerSource.loop = true;
        dangerSource.spatialBlend = 0f;
        dangerSource.volume = 0f;
        if (dangerLoop == null || dangerLoop.Clip == null) return;

        dangerSource.clip = dangerLoop.Clip;
        dangerSource.outputAudioMixerGroup = SoundMngt.GetMixerGroup(dangerLoop.Category);
        dangerSource.Play();
    }

    void ApplyDangerSound(float t)             // NEW
    {
        if (dangerSource == null || dangerSource.clip == null) return;

        dangerSource.volume = t * dangerLoop.Volume; // silent when far, full when the staff is close

        if (Time.timeScale == 0f && dangerSource.isPlaying) dangerSource.Pause();
        else if (Time.timeScale > 0f && !dangerSource.isPlaying) dangerSource.UnPause();
    }
}