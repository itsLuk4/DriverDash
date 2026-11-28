using JetBrains.Annotations;
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [Header("Components")]
    TopDownCarController topDownCarController;
    Dialogue dialogue;
    [SerializeField] internal GameObject dialogueBox;


    void Awake()
    {
        topDownCarController = GetComponent<TopDownCarController>();
    }
    private void Start()
    {
        topDownCarController.enabled = false;
        dialogueBox.SetActive(true);

    }

    void Update()
    {
        Vector2 inputVector = Vector2.zero;

        if (Keyboard.current.eKey.isPressed)
        {
            topDownCarController.enabled = true;
            dialogueBox.SetActive(false);
        }

        // ---- Vertical axis ----
        if (Keyboard.current.wKey.isPressed)
        {
            inputVector.y = 1f;

        }
        if (Keyboard.current.sKey.isPressed)
        {
            inputVector.y = -1f;
        }

        // ---- Horizontal axis ----
        if (Keyboard.current.dKey.isPressed)
        {
            inputVector.x = 1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            inputVector.x = -1f;
        }

        if (inputVector.magnitude > 1f)
        {
            inputVector = inputVector.normalized;
        }

        topDownCarController.SetInputVector(inputVector);
    }
}
