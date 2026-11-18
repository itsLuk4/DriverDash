using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class Package : MonoBehaviour
{
    [Header("Package Settings")]
    internal bool hasPackage;
    public PackageType carriedItem;

    [Header("Float Settings")]
    [SerializeField] float delay = .5f;

    [Header("Challenges")]
    public GameObject challengeBox;
    [SerializeField] TextMeshProUGUI counter;
    int burgerHit = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ---- Only handles package pickup ----
        if (collision.CompareTag("Package") && !hasPackage)
        {
            Debug.Log("Picked up package");
            hasPackage = true;
            

            if (collision.TryGetComponent<FloatingEffect>(out FloatingEffect type))
            {
                carriedItem = type.itemType;
            }

            if (carriedItem == PackageType.Burger)
            {
                challengeBox.SetActive(true);
                counter.text = $"Burger Hits: ";

            }

            ItemSFX itemSFX = GetComponent<ItemSFX>();
            // ---- Play sound ----
            if (itemSFX != null && itemSFX.pickupCollectibleSound != null)
            {
                AudioSource.PlayClipAtPoint(itemSFX.pickupCollectibleSound, collision.transform.position);
            }

            // ---- trigger vanish animation on the ITEM's animator ----
            if (collision.TryGetComponent<Animator>(out var itemAnimator))
            {
                itemAnimator.SetBool("isDestroy", true);
            }

            // ---- Destroy the ITEM after animation delay ----
            Destroy(collision.gameObject, delay);
        }
    }

    // on collision counter for burger challenge
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasPackage && carriedItem == PackageType.Burger)
        {
            burgerHit ++;
            counter.text = $"Burger Hits: {burgerHit}";
        }
        // ---- after 3 hits challenge fails ----
        if (burgerHit >= 3)
        {
            // ---- getting component ----
            Dialogue dialogue = GetComponent<Dialogue>();
            ItemSFX itemSFX = GetComponent<ItemSFX>();

            // ---- losing challenge code ----
            carriedItem = PackageType.None;
            hasPackage = false;
            burgerHit = 0;
            counter.text = "Burger busted!";
            AudioSource.PlayClipAtPoint(itemSFX.loseChallenge, collision.transform.position);
            StartCoroutine(HideMessage());
        }
    }

    // ---- method vanishes challenge box ----
    public IEnumerator HideMessage()
    {
        yield return new WaitForSeconds(1.5f);
        challengeBox.SetActive(false);
    }

    // ---- Public method to manually reset package state ----
    public void ResetPackage()
    {
        hasPackage = false;
        carriedItem = PackageType.None;
        burgerHit = 0;
    }
}

