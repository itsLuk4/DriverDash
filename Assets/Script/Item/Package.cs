using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    public GameObject pizza;
    public GameObject iceCream;
    public GameObject hamburger;

    [Header("Challenge settings: Text")]
    [SerializeField] internal TextMeshProUGUI counter;
    [SerializeField] internal TextMeshProUGUI timeCounter;

    [Header("Challenge settings: Variables")]
    [SerializeField] internal float minHitForce = 5f;
    internal int burgerHit = 5;
    internal float pizzaHealth = 100f;
    float pizzaDamagePerSecond = 15f;
    internal float icecreamCold = -100f;
    float icecreamDamagePerSecond = 7f;
    float timerLimit = 180;
    bool timeOn;
    bool timerSound = false;

    [Header("Components")]
    TopDownCarController carController;
    Boosts boost;
    ItemSFX itemSFX;
    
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

        if (pizza == null && hamburger == null && iceCream == null && hasPackage == false && !timerSound)
        {
            timerSound = true; 
            AudioSource.PlayClipAtPoint(itemSFX.timer, transform.position);
            StartCoroutine(HideTimerWin());
        }

        if (timerLimit <= 0 && !timerSound)
        {
            timerSound = true;
            timeCounter.text = "Time is up!";
            StartCoroutine(HideTimerLose());
            AudioSource.PlayClipAtPoint(itemSFX.timer, transform.position);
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
                StartCoroutine(HideChallenge());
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
                StartCoroutine(HideChallenge());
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
            float force = collision.relativeVelocity.magnitude;
            if (force >= minHitForce)
            {
                burgerHit--;
                counter.text = $"Burger Hits: {burgerHit}";
            }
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
            StartCoroutine(HideChallenge());
        }
    }

    // ---- method vanishes challenge box ----
    public IEnumerator HideChallenge()
    {
        yield return new WaitForSeconds(1.5f);
        challengeBox.SetActive(false);
    }

    public IEnumerator HideTimerWin()
    {
        timerBox.SetActive(false);
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(3);
    }

    public IEnumerator HideTimerLose()
    {
        timerBox.SetActive(false);
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(2);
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

