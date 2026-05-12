using UnityEngine;
using UnityEngine.UI;

public class timeHUD : MonoBehaviour
{
    private float timeRemaining;
    public TMPro.TextMeshProUGUI timeText;
   
    void Update()
    {
        timeRemaining = GameMngt.instance.shiftMngt.timeLeft;
        timeText.text = "Time Left: " + timeRemaining.ToString("F0") + "s";
    }
}
