using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    public static GameManager instance = null;

    public GameObject player;

    public CameraFlow cameraFlow;
    public ScoreManager scoreManager;
    public Text scoreText;

    private bool isPlayerDead = false;
    private int score = 0;
    [SerializeField] public GameObject pausePanel;


    public delegate void PlayerDestroyed();
    public static event PlayerDestroyed OnPlayerDestroyed;



    private bool isGamePaused = false;


    [SerializeField] public  GameObject specialBulletPrefab; // Reference to the special bullet prefab
    private int specialBulletCost = 15; // Cost of the special bullet

    public void PurchaseSpecialBullet()
    {
        if (player != null && scoreManager != null)
        {
            if (score >= specialBulletCost)
            {
                score -= specialBulletCost; // Deduct the cost from the player's score
                SetScoreText();

                // Add logic to equip the special bullet for the player
                Player playerScript = player.GetComponent<Player>();
                playerScript.SetSpecialBullet(specialBulletPrefab);

                Debug.Log("Special Bullet Purchased!");
            }
            else
            {
                Debug.Log("Not enough coins to purchase the special bullet.");
            }
        }
    }

    public void ResumeGame()
    {
        if (isGamePaused)
        {
            Time.timeScale = 1f;
            isGamePaused = false;
            Debug.Log("Game Resumed");
            pausePanel.SetActive(false);

        }
        else
        {
            Debug.Log("Game is not paused");
        }
    }


    public void PauseGame()
    {
        if (!isGamePaused)
        {
            Time.timeScale = 0f;
            isGamePaused = true;
            pausePanel.SetActive(true); // Activate the pause panel
            Debug.Log("Game Paused");
        }
        else
        {
            Debug.Log("Game is already paused");
        }
    }
    public void IncreaseHealth()
    {
        if (player != null && scoreManager != null)
        {
            Player playerScript = player.GetComponent<Player>();
            if (playerScript.health < playerScript.maxHealth && score >= 13)
            {
                playerScript.health = playerScript.maxHealth;
                score -= 10;
                SetScoreText();
                Debug.Log("Player's Health Increased to Full using 13 coins");
            }
            else
            {
                Debug.Log("Player's Health is already full or not enough coins.");
            }
        }
    }

    public void ActivatePanelForNewLife()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Pause Panel reference is not set in the GameManager.");
        }
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        SetScoreText();
    }

    void SetScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Coins: " + score.ToString();
        }
        else
        {
            Debug.LogWarning("Score Text reference is not set in the GameManager.");
        }
    }

    public void AddPoints(int scoreToAdd)
    {
        score += scoreToAdd;
        Debug.Log("Score: " + score);
        SetScoreText();
    }

    public int GetScore()
    {
        return score;
    }

    // Example method for handling player destruction
    public void PlayerDestroyedEvent()
    {
        if (OnPlayerDestroyed != null)
        {
            OnPlayerDestroyed();
        }
    }

    // Additional methods or functionalities can be added as needed
}


