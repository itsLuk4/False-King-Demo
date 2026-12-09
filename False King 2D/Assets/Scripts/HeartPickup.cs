using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartPickup : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] AudioClip heartPickupSFX;
    Player player;
    [Header("Variables")]
    bool wasCollected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (wasCollected) { return; }
        if (!collision.CompareTag("Player")) { return; }

        if (FindAnyObjectByType<GameSession>().playerLives != 3)
        {
            wasCollected = true;
            AudioSource.PlayClipAtPoint(heartPickupSFX, collision.transform.position);
            FindAnyObjectByType<GameSession>().AddToLife();
            Destroy(gameObject);
        }
    }
}
