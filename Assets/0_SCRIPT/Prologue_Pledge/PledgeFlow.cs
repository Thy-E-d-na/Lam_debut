using UnityEngine;
using UnityEngine.SceneManagement;

public class PledgeFlow : MonoBehaviour
{
    private enum Step { PressAnyKey, Reading, Stamping, Done }

    [SerializeField] private GameObject pressAnyKey;
    [SerializeField] private GameObject contractPnl;
    [SerializeField] private GameObject nextBtn;
    [SerializeField] private cursorMove stampCursor;
    [SerializeField] private int gameplaySceneIndex = 2;

    private Step step;

    private void Start()
    {
        Cursor.visible = false;
        pressAnyKey.SetActive(true);
        contractPnl.SetActive(false);
        ShowNext(false);
        stampCursor.gameObject.SetActive(false); // the stamp only shows up in the Stamping step
        stampCursor.OnStamped += HandleStamped;
        step = Step.PressAnyKey;
    }

    private void OnDestroy()
    {
        if (stampCursor != null) stampCursor.OnStamped -= HandleStamped;
    }

    private void Update()
    {
        switch (step)
        {
            case Step.PressAnyKey:
                if (Input.anyKeyDown)
                {
                    pressAnyKey.SetActive(false);
                    contractPnl.SetActive(true);
                    step = Step.Reading;
                }
                break;

            case Step.Reading:
                if (EnterPressed())
                {
                    contractPnl.SetActive(false);
                    stampCursor.gameObject.SetActive(true);
                    step = Step.Stamping;
                }
                break;

            case Step.Done:
                if (EnterPressed()) Go();
                break;
        }
    }

    private void HandleStamped()
    {
        ShowNext(true);
        step = Step.Done;
    }

    // The button and its label are always shown or hidden together
    private void ShowNext(bool show)
    {
        nextBtn.SetActive(show);
    }

    private bool EnterPressed() =>
        Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);

    // Next button (or Enter): start the game
    public void Go()
    {
        SceneManager.LoadScene(gameplaySceneIndex);
    }
}
