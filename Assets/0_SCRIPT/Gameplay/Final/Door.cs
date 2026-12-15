using UnityEngine;

public class Door : InteractableObject, I_Interactable
{
    [SerializeField] private string revealedDescription;
    [SerializeField] private Transform destination;
    [SerializeField] private GameObject fakeDoorModel;
    [SerializeField] private GameObject realDoorModel;

    [Header("Fake door blink")]
    [SerializeField] private float blinkDuration = 2f;
    [SerializeField] private float blinkSpeed = 4f;
    [SerializeField] private float minAlpha = 0.1f;
    [SerializeField] private SoundData vanishSound;
    [SerializeField] private SoundData openSound;
    private PlayerTeleporter teleporter;
    private bool revealed;
    private bool blinking;
    private Renderer[] fakeRenderers;

    public bool CanInteract => !blinking;

    private void Start()
    {
        teleporter = FindAnyObjectByType<PlayerTeleporter>();
        if (realDoorModel != null) realDoorModel.SetActive(false);
        if (fakeDoorModel != null) fakeRenderers = fakeDoorModel.GetComponentsInChildren<Renderer>();
    }

    private void Update()
    {
        if (!blinking) return;
        float alpha = Mathf.Lerp(minAlpha, 1f, Mathf.PingPong(Time.time * blinkSpeed, 1f));
        SetFakeAlpha(alpha);
    }

    public override string GetDescription()
    {
        return revealed ? revealedDescription : base.GetDescription();
    }

    public void Interact()
    {
        if (blinking) return;

        if (!revealed)
        {
            blinking = true;
            if (vanishSound != null) SoundMngt.Play(vanishSound);
            Invoke(nameof(FinishReveal), blinkDuration);
            return;
        }

        if (openSound != null) SoundMngt.Play(openSound); // NEW: real door opens
        teleporter.TeleportTo(destination);
    }

    private void FinishReveal()
    {
        blinking = false;
        revealed = true;
        if (fakeDoorModel != null) fakeDoorModel.SetActive(false);
        if (realDoorModel != null) realDoorModel.SetActive(true);
    }

    private void SetFakeAlpha(float alpha)
    {
        if (fakeRenderers == null) return;
        foreach (Renderer r in fakeRenderers)
        {
            Color c = r.material.color;
            c.a = alpha;
            r.material.color = c;
        }
    }

    private void OnDestroy()
    {
        CancelInvoke();
    }
}
