using UnityEngine;
using static UnityEditor.Rendering.MaterialUpgrader;
using System.Collections;

public class NPC : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] Animator animator;
    [SerializeField] Dialogue dialogue;

    [Header("Settings")]
    private bool hasReceivedPackage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ---------- Check if player (with Package component) collides with this NPC ----------
        Package playerPackage = collision.GetComponentInParent<Package>();
        if (playerPackage != null && playerPackage.hasPackage && !hasReceivedPackage)
        {
            dialogue.StartCustomeDialogue("Thank you for the pizza!");
            DeliverPackage(playerPackage);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Dialogue dialogue = GetComponentInChildren<Dialogue>();
        dialogue.DialogueBox.SetActive(false);
    }

    private void DeliverPackage(Package playerPackage)
    {
        Debug.Log("Package delivered to NPC");

        // ---------- Mark NPC as having received package ----------
        hasReceivedPackage = true;
        animator.SetBool("hasPackage", true);

        // ---------- Remove package from player ----------
        playerPackage.hasPackage = false;

    }
    
}
