using UnityEngine;

// this is needed
using TMPro;
using UnityEngine.InputSystem;
using System;
// this is used for couritines
using System.Collections;

public class Dialogue : MonoBehaviour
{
    [Header("Game Objects")]
    [SerializeField] private GameObject InteractPrompt;
    [SerializeField] public GameObject DialogueBox;
    [SerializeField] private GameObject NextLinePrompt;

    [Header("TMP")]
    [SerializeField] private TMP_Text DialogueText;

    [Header("Variables")]
    [SerializeField] private string[] DialogueLines;
    [SerializeField] private float TypeSpeed = 0.0f;

    // Reference to player's car controller (to freeze movement)
    private Driver driver;

    // this will keep track which line we are currently at
    private int lineIndex = 0;
    // when the player is interacting
    private bool isInteracting = false;
    // when the player can interact
    private bool canInteract = false;

    
    private void Update()                       
    {
        if (canInteract && !isInteracting && Keyboard.current.eKey.isPressed)
        {
            StartDialogue();
        }

        if (isInteracting && NextLinePrompt.activeInHierarchy && Keyboard.current.spaceKey.isPressed)
        {
            NextLine();
        }
    }

    private void CanInteract(bool value)
    {
        canInteract = value;
        InteractPrompt.SetActive(value);
    }

    private IEnumerator WriteLine()
    {
        // this loop goes through each character in dialogue line and repeats (classic typing effect)
        foreach (char c in DialogueLines[lineIndex])
        {
            DialogueText.text += c;
            yield return new WaitForSeconds(TypeSpeed);
        }

        NextLinePrompt.SetActive(true);
    }

    private void NextLine()
    {
        // when the final dialogue is reach, it closes
        if (lineIndex < DialogueLines.Length - 1)
        {
            DialogueText.text = "";
            NextLinePrompt.SetActive(false);

            lineIndex++;
            StartCoroutine(WriteLine());
        }
        else
        {
            DialogueBox.SetActive(false);
            NextLinePrompt.SetActive(false);

            // unfreeze player movement
            FreezePlayer(false);

            isInteracting = false;
            canInteract = true;
        }
        
    }

    private void StartDialogue()
    {
        CanInteract(false);
        isInteracting = true;

        FreezePlayer(true);

        DialogueText.text = "";
        NextLinePrompt.SetActive(false);
        DialogueBox.SetActive(true);

        lineIndex = 0;
        StartCoroutine(WriteLine());
    }

    public void StartCustomDialogue(string customText)
    {
        CanInteract(false);
        isInteracting = true;
        FreezePlayer(true);
        DialogueText.text = "";
        NextLinePrompt.SetActive(false);
        DialogueBox.SetActive(true);

        lineIndex = 0;

        // temp stores custom text
        DialogueLines = new string[] { customText };
        StartCoroutine(WriteLine());
    }

    public void FreezePlayer(bool freeze)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        driver = player.GetComponent<Driver>();
        driver.enabled = !freeze;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player") && !isInteracting)
        {
            CanInteract(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CanInteract(false);
        }
    }
}
