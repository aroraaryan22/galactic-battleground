


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;


public class Player : MonoBehaviour
{
    public float playerspeed;
    [SerializeField] public float health = 100.0f;
    [SerializeField] public float damage = 10.0f;
    [SerializeField] public float maxHealth = 100.0f;

    private Rigidbody2D rigidbody;
    private Vector2 playerdirection;

    public CameraFlow cameraFlow;
    public Spawner spawner;
    public HealthBar healthBar;

    public GameObject deathEffect;

    [SerializeField] private GameObject projectile;
    [SerializeField] private float fireRate = 0.7f;
    [SerializeField] private float fireTime;
    private GameObject currentBullet;


    void Start()
    {
        currentBullet = projectile;
        healthBar.SetMaxHealth(maxHealth);
        rigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float directionY = Input.GetAxisRaw("Vertical");
        playerdirection = new Vector2(0, directionY).normalized;
        Shoot();
    }

    void FixedUpdate()
    {
        rigidbody.velocity = new Vector2(0, playerdirection.y * playerspeed);
    }



    public async void PlayerDeath()
    {
        GameObject effect = Instantiate(deathEffect, transform.position, transform.rotation);
        cameraFlow.isCameraFlowing = false;
        spawner.StopSpawning();

        DestroyPlayer();
        Destroy(effect, 5.0f);
        Destroy(this.gameObject);

        await Task.Delay(2000);
        SceneManager.LoadScene("Scene2");

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Obstacle")
        {
            PlayerDeath();
        }

        if (collision.tag == "enemyBullet")
        {
            health -= damage;
            healthBar.SetHealth(health);
            Destroy(collision.gameObject);
            if (health <= 0)
            {
                GameObject effect = Instantiate(deathEffect, transform.position, transform.rotation);
                Destroy(effect, 1.0f);
                Destroy(this.gameObject);
                PlayerDeath();
                // ScoreManager.objectToDeactivate.SetActive(true);
                // ScoreManager.allowCounting = true;
            }
        }
    }
    void DestroyPlayer()
    {
        GameManager.instance.PlayerDestroyedEvent();
    }


    public void SetSpecialBullet(GameObject specialBulletPrefab)
    {
        // Change the bullet to the special bullet type
        if (specialBulletPrefab != null)
        {
            // Store the special bullet prefab for instantiation
            currentBullet = specialBulletPrefab;
        }
    }
    //void Shoot()
    //{
    //    if (Input.GetKey(KeyCode.Space) && Time.time > fireTime)
    //    {
    //        Instantiate(projectile, transform.position, transform.rotation);
    //        fireTime = Time.time + fireRate;
    //    }
    //}
    void Shoot()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time > fireTime)
        {
            if (currentBullet != null) // Check if the currentBullet is not null
            {
                Instantiate(currentBullet, transform.position, transform.rotation);
                fireTime = Time.time + fireRate;
            }
            else
            {
                Debug.LogError("currentBullet is not assigned!");
            }
        }
    }
}

