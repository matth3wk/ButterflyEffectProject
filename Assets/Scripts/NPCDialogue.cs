//using UnityEngine;
//[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "NPCDialogue")]
//public class NPCDialogue : ScriptableObject
//{
//    public string npcName;
//    public Sprite npcPortrait;
//    public string[] dialogueLines;
//    public bool[] autoProgressLines;
//    public float autoProgressDelay;
//    public float typingSpeed = 0.05f;
//    public AudioClip voiceSound;
//    public float voicePitch = 1f;
//}
using UnityEngine;

[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "NPCDialogue")]
public class NPCDialogue : ScriptableObject
{
    public string npcName;
    public Sprite npcPortrait;
    public string[] dialogueLines;
    public bool[] autoProgressLines;
    public float autoProgressDelay;
    public float typingSpeed = 0.05f;
    public AudioClip voiceSound;
    public float voicePitch = 1f;

    [System.Serializable]
    public class DialogueChoice
    {
        public string choiceText; // The text for the choice
        public NPCDialogue nextDialogue; // The dialogue that follows this choice
    }

    public DialogueChoice[] choices;
}
