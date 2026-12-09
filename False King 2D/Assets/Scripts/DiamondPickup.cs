using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiamondPickup : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] AudioClip diamondPickupSFX;

    [Header("Variables")]
    [SerializeField] int diamondValue = 100;
    bool wasCollected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (wasCollected) { return; }
        if (!collision.CompareTag("Player")) { return; }

        wasCollected = true;
        AudioSource.PlayClipAtPoint(diamondPickupSFX, collision.transform.position);
        FindAnyObjectByType<GameSession>().AddToScore(diamondValue);
        Destroy(gameObject);
    }
}
