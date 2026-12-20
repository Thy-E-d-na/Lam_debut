using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CutscenePlayer : MonoBehaviour
{
    [SerializeField] private CutsceneDialogue dialogue;          // on the same object
    [SerializeField] private KeyCode skipKey = KeyCode.Backspace;

    [Header("Test only - used when the scene is played on its own")]
    [SerializeField] private string[] testStates;

    private Animator animator;
    private string[] states;
    private int index;
    private bool finished;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        GameMngt gm = GameMngt.gmInstance;
        states = (gm != null && gm.PendingCutscenes != null) ? gm.PendingCutscenes : testStates;
        index = 0;
        PlayCurrent();
    }

    private void PlayCurrent()
    {
        if (states == null || index >= states.Length)
        {
            Finish();
            return;
        }
        animator.speed = 1f;
        animator.Play(states[index], 0, 0f);
    }

    // Animation Event: pause the clip, run a dialogue, then continue the clip.
    public void PlayDialogue(Object dialogueAsset)
    {
        DialogueData data = dialogueAsset as DialogueData;
        if (data == null || dialogue == null) return;
        animator.speed = 0f;
        dialogue.Run(data, () => animator.speed = 1f);
    }

    // Animation Event on the last frame of every cutscene clip: go to the next clip.
    public void EndCutscene()
    {
        index++;
        PlayCurrent();
    }

    private void Update()
    {
        if (Input.GetKeyDown(skipKey)) Finish();
    }

    // Skip or last clip done: load the next scene of the flow.
    private void Finish()
    {
        if (finished) return;
        finished = true;

        GameMngt gm = GameMngt.gmInstance;
        if (gm != null && gm.AfterCutsceneScene != null) gm.FinishCutscene();
        else Debug.Log("[Cutscene] finished (test run, no next scene)");
    }
}