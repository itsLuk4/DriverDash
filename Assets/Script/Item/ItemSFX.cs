using UnityEngine;
using UnityEngine.Audio;

public class ItemSFX : MonoBehaviour
{
    [Header("Audio Sources")]
    private AudioSource itemCollectionSound;

    [Header("Audio Clips")]
    public AudioClip boostCollectibleSound;
    public AudioClip pickupCollectibleSound;
    public AudioClip loseChallenge;

    //public void PlayBoostSounds()
    //{
    //    itemCollectionSound.PlayOneShot(boostCollectibleSound);
    //}

    //public void PlayPizzaSounds()
    //{
    //    itemCollectionSound.PlayOneShot(pickupCollectibleSound);
    //}
}
