using UnityEngine;

public class PlayFootstep : MonoBehaviour
{
    [SerializeField] private SoundData sound;
    public void PlaySound()
    {
        SoundMngt.Play(sound);
    }
}
