using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelScript : MonoBehaviour
{
    // Reference to GameManager, Player, and Enemy scripts
    public GameManager gameManager;
    public Player player;
    public Enemy enemy;

    // Function to resume the game
    public void ResumeGame()
    {
        if (gameManager != null)
        {
            // Add logic to resume the game (e.g., unpause time, enable player movement, etc.)
            gameManager.ResumeGame(); // Call GameManager's ResumeGame method if you have one
            Debug.Log("Game Resumed");
        }
        else
        {
            Debug.LogWarning("GameManager reference not set in the PanelScript.");
        }
    }

    // Function to increase player's health if not full, using 13 coins
    public void IncreaseHealth()
    {
        if (player != null && gameManager != null)
        {
            if (player.health < player.maxHealth && ScoreManager.score >= 13)
            {
                player.health = player.maxHealth;
                ScoreManager.score -= 13;
                Debug.Log("Player's Health Increased to Full using 13 coins");
            }
            else
            {
                Debug.Log("Player's Health is already full or not enough coins.");
            }
        }
    }

    // Function to increase player's power to defeat the enemy for 15 coins
    public void IncreasePlayerPower()
    {
        if (player != null && enemy != null && gameManager != null)
        {
            if (ScoreManager.score >= 15)
            {
                enemy.damage += 5.0f; // Increase enemy's damage taken by 5
                ScoreManager.score -= 15;
                Debug.Log("Player's Power Increased to defeat the enemy for 15 coins");
            }
            else
            {
                Debug.Log("Not enough coins to increase player's power.");
            }
        }
    }
}
