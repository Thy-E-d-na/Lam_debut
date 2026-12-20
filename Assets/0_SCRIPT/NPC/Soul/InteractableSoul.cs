using System.Collections;
using UnityEngine;

public class InteractableSoul : MonoBehaviour, I_Interactable
{
    public bool CanInteract => !CoreMngt.CoreInstance.TalkedToday && CoreMngt.CoreInstance.Interactions < dialogues.Length;
    public void Interact()
    {
        Talk();
    }

    [SerializeField] private DialogueData[] dialogues;
    private DialogueData dialogueData;

    private int dialogueIndex, LamLineIndex;
    private bool isTyping;
    private bool isLamSpeaking; // true while the current line is Lam's
    private basicMovement movement;

    private void Start()
    {
        movement = FindAnyObjectByType<basicMovement>();
    }

    public void Talk() // E while talking = next line, otherwise start the dialogue
    {
        if (DialogueMngt.DiaInstance.isInDialogue) NextLine();
        else StartDialogue();
    }

    void StartDialogue()
    {
        dialogueData = dialogues[CoreMngt.CoreInstance.Interactions];
        if (movement != null) movement.SetState(PlayerState.Talking);
        DialogueMngt.DiaInstance.ShowDialogue(true); // also turns isInDialogue on
        DialogueMngt.DiaInstance.ShowPortrait(CoreMngt.CoreInstance.Interactions);
        dialogueIndex = 0;
        LamLineIndex = 0;
        isLamSpeaking = false; // the first line is always the NPC
        DialogueMngt.DiaInstance.SetNPCInfo(dialogueData.npcName);

        StartCoroutine(TypeLine());
    }

    void NextLine()
    {
        var x = dialogueIndex;
        if (isTyping)
        {
            // Skip typing: show the whole line now
            StopAllCoroutines();
            StopTypingIfSpeakerChanges(); // CHANGED: was StopTyping()
            DialogueMngt.DiaInstance.SetText(dialogueData.lines[dialogueIndex]);
            isTyping = false;
        }
        else if (++dialogueIndex < dialogueData.lines.Length)
        {
            if (x < dialogueData.autoNext.Length && !dialogueData.autoNext[x]) DialogueMngt.DiaInstance.SetText("");

            if (LamLineIndex < dialogueData.LamResponses.Length && dialogueIndex == dialogueData.LamResponses[LamLineIndex])
            {
                DialogueMngt.DiaInstance.SetLamInfo("Neither Husk");
                LamLineIndex++;
                isLamSpeaking = true;  // this line is Lam's
            }
            else
            {
                DialogueMngt.DiaInstance.SetNPCInfo(dialogueData.npcName);
                isLamSpeaking = false; // this line is the NPC's
            }
            StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();
        }
    }
    // Is the line after the current one spoken by Lam?
    private bool NextLineIsLam()
    {
        return LamLineIndex < dialogueData.LamResponses.Length
            && dialogueIndex + 1 == dialogueData.LamResponses[LamLineIndex];
    }

    // Stop the typing sound unless the next line is spoken by the same person.
    private void StopTypingIfSpeakerChanges()
    {
        bool hasNextLine = dialogueIndex + 1 < dialogueData.lines.Length;
        bool sameSpeaker = hasNextLine && NextLineIsLam() == isLamSpeaking;
        if (!sameSpeaker) DialogueMngt.DiaInstance.StopTyping();
    }

    IEnumerator TypeLine() // type the line letter by letter
    {
        isTyping = true;
        DialogueMngt.DiaInstance.showNext(false);

        // Use the voice of whoever speaks this line.
        if (isLamSpeaking) DialogueMngt.DiaInstance.StartLamTyping();
        else DialogueMngt.DiaInstance.StartTyping(dialogueData.typingSound, dialogueData.voicePitch,true);

        foreach (char letter in dialogueData.lines[dialogueIndex])
        {
            DialogueMngt.DiaInstance.SetText(DialogueMngt.DiaInstance.dialogueText.text + letter);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }
        StopTypingIfSpeakerChanges();
        isTyping = false;

        if (dialogueData.autoNext.Length > dialogueIndex && dialogueData.autoNext[dialogueIndex])
        {
            DialogueMngt.DiaInstance.showNext(false);
            yield return new WaitForSeconds(dialogueData.autoNextDelay);
            NextLine();
        }
        else
        {
            DialogueMngt.DiaInstance.showNext(true);
        }
    }

    void EndDialogue()
    {
        StopAllCoroutines();
        DialogueMngt.DiaInstance.StopTyping();
        DialogueMngt.DiaInstance.SetText("");
        DialogueMngt.DiaInstance.ShowDialogue(false); // also turns isInDialogue off and hides portraits
        // only interact once
        Destroy(GetComponent<SphereCollider>());
        if (movement != null) movement.SetState(PlayerState.Normal);
        CoreMngt.CoreInstance.InteractionCount();
    }
}