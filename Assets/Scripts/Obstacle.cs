using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public GameObject deathEffect;
    public GameObject coinPrefab; // Reference to the coin prefab
    public Transform coinSpawnPoint; // The point where the coin will appear

    private GameObject player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Border"))
        {
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Player"))
        {
            Destroy(player.gameObject);
        }
        else if (collision.CompareTag("Bullet"))
        {
            GameObject effect = Instantiate(deathEffect, transform.position, transform.rotation);
            Destroy(effect, 1.0f);
            Destroy(gameObject);

            SpawnCoin(); // Call the method to spawn a coin when destroyed by a bullet
        }
    }

    void SpawnCoin()
    {
        if (coinPrefab != null && coinSpawnPoint != null)
        {
            Instantiate(coinPrefab, coinSpawnPoint.position, Quaternion.identity); // Create a new coin at the spawn point
        }
        else
        {
            Debug.LogWarning("Coin prefab or spawn point not assigned in the inspector.");
        }
    }
}
