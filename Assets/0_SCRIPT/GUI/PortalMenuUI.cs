using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PortalMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform container;
    [SerializeField] private Button buttonPrefab;
    private PlayerTeleporter teleporter;
    private bool isOpen;
    public bool IsOpen => panel.activeSelf;
    private void Start()
    {
        teleporter = FindAnyObjectByType<PlayerTeleporter>();
        SetVisible(false);
    }

    private void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.Backspace)) Close();
    }

    public void Open(Portal[] destinations)
    {
        Debug.Log($"Open: {destinations.Length} destinations | container: {container.name}");
        foreach (Transform child in container) Destroy(child.gameObject);

        foreach (var dest in destinations)
        {
            Button btn = Instantiate(buttonPrefab, container);
            btn.GetComponentInChildren<TMP_Text>().text = dest.PortalName;
            btn.onClick.AddListener(() => Choose(dest));
        }
        SetVisible(true);
    }

    private void Choose(Portal dest)
    {
        Close();
        teleporter.TeleportTo(dest.ArrivalPoint);
    }

    public void Close() => SetVisible(false);

    private void SetVisible(bool visible) => panel.SetActive(visible);
}
