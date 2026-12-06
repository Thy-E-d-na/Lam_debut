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
       
        if (SoundInstance == null)
        {
            Debug.LogError("SoundMngt instance is not initialized.");
            return;
        }
        if(data == null )
        {
            Debug.LogError($"SoundData is null." );
            return;
        }
        if(data.Clip == null)
        {
            Debug.LogError($"SoundData Clip is null." + data.name);
            return;
        }
        if (!SoundInstance.sources.TryGetValue(data.Category, out AudioSource source))
        {
            Debug.LogError($"NO route" + data.Category + data.name);
            return;
        }
        source.PlayOneShot(data.Clip, data.Volume);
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
