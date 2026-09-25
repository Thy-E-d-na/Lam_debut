using UnityEngine;

public class SoundMngt : MonoBehaviour
{
    public static SoundMngt SoundInstance;
    private void Awake()
    {
        if (SoundInstance == null)
        {
            SoundInstance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


}
