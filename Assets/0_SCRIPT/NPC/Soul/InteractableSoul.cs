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
    private basicMovement movement;

    private void Start()
    {
        movement = FindAnyObjectByType<basicMovement>();
    }

    public void Talk() // trigger Dialogue chain, if pressed E multiple times while talking, it won't reset the dialogue chain
    {
        if (DialogueMngt.DiaInstance.isInDialogue) NextLine();
        else StartDialogue();
    }
    void StartDialogue()
    {
        dialogueData = dialogues[CoreMngt.CoreInstance.Interactions];
        if (movement != null) movement.SetState(PlayerState.Talking);
        DialogueMngt.DiaInstance.isInDialogue = true;
        dialogueIndex = 0;
        LamLineIndex = 0;
        DialogueMngt.DiaInstance.SetNPCInfo(dialogueData.npcName, dialogueData.soulAvt);
        DialogueMngt.DiaInstance.ShowDialogue(true);

        StartCoroutine(TypeLine()); //first line so go str8 to typeLine
    }


    void NextLine()
    {
        var x = dialogueIndex;
        if (isTyping)
        {
            StopAllCoroutines();
            DialogueMngt.DiaInstance.SetText(dialogueData.lines[dialogueIndex]);
            isTyping = false;
        }
        else if (++dialogueIndex < dialogueData.lines.Length) //check if next line is not out of Dialogue length, then typeLine, else end dialogue
        {
            if (x < dialogueData.autoNext.Length && !dialogueData.autoNext[x]) DialogueMngt.DiaInstance.SetText("");
            if(LamLineIndex < dialogueData.LamResponses.Length && dialogueIndex == dialogueData.LamResponses[LamLineIndex])
            {
                DialogueMngt.DiaInstance.SetLamInfo("Lam", dialogueData.LamAvt);
                LamLineIndex++;

            }

            else
            {
                DialogueMngt.DiaInstance.SetNPCInfo(dialogueData.npcName, dialogueData.soulAvt);
            }
            StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();
        }
    }

    IEnumerator TypeLine() //what happen in 1 line, run 1 by 1 letter, if player press E while typing, it will skip to the end of the line
    {
        isTyping = true;
        //hide next button while typing
        DialogueMngt.DiaInstance.showNext(false);

        //clear past line

        foreach (char letter in dialogueData.lines[dialogueIndex]) //type letter by letter
        {
            DialogueMngt.DiaInstance.SetText(DialogueMngt.DiaInstance.dialogueText.text + letter);
            //SoundMngt.PlayVoice();
            yield return new WaitForSeconds(dialogueData.typingSpeed); //typing speed
        }
        isTyping = false; //typing finish, can move to next line

        //check if autoNext else need press E to move to next line
        if (dialogueData.autoNext.Length > dialogueIndex && dialogueData.autoNext[dialogueIndex])
        {
            DialogueMngt.DiaInstance.showNext(false); //hide next button if autoNext, show if not autoNext
            yield return new WaitForSeconds(dialogueData.autoNextDelay); //wait for a moment before next line
            NextLine();
        }
        else
        {
            DialogueMngt.DiaInstance.showNext(true); //show next button if not autoNext
        }
    }


    void EndDialogue()
    {
        StopAllCoroutines();
        DialogueMngt.DiaInstance.isInDialogue = false;
        DialogueMngt.DiaInstance.SetText("");
        DialogueMngt.DiaInstance.ShowDialogue(false);
        //only interact once
        Destroy(GetComponent<SphereCollider>());
        if (movement != null) movement.SetState(PlayerState.Normal);
        CoreMngt.CoreInstance.InteractionCount();
    }

    
}

