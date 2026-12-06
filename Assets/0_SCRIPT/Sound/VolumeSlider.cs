using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string parameterName;
    private Slider slider;
    private float lastValue = 1f;
    private void SetVolume(float value)
    {
        mixer.SetFloat(parameterName, Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20);
    }
    private void Start()
    {
        slider = GetComponent<Slider>();
        if (mixer.GetFloat(parameterName, out float dB))
        {
            slider.SetValueWithoutNotify(Mathf.Pow(10, dB / 20));
        }
        else Debug.LogError(parameterName);
        slider.onValueChanged.AddListener(SetVolume);
    }
    public void ToggleMute()
    {
        if (slider.value > slider.minValue)
        {
            lastValue = slider.value;
            slider.value = slider.minValue;
        }
        else
        {
            slider.value = lastValue;
        }
    }
}
