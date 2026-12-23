using TMPro;
using UnityEngine;

public class InteractCheck : MonoBehaviour //= class PlayerInteract 
{

    TMP_Text interaction_text;
    private Vector3 targetDir;
    [SerializeField] private float _r = 5f;
    [SerializeField] private float soulRange = 1f;
    [SerializeField] private float riverRange = 3f;

    [SerializeField] private Room1Controller room1;
    [SerializeField] private Room3Controller room3;
    [SerializeField] private InteractPromptUI promptUI;
    private basicMovement _movement;

    [Header("Interact Obj")]
    [SerializeField] private float interactRange = 1f;
    [SerializeField] private float promptHeight = 3f;
    private InteractableSoul activeSoul;

    [SerializeField] private TutorialPopup fishingTutorial;
    private void Start()
    {
        interaction_text = promptUI.describeText.GetComponent<TMP_Text>();
        _movement = GetComponent<basicMovement>();
    }

    void Update()
    {
        interaction_text.text = "";
        bool talking = DialogueMngt.DiaInstance != null && DialogueMngt.DiaInstance.isInDialogue;
        if (talking)
        {
            if (activeSoul != null && AdvancePressed()) activeSoul.Interact();
            ShowWorldPrompt(null);
            DescribeToggle(false);
            return;
        }
        bool soulTakesE = false;
        if ((GameMngt.gmInstance != null && GameMngt.gmInstance.IsInteractMenuOpen) 
            || TutorialState.IsOpen)
        {
            ShowWorldPrompt(null);
            DescribeToggle(false);
            return;
        }
        bool showPrompt = false;
        bool fishing = room1 != null && room1.isFishingSessionActive;
        bool sorting = room3 != null && room3.isInSortingSession;

        // ----- Room 1: soul + river (only in Gameplay) -----

        if (room1 != null)
        {
            promptUI.X_quitFishing.SetActive(fishing);
            if (!fishing)
            {
               

                var soul = InteractCheckSoul();
                if (soul != null && soul.CanInteract)
                {
                    soulTakesE = true;
                    showPrompt = true;
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        activeSoul = soul;
                        soul.Interact();
                    }
                }

                var river = RiverCheck();
                if (river != null && !talking && soul == null)
                {
                    showPrompt = true;
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        if (fishingTutorial != null) fishingTutorial.Trigger();
                        room1.StartFishing();
                        promptUI.X_quitFishing.SetActive(true);
                    }
                }

            }
            if (fishing && Input.GetKeyDown(KeyCode.X))
            {
                room1.StopFishing();
            }
        }

        if (!sorting && !talking && !soulTakesE)
        {
            InteractableObject interactable = InteractCheckObj();            
            if (interactable != null)
            {
                interactable.TryGetComponent(out I_Interactable target);
                if (target != null && target.CanInteract) showPrompt = true;
                if (Input.GetKeyDown(KeyCode.E) && target != null && target.CanInteract)
                {
                    target.Interact();
                    if(interactable.InteractSound != null) SoundMngt.Play(interactable.InteractSound);
                }
                    
            }

        }


        if (sorting && Input.GetKeyDown(KeyCode.X)) room3.StopSorting();
        ShowWorldPrompt(showPrompt ? transform : null);
        DescribeToggle(!string.IsNullOrEmpty(interaction_text.text));
        
    }
    public bool IsBusy
    {
        get
        {
            bool talking = DialogueMngt.DiaInstance != null && DialogueMngt.DiaInstance.isInDialogue;
            bool fishing = room1 != null && room1.isFishingSessionActive;
            bool sorting = room3 != null && room3.isInSortingSession;
            return talking || fishing || sorting;
        }
    }
    public InteractableObject RiverCheck()
    {

        int mask = LayerMask.GetMask("FishingSpot");
        Collider[] arr = Physics.OverlapSphere(transform.position, riverRange, mask);
        foreach (Collider col in arr)
        {
            Vector3 dir = col.bounds.center - transform.position;
            dir.y = 0f;
            var spot = col.GetComponentInParent<InteractableObject>();
            if (spot != null && Vector3.Angle(transform.forward, dir) <= 45f)
            {
                interaction_text.text = spot.GetDescription();
                return spot;
            }
        }
        return null;
    }

    public InteractableObject InteractCheckObj()
    {
        int mask = LayerMask.GetMask("Interactable");
        Collider[] arr = Physics.OverlapSphere(transform.position, interactRange, mask);
        foreach (Collider col in arr)
        {
            targetDir = col.transform.position - transform.position;
            if (Vector3.Angle(transform.forward, targetDir) <= 60f && col.TryGetComponent(out InteractableObject interact))
            {
                interaction_text.text = interact.GetDescription();
                return interact;
            }
        }
        return null;
    }
    private void ShowWorldPrompt(Transform t)
    {
        promptUI.E_teleport.SetActive(t != null);
        if (t == null) return;
        promptUI.E_teleport.transform.position = t.position + (Vector3.up + Vector3.right) * promptHeight;
    }
    public InteractableSoul InteractCheckSoul()
    {
        int mask = LayerMask.GetMask("CollectedSoul");
        Collider[] arr = Physics.OverlapSphere(transform.position, soulRange, mask);
        foreach (Collider col in arr)
        {
            targetDir = col.transform.position - transform.position;

            if (Vector3.Angle(transform.forward, targetDir) <= 45f && col.TryGetComponent(out InteractableSoul interact) && col.TryGetComponent(out InteractableObject d))
            {
                interaction_text.text = d.GetDescription();
                return interact;
            }
        }
        interaction_text.text = null;
       
        return null;
    }

    private bool AdvancePressed()
    {
        return Input.GetKeyDown(KeyCode.E) 
            || Input.GetKeyDown(KeyCode.Return) 
            || Input.GetKeyDown(KeyCode.KeypadEnter) 
            || Input.GetKeyDown(KeyCode.Space) 
            || Input.GetMouseButtonDown(0);
    }


    private void DescribeToggle(bool x)
    {

        promptUI.interaction_Info_UI.SetActive(x);
    }
}
