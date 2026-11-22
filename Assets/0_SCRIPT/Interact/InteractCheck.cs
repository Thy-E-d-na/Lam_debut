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

    private void Start()
    {
        interaction_text = promptUI.interaction_Info_UI.GetComponent<TMP_Text>();
        _movement = GetComponent<basicMovement>();
    }

    void Update()
    {
        interaction_text.text = "";
        bool fishing = room1 != null && room1.isFishingSessionActive;
        bool sorting = room3 != null && room3.isInSortingSession;

        // ----- Room 1: soul + river (only in Gameplay) -----

        if (room1 != null)
        {
            if (!fishing)
            {
                var soul = InteractCheckSoul();
                if (soul != null && Input.GetKeyDown(KeyCode.E))
                {
                    promptUI.E_talk.SetActive(true);
                    _movement.SetState(PlayerState.Talking);

                    //TODO check then dialogue soul.Interact();
                }
                var obj = RiverCheck();
                if (obj != null && Input.GetKeyDown(KeyCode.E))
                {
                    room1.StartFishing();
                    interaction_text.text = "";
                    promptUI.E_fishing.SetActive(false);
                    promptUI.X_quitFishing.SetActive(true);
                }
            }
            if (fishing && Input.GetKeyDown(KeyCode.X))
            {

                promptUI.X_quitFishing.SetActive(false);
                room1.StopFishing();
            }
        }

        // ----- Interactable objects: scale + I_Interactable (both scenes) -----
        if (!sorting)
            if (room3 != null)
            {
                if (!sorting)
                {
                    InteractableObject interactable = InteractCheckObj();
                    DescribeToggle(!string.IsNullOrEmpty(interaction_text.text));

                    bool isScale = interactable != null && interactable.TryGetComponent(out KarmaScale scale);
                    I_Interactable target = null;
                    if (interactable != null) interactable.TryGetComponent(out target);

                    promptUI.E_useScale.SetActive(isScale && room3.isInRoom3);
                    ShowWorldPrompt(target != null ? this.transform : null);

                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        if (isScale && room3.isInRoom3)
                        {
                            promptUI.E_useScale.SetActive(false);
                            room3.StartSorting();
                        }
                        else if (target != null)
                        {
                            target.Interact();
                        }
                    }
                }

                if (sorting && Input.GetKeyDown(KeyCode.X)) room3.StopSorting();

                DescribeToggle(!string.IsNullOrEmpty(interaction_text.text));
            }



    }
    public InteractableObject RiverCheck()
    {

        int mask = LayerMask.GetMask("River");
        Collider[] arr = Physics.OverlapSphere(transform.position, riverRange, mask);
        foreach (Collider col in arr)
        {
            var _dir = col.transform.position - transform.position;
            if (Vector3.Angle(transform.forward, _dir) <= 45f && col.TryGetComponent(out InteractableObject i))
            {
                interaction_text.text = i.GetDescription();
                promptUI.E_fishing.SetActive(true);
                return i;
            }

        }
        promptUI.E_fishing.SetActive(false);
        return null;
    }

    public InteractableObject InteractCheckObj()
    {
        int mask = LayerMask.GetMask("Interactable");
        Collider[] arr = Physics.OverlapSphere(transform.position, interactRange, mask);
        foreach (Collider col in arr)
        {
            targetDir = col.transform.position - transform.position;
            if (Vector3.Angle(transform.forward, targetDir) <= 45f && col.TryGetComponent(out InteractableObject interact))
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
        promptUI.E_talk.SetActive(false);
        return null;
    }

    //--------UI---------


    private void DescribeToggle(bool x)
    {

        promptUI.interaction_Info_UI.SetActive(x);
    }
}
