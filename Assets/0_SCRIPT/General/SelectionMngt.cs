using TMPro;
using UnityEngine;
using UnityEngine.UI;
 
public class SelectionMngt : MonoBehaviour
{
    public GameObject player;
    public GameObject interaction_Info_UI;
    public GameObject containerE;
    TMP_Text interaction_text;

    private void Start()
    {
        interaction_text = interaction_Info_UI.GetComponent<TMP_Text>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {

        //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        var dir = player.transform.forward - player.transform.position;
        Ray ray = new Ray(player.transform.position, dir);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            var selectionTransform = hit.transform;

            if (selectionTransform.GetComponent<InteractableObject>())
            {
                interaction_text.text = selectionTransform.GetComponent<InteractableObject>().GetDescription();
                interaction_Info_UI.SetActive(true);
            }
            else
            {
                interaction_Info_UI.SetActive(false);
            }
            var col = hit.collider;
            if(col.TryGetComponent(out InteractableSoul interact))
            {
                containerE.SetActive(true);
            }
            else
            {
                containerE.SetActive(false);
            }
        }
    }
}