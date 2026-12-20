using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]

public class DialogueMngt : MonoBehaviour // set active dialogue panel, set text, set name and avatar of npc
{
    public static DialogueMngt DiaInstance { get; private set; }
    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText;
    public Image nextButton;

    // Anyone can read it, only DialogueMngt can change it (through SetInDialogue).
    public bool isInDialogue { get; private set; }
    public event Action<bool> OnDialogueChanged;

    [Header("Portrait")]
    [SerializeField] GameObject[] soulPortraits;
    [SerializeField] GameObject playerPortrait;
    [SerializeField] Camera soulPortraitCam;
    [SerializeField] Camera playerPortraitCam;

    [Header("Player (Lam) voice")]
    [SerializeField] private SoundData lamTypingSound;
    [SerializeField] private float lamPitch = 1f;

    // Own AudioSource so the typing sound can loop and be stopped.
    private AudioSource typingSource;

    private void Awake()
    {
        DiaInstance = this; // each scene has its own dialogue UI, the newest one wins
        typingSource = GetComponent<AudioSource>();
        showNext(false);
        HidePortrait();
    }

    private void Start()
    {
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.OnPauseChanged += HandlePause;
    }

    private void OnDestroy()
    {
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.OnPauseChanged -= HandlePause;
        if (DiaInstance == this) DiaInstance = null;
    }

    private void HandlePause(bool paused)
    {
        if (paused) typingSource.Pause();
        else typingSource.UnPause();
    }

    public void ShowDialogue(bool show)
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(show);
        SetInDialogue(show);
        if (!show) HidePortrait();
    }

    private void SetInDialogue(bool value)
    {
        if (isInDialogue == value) return;
        isInDialogue = value;
        OnDialogueChanged?.Invoke(value);
    }

    public void SetNPCInfo(string name)
    {
        if (nameText != null) nameText.text = name;
    }

    public void SetLamInfo(string name)
    {
        if (nameText != null) nameText.text = name;
    }

    public void SetText(string text)
    {
        if (dialogueText != null) dialogueText.text = text;
    }

    public void showNext(bool act)
    {
        if (nextButton != null) nextButton.gameObject.SetActive(act);
    }

    public void ShowPortrait(int soulIndex)
    {
        if (soulPortraits != null)
        {
            for (int i = 0; i < soulPortraits.Length; i++)
            {
                if (soulPortraits[i] != null) soulPortraits[i].SetActive(i == soulIndex);
            }
        }
        if (playerPortrait != null) playerPortrait.SetActive(true);
        if (soulPortraitCam != null) soulPortraitCam.enabled = true;
        if (playerPortraitCam != null) playerPortraitCam.enabled = true;
    }

    private void HidePortrait()
    {
        if (soulPortraits != null)
        {
            foreach (GameObject model in soulPortraits)
            {
                if (model != null) model.SetActive(false);
            }
        }
        if (playerPortrait != null) playerPortrait.SetActive(false);
        if (soulPortraitCam != null) soulPortraitCam.enabled = false;
        if (playerPortraitCam != null) playerPortraitCam.enabled = false;
    }

    public void StartTyping(SoundData sound, float pitch, bool randomStart = false)
    {
        if (sound == null || sound.Clip == null) return;
        if (typingSource.isPlaying && typingSource.clip == sound.Clip && Mathf.Approximately(typingSource.pitch, pitch)) return;

        typingSource.clip = sound.Clip;
        typingSource.volume = sound.Volume;
        typingSource.pitch = pitch;
        typingSource.loop = true;
        typingSource.outputAudioMixerGroup = SoundMngt.GetMixerGroup(sound.Category);
        typingSource.time = randomStart ? UnityEngine.Random.Range(0f, sound.Clip.length) : 0f;
        typingSource.Play();
    }

    // Same as StartTyping, but always uses Lam's voice.
    public void StartLamTyping()
    {
        StartTyping(lamTypingSound, lamPitch);
    }

    public void StopTyping()
    {
        typingSource.Stop();
    }
}