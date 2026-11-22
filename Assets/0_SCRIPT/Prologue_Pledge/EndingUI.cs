using TMPro;
using UnityEngine;

public class EndingUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField, TextArea] private string trueEndText;
    [SerializeField, TextArea] private string badEndText;
    [SerializeField, TextArea] private string gameOverText;
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        var gm = GameMngt.gmInstance;
        Debug.Log($"EndingUI | gm null: {gm == null} | pending: {(gm != null ? gm.PendingEnding.ToString() : "-")}");
        if (gm == null || !gm.PendingEnding.HasValue)
        {
            panel.SetActive(false);
            return;
        }
        else
        {
            Show(gm.PendingEnding.Value);
        }
    }
    private void Show(EndingType type)
    {
        switch(type)
        {
            case EndingType.TrueEnding: titleText.text = "True End"; bodyText.text = trueEndText;  break;
            case EndingType.BadEnding: titleText.text = "Bad End"; bodyText.text = badEndText;  break;
            default: titleText.text = "Game Over"; bodyText.text = "Reason: \n" + type.ToString(); break;
        }
        panel.SetActive(true);
    }
    public void OnCloseClicked()
    {
        panel.SetActive(false);
        GameMngt.gmInstance.ClearPendingEnding();
    }
}
