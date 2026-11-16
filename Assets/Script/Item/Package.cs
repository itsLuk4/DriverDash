using UnityEngine;

public class Package : MonoBehaviour
{
    [Header("Package Settings")]
    internal bool hasPackage;
    public PackageType carriedItem;
    [SerializeField] float delay = .5f;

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

    // ---- Public method to manually reset package state ----
    public void ResetPackage()
    {
        hasPackage = false;
        carriedItem = PackageType.None;
    }
}

