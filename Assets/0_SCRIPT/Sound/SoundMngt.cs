using UnityEngine.Serialization;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
public struct CategoryRoute
{
    [SerializeField] private SoundCategory category;
    [SerializeField] private AudioMixerGroup mixerGroup;
    public SoundCategory Category { get => category; }
    public AudioMixerGroup MixerGroup { get => mixerGroup; }
}


public class SoundMngt : MonoBehaviour
{
    public static SoundMngt SoundInstance;
    private void Awake()
    {
        if (SoundInstance == null)
        {
            SoundInstance = this;
            DontDestroyOnLoad(gameObject);
            foreach (CategoryRoute entry in categoryRoutes)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.outputAudioMixerGroup = entry.MixerGroup;
                source.playOnAwake = false;
                sources[entry.Category] = source;
            }
        }
        else
        {
            Destroy(gameObject);
        }
       
    }

    [FormerlySerializedAs("categoryGroups")]
    [SerializeField] private CategoryRoute[] categoryRoutes;
    private Dictionary<SoundCategory, AudioSource> sources = new Dictionary<SoundCategory, AudioSource>();

    public static void Play(SoundData data)
    {
        if (data == null)
        {
            Debug.LogError("SoundData is null.");
            return;
        }
        PlayClip(data.Clip, data.Volume, data.Category, data.name);
    }

    // Same as Play(SoundData), but picks one random clip from the group.
    public static void Play(SoundGroup group)
    {
        if (group == null)
        {
            Debug.LogError("SoundGroup is null.");
            return;
        }
        PlayClip(group.PickClip(), group.Volume, group.Category, group.name);
    }

    // Shared by both Play methods: send the clip to its category's AudioSource.
    private static void PlayClip(AudioClip clip, float volume, SoundCategory category, string cueName)
    {
        if (SoundInstance == null)
        {
            Debug.LogError("SoundMngt instance is not initialized.");
            return;
        }
        if (clip == null)
        {
            Debug.LogError("No clip in " + cueName);
            return;
        }
        if (!SoundInstance.sources.TryGetValue(category, out AudioSource source))
        {
            Debug.LogError("No route for category " + category + " (cue: " + cueName + ")");
            return;
        }
        source.PlayOneShot(clip, volume);
    }

    public static AudioMixerGroup GetMixerGroup(SoundCategory category)
    {
        if(SoundInstance == null)         {
            Debug.LogError("SoundMngt instance is not initialized.");
            return null;
        }
        foreach (CategoryRoute entry in SoundInstance.categoryRoutes)
        {
            if (entry.Category == category)
            {
                return entry.MixerGroup;
            }
        }
        Debug.LogError($"MixerGroup for category {category} not found.");
        return null;
    }




    [SerializeField] private SoundData testSound;
    [ContextMenu("Test Play")]
    private void TestPlay()
    {
        Play(testSound);
    }


}
