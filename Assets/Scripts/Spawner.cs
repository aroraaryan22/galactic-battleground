using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject obstacle;
    public float maxX;
    public float maxY;
    public float minX;
    public float minY;
    public float intervaltime;
    private float spawntime;
    private bool isSpawning = true;

    // Start is called before the first frame update
    void Spawn()
    {
        float randomx = Random.Range(minX, maxX);
        float randomy = Random.Range(minY, maxY);

        Instantiate(obstacle, transform.position + new Vector3(randomx, randomy, 0), transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        if (isSpawning && Time.time > spawntime)
        {
            Spawn();
            spawntime = Time.time + intervaltime;
        }
    }

    // Public method to stop spawning
    public void StopSpawning()
    {
        isSpawning = false;
    }
}
