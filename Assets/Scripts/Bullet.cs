using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5.0f;
    [SerializeField] private float moveSpeed = 300.0f;
    
    // Start is called before the first frame update
    void Start()
    {
        Destroy(this.gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        MoveBullet();
    }

    private void MoveBullet()
    {
        // Get the forward direction of the camera
        Vector3 cameraForward = Camera.main.transform.forward;

        // Ignore the y-component to move only in the horizontal plane
        cameraForward.x = 1.0f;

        // Normalize the direction to maintain constant speed
        cameraForward.Normalize();

        // Move the bullet in the direction the camera is facing
        transform.position += cameraForward * moveSpeed * Time.deltaTime;
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Obstacle")
        {
            Destroy(this.gameObject);
        }
    }
}
