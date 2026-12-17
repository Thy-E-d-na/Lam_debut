using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DaySummUI : MonoBehaviour
{
    [SerializeField] private GameObject pnl;
    [SerializeField] private GameObject[] xMarks;
    [SerializeField] private GameObject[] passMarks;
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text sorted;
    [SerializeField] private SoundData confirmSound;
    [SerializeField] private float showDelay = 1.5f;
    private void Start()
    {
        pnl.SetActive(false);
        GameMngt.gmInstance.OnGameStateChanged += HandleChanged;
    }

    private void HandleChanged(GameState state)
    {
        if (state == GameState.DaySummary)
        {
            Invoke(nameof(ShowSummary), showDelay); // show the panel a bit later
        }
        else
        {
            CancelInvoke(nameof(ShowSummary));     // left DaySummary before the panel showed: don't show it
            pnl.SetActive(false);
        }
        
    }
    public void Confirm()
    {
        SoundMngt.Play(confirmSound);
        GameMngt.gmInstance.ConfirmSummary();
    }
    private void OnDestroy()
    {
        if (GameMngt.gmInstance != null)  GameMngt.gmInstance.OnGameStateChanged -= HandleChanged;
    }
    private void ShowSummary()
    {
        var core = CoreMngt.CoreInstance;
        sorted.text = core.SoulsClassified.ToString();
        slider.maxValue = core.DailyQuota;
        slider.value = core.SoulsClassified;
        for (int i = 0; i < xMarks.Length; i++)
            xMarks[i].SetActive(i < core.FailCount);

        for (int i = 0; i < passMarks.Length; i++)
            passMarks[i].SetActive(i < core.PassCount);

        coinText.text = core.DailyCoin.ToString();
        pnl.SetActive(true);
    }
}
