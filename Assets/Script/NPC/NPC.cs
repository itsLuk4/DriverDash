using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class NPC : MonoBehaviour
{
    [Header("Components: Animation")]
    [SerializeField] Animator animatorRaccoon;
    [SerializeField] Animator animatorFrog;
    [SerializeField] Animator animatorPenguin;

    [Header("Components: Dialogue")]
    [SerializeField] Dialogue dialogue;

    [Header("Settings: Variables")]
    private bool hasReceivedPackage;
    public PackageType wantedItem;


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
        if (wantedItem != playerPackage.carriedItem)
        {
            return;
        }

        var itemSFX = playerPackage.GetComponent<ItemSFX>();
        hasReceivedPackage = true;
        AudioSource.PlayClipAtPoint(itemSFX.winChallenge, transform.position);
        if (wantedItem == PackageType.Pizza) // frog
        {
            animatorFrog.SetBool("hasPackage", true);

            // ---- dialog difference ----
            if (playerPackage.pizzaHealth < 30)
            {
                dialogue.StartCustomDialogue("This pizza looks really in bad shape. \nThanks... I guess.");
            }
            else if (playerPackage.pizzaHealth < 60)
            {
                dialogue.StartCustomDialogue("It looks...edible.\nThanks");
            }
            else
            {
                dialogue.StartCustomDialogue("What a great looking pizza!");
            }
        }
        else if (wantedItem == PackageType.Burger) // raccoon
        {
            animatorRaccoon.SetBool("hasPackage", true);

            // ---- dialog difference ----
            if (playerPackage.burgerHit == 1)
            {
                dialogue.StartCustomDialogue("This burger doesn't seem right...\nTry to bring it whole next time?");
            }
            else if (playerPackage.burgerHit <= 3)
            {
                dialogue.StartCustomDialogue("A bit damaged, but it still looks delicious! Thanks!");
            }
            else
            {
                dialogue.StartCustomDialogue("Awesome looking burger! Thank you!");
            }
            
        }
        else if (wantedItem == PackageType.IceCream) // penguin
        {
            animatorPenguin.SetBool("hasPackage", true);

            if (playerPackage.icecreamCold > -35)
            {
                dialogue.StartCustomDialogue("Amm... Bro. This looks more like a poridge ice-cream.\n" +
                    "Not your best moment.");
            }
            else if (playerPackage.icecreamCold > -60)
            {
                dialogue.StartCustomDialogue("Is it just me or is this ice-cream a bit droopy?");
            }
            else
            {
                dialogue.StartCustomDialogue("Now thats, what I'm talking about! Delicious!");
            }
        }

        StartCoroutine(playerPackage.HideChallenge());
        Debug.Log("Package delivered to NPC");
        playerPackage.ResetPackage();
    }
    
}
