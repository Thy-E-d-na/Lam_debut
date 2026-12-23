using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PortalMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button[] buttons; 
    [SerializeField] private SoundData teleportSound;

    private Action chosenCallback;
    private PlayerTeleporter teleporter;
    private Portal[] current;
    private int count;

    public bool IsOpen => panel.activeSelf;

    private void Start()
    {
        teleporter = FindAnyObjectByType<PlayerTeleporter>();
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            buttons[i].onClick.AddListener(() => Choose(index));
        }
        SetVisible(false);
    }

    private void Update()
    {
        if (!IsOpen) return;
        if (Input.GetKeyDown(KeyCode.Backspace)) { Close(); return; }

        var selected = EventSystem.current.currentSelectedGameObject;
        if (count > 0 && (selected == null || !selected.activeInHierarchy))
            EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
    }

    public void Open(Portal[] list, Action onChosen = null)
    {
        current = list;
        chosenCallback = onChosen;
        count = Mathf.Min(list.Length, buttons.Length);
        if (list.Length > buttons.Length) Debug.LogWarning("PortalMenuUI: not enough buttons");

        for (int i = 0; i < buttons.Length; i++)
        {
            bool used = i < count;
            buttons[i].gameObject.SetActive(used);
            if (used) buttons[i].GetComponentInChildren<TMP_Text>().text = list[i].PortalName;
        }
        LinkNavigation();

        SetVisible(true);
        if (count > 0) EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
    }

    private void LinkNavigation()
    {
        for (int i = 0; i < count; i++)
        {
            var nav = new Navigation { mode = Navigation.Mode.Explicit };
            nav.selectOnUp = buttons[(i - 1 + count) % count];
            nav.selectOnDown = buttons[(i + 1) % count];
            buttons[i].navigation = nav;
        }
    }

    private void Choose(int index)
    {
        if (current == null || index >= count) return;
        Portal dest = current[index];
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