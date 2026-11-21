using UnityEngine;
using UnityEngine.UI;

public class timeHUD : MonoBehaviour
{
    [SerializeField] private TimeController timeControl;
    [SerializeField] private Slider slider;
    private void Start()
    {
        slider.maxValue = timeControl.DayDuration;
    }
    private void Update()
    {
        slider.value = timeControl.TimeLeft;
        slider.gameObject.SetActive(!timeControl.isTimeOff);
    }
}
