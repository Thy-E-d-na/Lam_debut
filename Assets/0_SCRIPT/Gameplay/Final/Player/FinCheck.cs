using TMPro;
using UnityEngine;

public class FinCheck : MonoBehaviour
{
    [SerializeField] private GameObject pnl;
    TMP_Text interaction_text;
    [SerializeField] private GameObject E_interact;
    private Vector3 targetDir;
    [SerializeField] private float _r = 5f;
    private void Start()
    {
        interaction_text = pnl.GetComponentInChildren<TMP_Text>(true);
    }
    private void Update()
    {
        if (GameMngt.gmInstance != null && GameMngt.gmInstance.IsInteractMenuOpen)
        {
            pnl.SetActive(false);
            E_interact.SetActive(false);
            return;
        }
        var obj = InteractCheckObj();
        if(obj != null)
        {
            pnl.SetActive(true);
            if(Input.GetKeyDown(KeyCode.E) && obj.TryGetComponent(out I_Interactable target) && target.CanInteract)
            {
                target.Interact();
            }
        }
        else
        {
            pnl.SetActive(false);
            E_interact.SetActive(false);
        }
        
    }
    public InteractableObject InteractCheckObj()
    {
        int mask = LayerMask.GetMask("Interactable");
        Collider[] arr = Physics.OverlapSphere(transform.position, _r, mask);
        foreach (Collider col in arr)
        {
            targetDir = col.bounds.center - transform.position;
            targetDir.y = 0;
            if (Vector3.Angle(transform.forward, targetDir) <= 60f && col.TryGetComponent(out InteractableObject interact))
            {
                interaction_text.text = interact.GetDescription();
                E_interact.SetActive(true);
                return interact;
            }
        }
        return null;
    }
}
