using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Restart_button : MonoBehaviour
{

    public void Restartbutton()
    {
        ScoreManager.allowCounting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
