//using UnityEngine;
//using TMPro;
//using UnityEngine.UI;
//using System.Collections;
//using System.Collections.Generic;
//using System;
//public class NPC : MonoBehaviour, IInteractable
//{
//    public NPCDialogue dialogueData;
//    public GameObject dialoguePanel;
//    public TMP_Text dialogueText, nameText;
//    public Image portraitImage;

//    private int dialogueIndex;
//    private bool isTyping, isDialogueActive;

//    public bool CanInteract()
//    {//if dialogue isnt active, we can interact
//        return !isDialogueActive;
//    }

//    public void Interact()
//    {
//        if (dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive)) return;
//        if (isDialogueActive)
//        {
//            NextLine();
//        }
//        else
//        {
//            StartDialogue();
//        }
//    }
//    void StartDialogue()
//    {
//        isDialogueActive = true;
//        dialogueIndex = 0;

//        nameText.SetText(dialogueData.npcName);//adds name of npc
//        portraitImage.sprite = dialogueData.npcPortrait;//sets portrait image

//        dialoguePanel.SetActive(true);
//        PauseController.SetPause(true);//Pauses game whilst talking to npc

//        //typeline
//        StartCoroutine(TypeLine());

//    }
//    void NextLine()
//    {
//        if (isTyping)
//        {
//            //skip typing animation and show  the full line
//            StopAllCoroutines();
//            dialogueText.SetText(dialogueData.dialogueLines[dialogueIndex]);
//            isTyping = false;
//        }
//        else if (++dialogueIndex < dialogueData.dialogueLines.Length)//do we have another line to go to?
//        {
//            //if another line, type next line
//            StartCoroutine(TypeLine());
//        }
//        else
//        {
//            EndDialogue();
//            //no more lines to go to, end
//        }
//    }
//    IEnumerator TypeLine()
//    {
//        isTyping = true;
//        dialogueText.SetText("");//clears text

//        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
//        {
//            dialogueText.text += letter;
//            SoundEffectManager.PlayVoice(dialogueData.voiceSound, dialogueData.voicePitch);
//            yield return new WaitForSeconds(dialogueData.typingSpeed);
//        }
//        isTyping = false;
//        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
//        {
//            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
//            //display next line
//            NextLine();
//        }
//    }

//    public void EndDialogue()
//    {
//        StopAllCoroutines();
//        isDialogueActive = false;
//        dialogueText.SetText("");//clears text
//        dialoguePanel.SetActive(false);//hides dialogue panel
//        PauseController.SetPause(false);//unpauses game

//    }
//}
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;

public class NPC : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData;
    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText;
    public Image portraitImage;

    public GameObject choicePanel; // UI panel to show choices
    public Button choicePrefab; // Button prefab for each choice
    public Transform choiceContainer; // Parent object to hold choice buttons

    private int dialogueIndex;
    private bool isTyping, isDialogueActive;

    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if (dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive)) return;
        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        isDialogueActive = true;
        dialogueIndex = 0;

        nameText.SetText(dialogueData.npcName);
        portraitImage.sprite = dialogueData.npcPortrait;

        dialoguePanel.SetActive(true);
        PauseController.SetPause(true);

        StartCoroutine(TypeLine());
    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.SetText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }
        else if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            StartCoroutine(TypeLine());
        }
        else
        {
            if (dialogueData.choices.Length > 0)
            {
                ShowChoices();
            }
            else
            {
                EndDialogue();
            }
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.SetText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueText.text += letter;
            SoundEffectManager.PlayVoice(dialogueData.voiceSound, dialogueData.voicePitch);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    void ShowChoices()
    {
        choicePanel.SetActive(true);

        // Clear previous choices
        foreach (Transform child in choiceContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var choice in dialogueData.choices)
        {
            Button newChoice = Instantiate(choicePrefab, choiceContainer);
            newChoice.GetComponentInChildren<TMP_Text>().text = choice.choiceText;
            newChoice.onClick.AddListener(() => SelectChoice(choice));
        }
    }

    void SelectChoice(NPCDialogue.DialogueChoice choice)
    {
        dialogueData = choice.nextDialogue;
        choicePanel.SetActive(false);
        StartDialogue();
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueText.SetText("");
        dialoguePanel.SetActive(false);
        choicePanel.SetActive(false);
        PauseController.SetPause(false);
    }
}
