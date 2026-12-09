using UnityEngine;
using System.Collections;
public class TimeOffUI : MonoBehaviour
{
    [SerializeField] GameObject banner;
    [SerializeField] float showDuration = 2f;

    private void Start()
    {
        banner.SetActive(false);
        GameMngt.gmInstance.OnGameStateChanged += HandleState;
    }

    private void HandleState(GameState state)
    {
        if (state != GameState.DaySummary) return;
        CancelInvoke(nameof(HideBanner));
        banner.SetActive(true);
        Invoke(nameof(HideBanner), showDuration);
    }

    private void HideBanner()
    {
        banner.SetActive(false);
    }

    private void OnDestroy()
    {
        CancelInvoke();
        if (GameMngt.gmInstance != null)
            GameMngt.gmInstance.OnGameStateChanged -= HandleState;
    }
}
