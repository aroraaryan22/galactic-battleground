 using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooting : MonoBehaviour

{
    public GameObject bullet;
    public Transform bulletPos;
    private float timer;

    private float moveSpeed = 3f; 
    private GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
{
    timer += Time.deltaTime;
    float distance = Vector2.Distance(transform.position, player.transform.position);

    if (distance < 4)
    {
        Debug.Log("Player within range");
        MoveTowardsPlayer();
        
        if (timer > 2)
        {
            timer = 0;
            Debug.Log("Shooting");
            shoot();
        }
    }
}


    void MoveTowardsPlayer()
    {
        // Calculate the direction towards the player
        Vector2 direction = (player.transform.position - transform.position).normalized;

        // Move towards the player
        transform.position = (Vector2)transform.position + direction * moveSpeed * Time.deltaTime;
    }
    void shoot(){
         Instantiate(bullet, bulletPos.position, Quaternion.identity);
    }

   
}
