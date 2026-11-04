using JetBrains.Annotations;
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public class CarSFXHandler : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource engineAudioSource;
    [SerializeField] private AudioSource tiresScreechingAudioSource;
    [SerializeField] private AudioSource carHitAudioSource;

    [Header("Local variables")]
    [SerializeField] float desiredEnginePitch = .5f;
    [SerializeField] float tireScreechPitch = .5f;

    [Header("Sound Manager")]
    public static CarSFXHandler Instance;

    [Header("Components")]
    TopDownCarController topDownCarController;

    private void Awake()
    {
        topDownCarController = GetComponent<TopDownCarController>();

    }

    private void Update()
    {
        UpdateEngineSFX();
        UpdateTiresScreechingSFX();
    }

    private void UpdateEngineSFX()
    {
        // ---- Handles engine SFX ----
        float velocityMagnitude = topDownCarController.GetVelocityMagnitude();

        // ---- increase the Engine volume as the car goes faster -----
        float desiredEngineVolume = velocityMagnitude * .08f; // changed from .5f

        // ---- keep it at a minumum level so it plays even if the car is idle ----
        desiredEngineVolume = Mathf.Clamp(desiredEngineVolume, 0.4f, 1.0f); // changed from .2f

        // ---- test the end number ----
        engineAudioSource.volume = Mathf.Lerp(engineAudioSource.volume, desiredEngineVolume, Time.deltaTime * 10);

        // ---- to add more variation to the engine sound, this will change the pitch ----
        desiredEnginePitch = velocityMagnitude * .4f; // changed to .4f
        desiredEnginePitch = Mathf.Clamp(desiredEnginePitch, .5f, 2f);
        engineAudioSource.pitch = Mathf.Lerp(engineAudioSource.pitch, desiredEnginePitch, Time.deltaTime * 1.5f);

    }

    private void UpdateTiresScreechingSFX()
    {
        // ---- this handles tire screeching SFX ----
        if (topDownCarController.IsTireScreeching(out float lateralVelocity, out bool isBraking))
        {
            // ---- if the car is braking, the tire needs to screech to be louder and also change the pitch ----
            if (isBraking)
            {
                // ---- volume will increase itself overtime ----
                tiresScreechingAudioSource.volume = Mathf.Lerp(tiresScreechingAudioSource.volume, .5f, Time.deltaTime * 10); // changed from 1f
                // ---- this also changes its pitch over time ----
                tireScreechPitch = Mathf.Lerp(tireScreechPitch, .5f, Time.deltaTime * 10);
            }
            else
            {
                // ---- if the player is not braking, still play this screech sound if the player is drifting ----
                tiresScreechingAudioSource.volume = Mathf.Abs(lateralVelocity) * .05f; 
                tiresScreechingAudioSource.volume = Mathf.Clamp(tiresScreechingAudioSource.volume, 0.3f, 1f); // changed from 0f

                // ---- similar with the pitch ----
                float forwardVelocity = Mathf.Abs(topDownCarController.GetVelocityMagnitude());
                float driftAngle = Mathf.Abs(lateralVelocity) / Mathf.Max(forwardVelocity, 1f);

                // ---- "* 3f" is the sensitivity ----
                tireScreechPitch = Mathf.Clamp(driftAngle * 3f, .5f, 2f); 

            }
        }
        // ---- fade out the tire screech SFX if player is not screeching
        else
        {
            tiresScreechingAudioSource.volume = Mathf.Lerp(tiresScreechingAudioSource.volume, 0, Time.deltaTime * 10);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ---- get the relative velocity of the collision
        float relativeVelocity = collision.relativeVelocity.magnitude;

        float volume = relativeVelocity * 0.1f;

        // ---- namespace used because of system/unity different usage of class Random ----
        carHitAudioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        carHitAudioSource.volume = volume;

        if (!carHitAudioSource.isPlaying)
        {
            carHitAudioSource.Play();
        }
    }


}

