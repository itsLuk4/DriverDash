using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System;

public class Package : MonoBehaviour
{
    [Header("Package Settings")]
    internal bool hasPackage;
    public PackageType carriedItem;

    [Header("Float Settings")]
    [SerializeField] float delay = .5f;

    [Header("Challenge settings: Objects")]
    public GameObject challengeBox;
    public GameObject timerBox;

    [Header("Challenge settings: Text")]
    [SerializeField] internal TextMeshProUGUI counter;
    [SerializeField] internal TextMeshProUGUI timeCounter;

    [Header("Challenge settings: Variables")]
    internal int burgerHit = 5;
    internal float pizzaHealth = 100f;
    float pizzaDamagePerSecond = 30f;
    internal float icecreamCold = -100f;
    float icecreamDamagePerSecond = 7f;
    float timerLimit = 300f;

    [Header("Components")]
    TopDownCarController carController;
    Boosts boost;
    ItemSFX itemSFX;
    bool timeOn;

    private void Awake()
    {
        carController = GetComponent<TopDownCarController>();
        boost = GetComponent<Boosts>();
        itemSFX = GetComponent<ItemSFX>();
    }

    private void FixedUpdate()
    {
        if (timeOn)
        {
            timerLimit -= Time.deltaTime;
            int minutes = Mathf.FloorToInt(timerLimit / 60);
            int seconds = Mathf.FloorToInt(timerLimit % 60);
            timeCounter.text = $"Time left: {minutes}:{seconds:00}";
        }
        else
        {
            timeCounter.text = "Time is up!";
        }
        if (carriedItem == PackageType.Pizza && carController.IsTireScreeching
            (out float lateralVelocity, out bool isBraking))
        {
            pizzaHealth -= Time.deltaTime * pizzaDamagePerSecond;
            counter.text = $"Pizza health: {Mathf.RoundToInt(pizzaHealth)}%";

            // ---- pizza-challenge lost ----
            if (pizzaHealth <= 0)
            {
                carriedItem = PackageType.None;
                hasPackage = false;
                counter.text = "Pizza ruined!";
                AudioSource.PlayClipAtPoint(itemSFX.loseChallenge, transform.position);
                StartCoroutine(HideMessage());
            }
        }
        else if (carriedItem == PackageType.IceCream && boost.hasBoost)
        {
            icecreamCold += Time.deltaTime * icecreamDamagePerSecond;
            counter.text = $"Ice-cream temperature: {Mathf.RoundToInt(icecreamCold)}°C";
            // ---- ice-cream challenge lost ----
            if (icecreamCold >= 0)
            {
                carriedItem = PackageType.None;
                hasPackage = false;
                counter.text = "Ice-cream melted!";
                AudioSource.PlayClipAtPoint(itemSFX.loseChallenge, transform.position);
                StartCoroutine(HideMessage());
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ---- Only handles package pickup ----
        if (collision.CompareTag("Package") && !hasPackage)
        {
            Debug.Log("Picked up package");
            hasPackage = true;
            timerBox.SetActive(true);
            timeOn = true;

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

            // ---- Play sound ----
            if (itemSFX != null && itemSFX.pickupCollectibleSound != null)
            {
                AudioSource.PlayClipAtPoint(itemSFX.pickupCollectibleSound, collision.transform.position);
            }
            // ---- searches particle in parent component ----
            foreach (var particle in GetComponentsInChildren<ParticleSystem>())
            {
                if (particle.name == "PizzaShow")
                {
                    particle.Play();
                    break;
                }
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
        // ---- after 5 hits challenge fails ----
        if (burgerHit <= 0)
        {
            // ---- losing challenge code ----
            carriedItem = PackageType.None;
            hasPackage = false;
            burgerHit = 5;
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

