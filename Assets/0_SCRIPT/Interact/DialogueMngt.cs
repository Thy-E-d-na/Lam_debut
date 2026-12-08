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
        typingSource = GetComponent<AudioSource>();
        if (DiaInstance == null)
        {
            DiaInstance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        nextButton.gameObject.SetActive(false);
        HidePortrait();
    }
    private void Start()
    {
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.OnPauseChanged += HandlePause;
    }
    private void OnDestroy()
    {
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.OnPauseChanged -= HandlePause;
    }
    private void HandlePause(bool paused)
    {
        if (paused) typingSource.Pause();
        else typingSource.UnPause();
    }
    public void ShowDialogue(bool show)
    {
        dialoguePanel.SetActive(show);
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
        nameText.text = name;
    }

    public void SetLamInfo(string name)
    {
        nameText.text = name;
    }

    public void SetText(string text)
    {
        dialogueText.text = text;
    }

    public void showNext(bool act)
    {
        nextButton.gameObject.SetActive(act);
    }

    public void ShowPortrait(int soulIndex)
    {
        for (int i = 0; i < soulPortraits.Length; i++)
        {
            soulPortraits[i].SetActive(i == soulIndex);
        }
        playerPortrait.SetActive(true);
        soulPortraitCam.enabled = true;
        playerPortraitCam.enabled = true;
    }

    private void HidePortrait()
    {
        foreach (GameObject model in soulPortraits)
        {
            model.SetActive(false);
        }
        playerPortrait.SetActive(false);
        soulPortraitCam.enabled = false;
        playerPortraitCam.enabled = false;
    }

    public void StartTyping(SoundData sound, float pitch)
    {
        if (sound == null || sound.Clip == null) return;
        if (typingSource.isPlaying && typingSource.clip == sound.Clip && Mathf.Approximately(typingSource.pitch, pitch)) return;

        typingSource.clip = sound.Clip;
        typingSource.volume = sound.Volume;
        typingSource.pitch = pitch;
        typingSource.loop = true;
        typingSource.outputAudioMixerGroup = SoundMngt.GetMixerGroup(sound.Category);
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





