using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


// Selectable is the base class of every clickable UI element (Button, Toggle, Slider, Dropdown...).
// Requiring Selectable instead of Button lets this script work on both Buttons and Toggles.
// A GameObject can only have one Selectable, so requiring Button on a Toggle object fails.
[RequireComponent(typeof(Selectable))]


// IPointerEnterHandler is an interface (a contract): this class promises to have OnPointerEnter().
// Unity's EventSystem sees the contract and calls OnPointerEnter() whenever the mouse enters this UI element.
public class BtnSound : MonoBehaviour, IPointerEnterHandler
{
    [Header("Sound Effects")]
    [SerializeField] private SoundData hoverSound;
    [SerializeField] private SoundData clickSound;

    [Header("Settings")]
    [SerializeField] private bool playSound = true;
    private Selectable selectable;
    private void Awake()
    {
        selectable = GetComponent<Selectable>();
        if (selectable is Button btn) btn.onClick.AddListener(PlayClick);
    else if (selectable is Toggle toggle) toggle.onValueChanged.AddListener(OnToggleChanged);
    }
    private void PlayClick()
    {
        if (!playSound) return;
        SoundMngt.Play(clickSound);
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (playSound && hoverSound != null && selectable != null && selectable.interactable)
        {
            if (SoundMngt.SoundInstance != null)
            {
                SoundMngt.Play(hoverSound);

            }
        }
    }

    public void SetEnabled(bool enabled) => playSound = enabled;

    private void OnToggleChanged(bool isOn) => PlayClick();
}
