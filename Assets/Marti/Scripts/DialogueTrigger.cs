using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private GameObject dialogueUI;
    [SerializeField] private TextMeshProUGUI speakerText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image speakerImage;
    [SerializeField] private string[] speakersNames; //El 0 que sea siempre Karl(el prota)
    [SerializeField] private Sprite[] speakersSprites;
    [SerializeField] private DialogueLine[] dialogueLines; //ID = 0, lo dice el prota. ID = 1, lo dice el NPC
    [SerializeField] private GameObject arrowImage;
    [SerializeField] private GameObject interactUI;
    private int dialogueStep;
    private bool inDialogue;
    private bool inTrigger;
    [SerializeField] private float charsPerSecond = 40f;
    private Coroutine typingCoroutine;
    private bool isTyping;
    [SerializeField] private float shortPause = 0.15f; // , ; :
    [SerializeField] private float longPause = 0.35f;  // . ! ?
    private PlayerController player;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Tamos dentro");
            interactUI.SetActive(true);
            inTrigger = true;
            player = other.GetComponent<PlayerController>();
            player.currentDialogue = this;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Tamos fuera");
            interactUI.SetActive(false);
            inTrigger = false;
            player.currentDialogue = null;
        }
    }

    //Lo llama el PlayerController cuando se pulsa el botón de interactuar
    public void Interact()
    {
        if (inTrigger)
        {
            if (!inDialogue)
            {
                StartDialogue();
            }
            else if (isTyping)
            {
                CompleteLine();
            }
            else
            {
                ContinueDialogue();
            }
        }
    }

    public void StartDialogue()
    {
        dialogueUI.SetActive(true);
        interactUI.SetActive(false);
        dialogueStep = 0;
        inDialogue = true;
        player.inDialogue = true;
        ShowDialogue();
    }

    public void ContinueDialogue()
    {
        dialogueStep += 1;
        if(dialogueStep >= dialogueLines.Length)
        {
            dialogueStep = 0;
            inDialogue = false;
            player.inDialogue = false;
            arrowImage.SetActive(false);
            dialogueUI.SetActive(false);
            interactUI.SetActive(true);
        }
        else
        {
            ShowDialogue();
        }
    }

    private void ShowDialogue()
    {
        speakerText.text = speakersNames[dialogueLines[dialogueStep].speakerID];
        dialogueText.text = dialogueLines[dialogueStep].text;
        speakerImage.sprite = speakersSprites[dialogueLines[dialogueStep].speakerID]; 
        arrowImage.SetActive(false);

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeLine());
    }

    private IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();

        TMP_TextInfo info = dialogueText.textInfo;
        int total = info.characterCount;
        float delay = 1f / charsPerSecond;

        for (int i = 0; i < total; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;

            float wait = delay;
            if (i < total - 1)
            {
                char current = info.characterInfo[i].character;
                char next = info.characterInfo[i + 1].character;
                if (!IsPunctuation(next)) wait += PauseFor(current);
            }

            yield return new WaitForSecondsRealtime(wait);
        }

        arrowImage.SetActive(true);
        isTyping = false;
    }

    private void CompleteLine()
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        dialogueText.maxVisibleCharacters = int.MaxValue;
        arrowImage.SetActive(true);
        isTyping = false;
    }

    private float PauseFor(char c)
    {
        switch (c)
        {
            case '.':
            case '!':
            case '?':
                return longPause;
            case ',':
            case ';':
            case ':':
                return shortPause;
            default:
                return 0f;
        }
    }

    private bool IsPunctuation(char c)
    {
        return PauseFor(c) > 0f;
    }
}
