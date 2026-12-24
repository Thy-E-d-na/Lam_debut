using UnityEngine;
using UnityEngine.UI;

// Two toggles (Full screen / Window): pressing one picks that screen mode
public class ScreenModeToggles : MonoBehaviour
{
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Toggle windowToggle;
    [SerializeField] private int windowWidth = 1280;
    [SerializeField] private int windowHeight = 720;

    private void Awake()
    {
        // Pressing a toggle always picks its mode, even if it was already ticked
        fullscreenToggle.onValueChanged.AddListener(_ => Pick(true));
        windowToggle.onValueChanged.AddListener(_ => Pick(false));
    }

    private void OnEnable()
    {
        Show(Screen.fullScreen);
    }

    private void OnDestroy()
    {
        fullscreenToggle.onValueChanged.RemoveAllListeners();
        windowToggle.onValueChanged.RemoveAllListeners();
    }

    private void Pick(bool fullscreen)
    {
        if (fullscreen != Screen.fullScreen) Apply(fullscreen);
        Show(fullscreen);
    }

    // Tick only the chosen toggle, without firing the listeners again
    private void Show(bool fullscreen)
    {
        fullscreenToggle.SetIsOnWithoutNotify(fullscreen);
        windowToggle.SetIsOnWithoutNotify(!fullscreen);
    }

    private void Apply(bool fullscreen)
    {
        if (fullscreen)
        {
            // Borderless fullscreen at the monitor's resolution
            Resolution r = Screen.currentResolution;
            Screen.SetResolution(r.width, r.height, FullScreenMode.FullScreenWindow);
        }
        else
        {
            // A smaller window, so the switch is actually visible
            Screen.SetResolution(windowWidth, windowHeight, FullScreenMode.Windowed);
        }
    }
}