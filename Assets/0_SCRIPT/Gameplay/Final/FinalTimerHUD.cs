using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FinalTimerHUD : MonoBehaviour
{
    [SerializeField] TMP_Text timerText;
    [SerializeField] Image background;
    [SerializeField] float warnTime = 15f;
    [SerializeField] float blinkSpeed = 2f;
    [SerializeField] float minAlpha = 0.2f;
    float baseAlpha;
    FinalEncounterController controller;
    private void Start()
    {
        controller = FindAnyObjectByType<FinalEncounterController>();
        baseAlpha = background.color.a;
        
    }
    private void Update()
    {
      
        bool show = controller.Phase == FinalPhase.Escape;
        timerText.enabled = show;
        background.enabled = show;
        if (!show) return;

        int total = Mathf.CeilToInt(controller.TimeLeft);
        var m = total / 60;
        var s = total % 60;
        timerText.text = $"{m}:{s:00}";
      
        
        if (controller.TimeLeft <= warnTime) Fade();
        
    }

    void Fade()
    {
        float alpha = Mathf.Lerp(minAlpha, baseAlpha, Mathf.PingPong(Time.time * blinkSpeed, 1f));
        Color c = background.color;
        c.a = alpha;
        background.color = c;
    }
}
