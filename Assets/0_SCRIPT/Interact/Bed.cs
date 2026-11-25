using System.Collections;
using UnityEngine;

public class Bed : MonoBehaviour, I_Interactable
{
    [SerializeField] private ScreenFader fader;
    [SerializeField] private float fadeTime = 1.2f;
    [SerializeField] private float holdTime = 2f;
    private bool isSleeping;
    public bool CanInteract => GameMngt.gmInstance.currentState == GameState.Bedroom && !isSleeping;
    public void Interact()
    {
        if(isSleeping || GameMngt.gmInstance.currentState != GameState.Bedroom) return;
        else StartCoroutine(SleepRoutine());
        GameMngt.gmInstance.Sleep();
    }
    private IEnumerator SleepRoutine()
    {
        isSleeping = true;
        yield return fader.Fade(1f, fadeTime);
        yield return new WaitForSeconds(holdTime);

        if (!GameMngt.gmInstance.Sleep()) yield break;   // game over ? Menu is loading

        yield return fader.Fade(0f, fadeTime);
        GameMngt.gmInstance.BeginDay();
        isSleeping = false;
    }
}
