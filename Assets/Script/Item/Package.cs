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

    [Header("Challenge settings")]
    public GameObject challengeBox;
    [SerializeField] internal TextMeshProUGUI counter;
    internal int burgerHit = 5;
    internal float pizzaHealth = 100;
    float pizzaDamagePerSecond = 15;
    internal float icecreamCold = -100;
    float icecreamDamagePerSecond = 7;

    [Header("Components")]
    TopDownCarController carController;
    Boosts boost;

    private void Awake()
    {
        carController = GetComponent<TopDownCarController>();
        boost = GetComponent<Boosts>();
    }

    private void FixedUpdate()
    {
        if (carriedItem == PackageType.Pizza && carController.IsTireScreeching
            (out float lateralVelocity, out bool isBraking))
        {
            pizzaHealth -= Time.deltaTime * pizzaDamagePerSecond;
            counter.text = $"Pizza health: {Mathf.RoundToInt(pizzaHealth)}%";
        }
        else if (carriedItem == PackageType.IceCream && boost.hasBoost)
        {
            icecreamCold += Time.deltaTime * icecreamDamagePerSecond;
            counter.text = $"Ice-cream temperature: {Mathf.RoundToInt(icecreamCold)}°C";
        }
    }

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
                Debug.Log($"Item: {carriedItem}.");
            }

            if (carriedItem == PackageType.Burger)
            {
                challengeBox.SetActive(true);
                counter.text = $"Burger Hits: {burgerHit}";
            }
            else if (carriedItem == PackageType.Pizza)
            {
                challengeBox.SetActive(true);
                counter.text = $"Pizza health: {pizzaHealth}%";
            }
            else if (carriedItem == PackageType.IceCream)
            {
                challengeBox.SetActive(true);
                counter.text = $"Cool meter: {icecreamCold}°C";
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

    // ---- on collision counter for burger challenge ----
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasPackage && carriedItem == PackageType.Burger)
        {
            burgerHit --;
            counter.text = $"Burger Hits: {burgerHit}";
        }
        // ---- after 3 hits challenge fails ----
        if (burgerHit <= 0)
        {
            // ---- getting component ----
            Dialogue dialogue = GetComponent<Dialogue>();
            ItemSFX itemSFX = GetComponent<ItemSFX>();

            // ---- losing challenge code ----
            carriedItem = PackageType.None;
            hasPackage = false;
            burgerHit = 3;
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
        burgerHit = 5;
        pizzaHealth = 100;
        icecreamCold = -100;
    }
}

