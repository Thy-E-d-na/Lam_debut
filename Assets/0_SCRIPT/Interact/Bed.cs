using System.Collections;
using UnityEngine;

public class Bed : MonoBehaviour, I_Interactable
{
    [SerializeField] private ScreenFader fader;
    [SerializeField] private float fadeTime = 1.2f;
    [SerializeField] private float holdTime = 2f;
    [SerializeField] private float dayTextTime = 1.5f;
    private bool isSleeping;
    public bool CanInteract => GameMngt.gmInstance.currentState == GameState.Bedroom && !isSleeping;
    public void Interact()
    {
        if(isSleeping || GameMngt.gmInstance.currentState != GameState.Bedroom) return;
        isSleeping = true;
        StartCoroutine(SleepRoutine());
    }
    private IEnumerator SleepRoutine()
    {
        
        yield return fader.Fade(1f, fadeTime);
        yield return new WaitForSeconds(holdTime);

        if (!GameMngt.gmInstance.Sleep()) yield break;   // game over ? Menu is loading
        fader.SetMessage($"Day {CoreMngt.CoreInstance.CurrentDay}");
        yield return new WaitForSeconds(dayTextTime);
        yield return fader.Fade(0f, fadeTime);
        fader.SetMessage("");
        GameMngt.gmInstance.BeginDay();
        isSleeping = false;
    }
}
