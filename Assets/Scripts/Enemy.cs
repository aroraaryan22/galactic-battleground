using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour

{
    public static float health = 100.0f;
    [SerializeField] public float enemySpeed;
    [SerializeField] public float damage = 10.0f;
    public float projectileSpeed;
    public float timeBetweenShots = 1.0f;
    public float maxHealth = 100.0f;
    public static bool isenemydead = false;
    public float timer = 0.0f;

    public GameObject projectilePrefab;
    public GameObject deathEffect;
    public HealthBar healthBar;

    private GameObject player; // Reference to the player GameObject

    private void Start()
    {
        health = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        player = GameObject.FindWithTag("Player");
        //StartCoroutine(ShootRoutine());
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > timeBetweenShots)
        {
            Shoot();
            timer = 0.0f;
        }
        if (player != null)
        {
            MoveUpDown();
        }
    }



    private void MoveUpDown()
    {
        // Check if the player GameObject reference is not null
        if (player != null)
        {
            // Get the player's position
            Vector3 playerPosition = player.transform.position;

            // Move towards the player's Y position
            float step = enemySpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, playerPosition.y, transform.position.z), step);
        }
    }

    //private IEnumerator ShootRoutine()
    //{
    //    while (true)
    //    {
    //        yield return new WaitForSeconds(timeBetweenShots);
    //        Shoot();
    //    }
    //}

    private void Shoot()
    {
        GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        Rigidbody2D projectileRb = projectile.GetComponent<Rigidbody2D>();

        // Check if the player GameObject reference is not null
        if (player != null)
        {
            // Calculate the direction towards the player
            Vector3 playerPosition = player.transform.position;
            Vector2 shootDirection = (playerPosition - transform.position).normalized;

            // Set the velocity of the projectile
            projectileRb.velocity = new Vector2(shootDirection.x, shootDirection.y) * projectileSpeed;

            // Destroy the projectile after some time (adjust the time based on your game needs)
            Destroy(projectile, 5.0f);
        }
    }

    void OnTriggerEnter2D(Collider2D collision){
        if(collision.tag == "Bullet"){
            health -= damage;
            healthBar.SetHealth(health);
            if (health <= 0)
            {
                ScoreManager.score += 1;
                GameObject effect = Instantiate(deathEffect, transform.position, transform.rotation);
                Destroy(effect,1.0f);
                isenemydead = true;
                //Destroy(this.gameObject);
            }
        }
    }
}