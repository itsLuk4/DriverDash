using NUnit.Framework.Constraints;
using System;
using System.Collections;
using System.Runtime.ConstrainedExecution;
using Unity.VisualScripting;
using UnityEngine;

public class Boosts : MonoBehaviour
{
    [Header("Boost Settings")]
    // ---- how much faster ----
    public float boostMultiplier = 1.5f;
    public float respawnTime = 10f;
    // ---- seconds ----
    public float boostDuration = 3f; 

    [Header("Components")]
    private TopDownCarController car;
    GameObject currentBoost;

    [Header("Other")]
    private float originalFactor;
    private float originalMaxSpeed;
    internal bool hasBoost;

    private void Awake()
    {
        car = GetComponent<TopDownCarController>();
        originalFactor = car.accelerationFactor;
        originalMaxSpeed = car.maxSpeed;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Boost") && !hasBoost)
        {
            // ---- reference and position -----
            currentBoost = collision.gameObject;

            Debug.Log("Speed boost collected!");
            hasBoost = true;


            // ---- Play sounds ----
            var itemSFX = GetComponent<ItemSFX>();
            if (itemSFX != null && itemSFX.boostCollectibleSound != null)
            {
                AudioSource.PlayClipAtPoint(itemSFX.boostCollectibleSound, collision.transform.position);
            }

            // ---- trigger vanish animation ----
            if (collision.TryGetComponent<Animator>(out var itemnAnimator))
            {
                itemnAnimator.SetBool("isDestroy", true);
            }

            // ---- hides the game object ----
            currentBoost.SetActive(false);

            // ---- searches child particle system ----
            foreach (var particle in GetComponentsInChildren<ParticleSystem>())
            {
                if (particle.name == "FireBoost")
                {
                    particle.Play();
                    break;
                }
            }

            // ---- Apply boost ----
            car.accelerationFactor *= boostMultiplier;
            car.maxSpeed *= boostMultiplier;

            /* ---- Calls "ResetBoost" after the given number of 
               seconds without needing a coroutine ----       */
            Invoke(nameof(ResetBoost), boostDuration);
            Invoke(nameof(RespawnItem), respawnTime);
        }
    }
    private void ResetBoost()
    {
        if (car != null)
        {
            car.accelerationFactor = originalFactor;
            car.maxSpeed = originalMaxSpeed;

            // ---- Allow next pickup ----
            hasBoost = false;
        }
    }

    void RespawnItem()
    {
        if (currentBoost != null)
        {
            currentBoost.SetActive(true);


            // reset animation state
            if (currentBoost.TryGetComponent<Animator>(out var animator))
            {
                animator.SetBool("isDestroy", false);
            }
        }
    }

}
