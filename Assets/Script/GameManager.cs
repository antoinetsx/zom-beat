using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int playerHP = 10;
    public int killedZombies = 0;

    public GameObject gameOver;
    public TextMeshProUGUI scoreText;

    void Awake() { instance = this; }

    public void TakeDamage()
    {
        playerHP--;
        if (playerHP <= 0) GameOver();
    }

    public void AddKill() { killedZombies++; }

    void GameOver()
    {
        Time.timeScale = 0f;
        gameOver.SetActive(true);
        scoreText.text = "You killed " + killedZombies + " zombies";
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}