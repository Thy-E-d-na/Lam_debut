using TMPro;
using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(Slider))]
public class PlayerSetting : MonoBehaviour
{
    private enum SettingType { Rotate, Jump }

    [SerializeField] private SettingType type = SettingType.Rotate;
    [SerializeField] private float minValue = 0.1f;
    [SerializeField] private float maxValue = 5f;
    [SerializeField] private TMP_Text valueText;
    private basicMovement player;
    private Slider slider;
    private void OnEnable()
    {
        if (player == null) player = FindAnyObjectByType<basicMovement>();
        if (player != null) slider.SetValueWithoutNotify(GetValue());
        UpdateText(slider.value);
        SetValue(GetValue());
    }
    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = minValue;
        slider.maxValue = maxValue;
        slider.wholeNumbers = false;
        slider.onValueChanged.AddListener(SetValue);
    }

    private void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(SetValue);
    }

    private float GetValue()
    {
        if (type == SettingType.Jump) return player.Levitation;
        return player.RotForce;
    }

    private void SetValue(float value)
    {
        UpdateText(value);
        if (player == null) return;

        if (type == SettingType.Jump) player.Levitation = value;
        else player.RotForce = value;
    }
    private void UpdateText(float value)
    {
        if (valueText != null) valueText.text = value.ToString("0.0");
    }
}
