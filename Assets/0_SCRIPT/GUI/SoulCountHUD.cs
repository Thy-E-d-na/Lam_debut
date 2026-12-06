using TMPro;
using UnityEngine;
using UnityEngine.Timeline;

public class SoulCountHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text countText;
    [SerializeField] private CanvasGroup group;
    private CrisisSequence crisis;
    private int lastCount = -1;
    private SoulBag bag;
    private void Start()
    {
        crisis = FindAnyObjectByType<CrisisSequence>();
        bag = FindAnyObjectByType<SoulBag>();
    }
    private void Update()
    {        
        bool show = GameMngt.gmInstance.currentState == GameState.Working && !crisis.ObtainPnl;
        group.alpha = show ? 1f : 0f;
        if (bag.Count == lastCount) return;
        lastCount = bag.Count;
        countText.text = "x" + lastCount;
    }
}
