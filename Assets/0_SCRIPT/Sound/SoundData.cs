using System;
using UnityEngine;
public enum SoundCategory
{
    Player,
    NPC,
    Interact,
    Ambient,
    Music,
}
[CreateAssetMenu(fileName = "NewSound", menuName = "Audio/Sound Data")]
public class SoundData : ScriptableObject
{
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0,1)] private float volume = 1f;
    [SerializeField]  private SoundCategory category;
    public AudioClip Clip { get => clip; }
    public float Volume { get => volume; }
    public SoundCategory Category { get => category; }
}
