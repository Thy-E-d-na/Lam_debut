using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class QualitySlider : MonoBehaviour
{
    [SerializeField] private TMP_Text label; // shows the current level name, e.g. "Low"

    private Slider slider;
    private int Count => QualitySettings.names.Length;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.wholeNumbers = true;
        slider.minValue = 0;
        slider.maxValue = Count - 1;
        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    // Show the current level every time the Settings panel opens
    private void OnEnable()
    {
        if (slider == null) return;
        slider.SetValueWithoutNotify(Flip(QualitySettings.GetQualityLevel()));
        UpdateLabel();
    }

    private void OnSliderChanged(float value)
    {
        QualityPref.Set(Flip((int)value));
        UpdateLabel();
    }

    // The Quality list goes best to lowest (Normal, Low, Retro),
    // but the slider goes lowest (left) to best (right), so the index is flipped
    private int Flip(int i) => Count - 1 - i;

    private void UpdateLabel()
    {
        if (label != null) label.text = QualitySettings.names[QualitySettings.GetQualityLevel()];
    }
}