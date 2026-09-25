using System;
using TMPro;
using UnityEngine;

public class InteractCheck : MonoBehaviour //= class PlayerInteract 
{
    public GameObject interaction_Info_UI;
    public GameObject containerE;
    TMP_Text interaction_text;
    private Vector3 targetDir;
    [SerializeField] private float _r = 5f;
    [SerializeField] private float checkRange = 5f;
    private void Start()
    {       
        interaction_text = interaction_Info_UI.GetComponent<TMP_Text>();
    }

    void Update()
    {
        var soul = InteractCheckSoul();
        if(soul != null && Input.GetKeyDown(KeyCode.E)) soul.Interact();
        var obj = InteractCheckObj();

    }
    public InteractableObject InteractCheckObj()
    {
       
        int mask = LayerMask.GetMask("River");
        Collider[] arr = Physics.OverlapSphere(transform.position, checkRange,mask);
        foreach (Collider col in arr)
        {
            var _dir = col.transform.position - transform.position;
            if (Vector3.Angle(transform.forward, _dir) <= 45f && col.TryGetComponent(out InteractableObject i))
            {
                interaction_text.text = i.GetDescription();
                interaction_Info_UI.SetActive(true);
            }
            else
            {
                interaction_Info_UI.SetActive(false);
            }
        }
        return null;
    }
       
    public InteractableSoul InteractCheckSoul()
    {
        int mask = LayerMask.GetMask("CollectedSoul");
        Collider[] arr = Physics.OverlapSphere(transform.position, checkRange, mask);
        foreach (Collider col in arr)
        {
            targetDir = col.transform.position - transform.position;
            if (Vector3.Angle(transform.forward,targetDir) <= 45f && col.TryGetComponent(out InteractableSoul interact))
            {
                containerE.SetActive(true);
                return interact;               
            }
        }
        containerE.SetActive(false);  
        return null;
    }
}
