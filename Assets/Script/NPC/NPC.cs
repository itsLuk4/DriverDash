using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class NPC : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] Animator animatorRaccoon;
    [SerializeField] Animator animatorFrog;
    [SerializeField] Dialogue dialogue;
    //[SerializeField] Dialogue dialoguePenguin;
    public PackageType wantedItem;

    [Header("Settings")]
    private bool hasReceivedPackage;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Package playerPackage = collision.GetComponentInParent<Package>();
        // ---------- Check if player (with Package component) collides with this NPC ----------
        if (playerPackage != null && playerPackage.hasPackage && !hasReceivedPackage)
        {
            DeliverPackage(playerPackage);
        }
    }

    private void DeliverPackage(Package playerPackage)
    {
        hasReceivedPackage = true;
        // needs to have more choices for three NPC's
        if (wantedItem == PackageType.Pizza) // frog
        {
            animatorFrog.SetBool("hasPackage", true);
        }
        else if (wantedItem == PackageType.Burger) // raccoon
        {
            hasReceivedPackage = true;
            animatorRaccoon.SetBool("hasPackage", true);
        }
        else if (wantedItem == PackageType.IceCream) // penguin
        {
            hasReceivedPackage = true;
            // animatorRaccoon.SetBool("hasPackage", true);
        }
        dialogue.StartCustomDialogue($"Thank you for the {wantedItem}!");
        Debug.Log("Package delivered to NPC");

        playerPackage.hasPackage = false;
    }
    
}
