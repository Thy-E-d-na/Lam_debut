using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Rendering.ShadowCascadeGUI;

public class timeHUD : MonoBehaviour
{
    [SerializeField] private TimeController timeControl;
    [SerializeField] private Slider slider;
    [SerializeField] private CanvasGroup group;
    private void Start()
    {
        slider.maxValue = timeControl.DayDuration;
        GameMngt.gmInstance.OnGameStateChanged += HandleState;
        HandleState(GameMngt.gmInstance.currentState);
    }
    private void HandleState(GameState state) => group.alpha = state == GameState.Working ? 1f : 0f;
    private void Update()
    {
        slider.value = timeControl.TimeLeft;
        slider.gameObject.SetActive(!timeControl.isTimeOff);
    }
}
