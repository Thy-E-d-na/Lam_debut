using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueMngt : MonoBehaviour
{
    private Queue<string> sentences;
    [SerializeField] private GameObject diaBox;

    [SerializeField] private Image avts;
    [SerializeField] private TMP_Text dialogueText;

    public void StartDialogue(Dialogue dialogue)
    {
        avts.sprite = dialogue.avatar.sprite;
        sentences.Clear();
       diaBox.SetActive(true);
        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }
        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if(sentences.Count == 0)
        {
            EndDialogue();
            return;
        }
        string sentence = sentences.Dequeue();
        dialogueText.text = sentence;
    }

    private void EndDialogue()
    {
        diaBox.SetActive(false);
    }

    void Start()
    {
        sentences = new Queue<string>();
    }
}
