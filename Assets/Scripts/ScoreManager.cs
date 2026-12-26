using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text scoretext;
    public static float score;
    public GameObject objectToDeactivate;   
    public GameObject enemy;
    public float activationScoreThreshold = 10.0f; // Adjust the score threshold as needed
    public static bool allowCounting = true;

    // Start is called before the first frame updates
    void Start()
    {
        score = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Enemy.isenemydead)
        {
            enemy.SetActive(false);
            allowCounting = true;
            objectToDeactivate.SetActive(true);
        }
        if (allowCounting)
        { 
            CountScore();
            objectToDeactivate.SetActive(true);

            // Check if the score has reached the activation threshold
            if ((int)score % (int)activationScoreThreshold == 0 && ((int)score > 0))
            {
                Enemy.isenemydead = false;
                // Deactivate the object
                objectToDeactivate.SetActive(false);

                allowCounting = false; // Stop counting
                enemy.SetActive(true);
                Enemy.health = 100.0f;
            }
        }
    }

    public void CountScore()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            score += 1 * Time.deltaTime;
            scoretext.text = ("Score: " + (int)score).ToString();
        }
    }

    // Call this method when the enemy is destroyed
    public void EnemyDestroyed()
    {
        // Reactivate the object
        objectToDeactivate.SetActive(true);
        allowCounting = true; // Resume counting
    }

    public void ResetScore()
    {
        score = 0;
        scoretext.text = "Score: 0";

        // Reactivate the object when resetting the score
        if (!objectToDeactivate.activeSelf)
        {
            objectToDeactivate.SetActive(true);
        }
        allowCounting = true; // Resume counting
    }
}
