using System;
using UnityEngine;

public class CutsceneDialogue : MonoBehaviour
{
    public bool IsRunning { get; private set; }

    private DialogueData data;
    private Action onDone;
    private int lineIndex;

    private string prefix;        // text kept from the previous auto-next line
    private string line;          // the line being typed
    private int shown;            // letters of 'line' already shown
    private float letterTimer;
    private bool typing;
    private float autoNextTimer;  // > 0 while waiting to auto-advance

    public void Run(DialogueData dialogueData, Action done)
    {
        data = dialogueData;
        onDone = done;
        lineIndex = 0;
        prefix = "";
        IsRunning = true;

        DialogueMngt.DiaInstance.ShowDialogue(true);
        DialogueMngt.DiaInstance.SetNPCInfo(data.npcName);
        DialogueMngt.DiaInstance.StartTyping(data.typingSound, data.voicePitch, true);
        BeginLine();
    }

    private void BeginLine()
    {
        line = data.lines[lineIndex];
        shown = 0;
        letterTimer = 0f;
        autoNextTimer = 0f;
        typing = true;
        DialogueMngt.DiaInstance.showNext(false);
        DialogueMngt.DiaInstance.SetText(prefix);
    }

    private void Update()
    {
        if (!IsRunning) return;

        if (typing)
        {
            if (AdvancePressed())
            {
                shown = line.Length; // skip typing: show the whole line
            }
            else
            {
                letterTimer += Time.deltaTime;
                while (letterTimer >= data.typingSpeed && shown < line.Length)
                {
                    letterTimer -= data.typingSpeed;
                    shown++;
                }
            }
            DialogueMngt.DiaInstance.SetText(prefix + line.Substring(0, shown));
            if (shown >= line.Length) FinishLine();
            return;
        }

        if (autoNextTimer > 0f)
        {
            autoNextTimer -= Time.deltaTime;
            if (autoNextTimer <= 0f) NextLine();
            return;
        }

        if (AdvancePressed()) NextLine();
    }

    private void FinishLine()
    {
        typing = false;
        bool auto = lineIndex < data.autoNext.Length && data.autoNext[lineIndex];
        if (auto)
        {
            autoNextTimer = Mathf.Max(0.01f, data.autoNextDelay);
            DialogueMngt.DiaInstance.showNext(false);
        }
        else
        {
            DialogueMngt.DiaInstance.showNext(true);
        }
    }

    private void NextLine()
    {
        bool keepText = lineIndex < data.autoNext.Length && data.autoNext[lineIndex];
        prefix = keepText ? prefix + line : "";
        lineIndex++;
        if (lineIndex < data.lines.Length) BeginLine();
        else End();
    }

    private void End()
    {
        IsRunning = false;
        DialogueMngt.DiaInstance.StopTyping();
        DialogueMngt.DiaInstance.SetText("");
        DialogueMngt.DiaInstance.ShowDialogue(false);
        onDone?.Invoke();
    }

    private bool AdvancePressed()
    {
        return Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)
            || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
            || Input.GetMouseButtonDown(0);
    }
}
