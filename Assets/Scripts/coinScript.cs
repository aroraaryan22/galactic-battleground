using UnityEngine;

public class CoinCollectable : MonoBehaviour
{
    private Transform playerPosition;
    
    [SerializeField]public float attractionSpeed = 5f;
    [SerializeField]public float attractionRange = 5f;

    void Start()
    {
        playerPosition = GameManager.instance.player.transform;
    }

    void Update()
    {
        if (playerPosition != null)
        {
            Vector3 directionToPlayer = playerPosition.position - transform.position;

            if (directionToPlayer.magnitude <= attractionRange)
            {
                transform.position += directionToPlayer.normalized * attractionSpeed * Time.deltaTime;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddPoints(1);
            Destroy(gameObject);
        }
    }
}
