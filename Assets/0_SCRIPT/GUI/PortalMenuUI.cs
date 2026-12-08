using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.EventSystems;
public class PortalMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform container;
    [SerializeField] private Button buttonPrefab;
    [SerializeField] private SoundData teleportSound;

    private Action chosenCallback;
    private PlayerTeleporter teleporter;
    private Button firstButton;
    public bool IsOpen => panel.activeSelf;

    private void Start()
    {
        teleporter = FindAnyObjectByType<PlayerTeleporter>();
        SetVisible(false);
    }

    private void Update()
    {
        if (!IsOpen) return;
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            Close();
            return;
        }

        if (EventSystem.current.currentSelectedGameObject == null && firstButton != null)
            EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
    }

    public void Open(Portal[] list, Action onChosen = null)
    {
        chosenCallback = onChosen;
        firstButton = null;
        foreach (Transform child in container) Destroy(child.gameObject);

        foreach (Portal dest in list)
        {
            Button b = Instantiate(buttonPrefab, container);
            b.GetComponentInChildren<TMP_Text>().text = dest.PortalName;
            b.onClick.AddListener(() => Choose(dest));
            if (firstButton == null) firstButton = b;
        }

        SetVisible(true);
        EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
    }

    private void Choose(Portal dest)
    {
        Close();
        SoundMngt.Play(teleportSound);
        teleporter.TeleportTo(dest.ArrivalPoint);
        chosenCallback?.Invoke();
    }

    public void Close() => SetVisible(false);

    private void SetVisible(bool visible)
    {
        panel.SetActive(visible);
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.SetInteractMenuOpen(visible);
        if (!visible && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
}
