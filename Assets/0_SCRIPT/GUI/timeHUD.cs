using UnityEngine;
using UnityEngine.UI;

public class timeHUD : MonoBehaviour
{
    [SerializeField] private TimeController timeControl;
    [SerializeField] private Slider slider;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private CrisisSequence crisis;
    private void Start()
    {
        slider.maxValue = timeControl.DayDuration;
    }
    private void Update()
    {
        slider.value = timeControl.TimeLeft;
        bool show = GameMngt.gmInstance.currentState == GameState.Working && !crisis.ObtainPnl;
        group.alpha = show ? 1f : 0f;
    }
}
