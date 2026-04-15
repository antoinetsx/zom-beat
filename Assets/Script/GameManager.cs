using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int playerHP = 10;
    public int killedZombies = 0;

    [Header("UI Panels")]
    public GameObject startMenu;
    public GameObject gameOver;
    public TextMeshProUGUI scoreText;

    [Header("Audio")]
    public AudioSource backgroundMusic;
    public AudioSource sfxSource;
    public AudioClip clickSound;
    public AudioClip playerHurtSound;
    public AudioClip playerDeathSound;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // freeze the game at launch
        Time.timeScale = 0f;
        if (startMenu != null) startMenu.SetActive(true);
        if (gameOver != null) gameOver.SetActive(false);
    }

    public void StartGame()
    {
        PlayUIClick();
        Time.timeScale = 1f;
        if (startMenu != null) startMenu.SetActive(false);
    }

    public void PlayUIClick()
    {
        if (sfxSource && clickSound) sfxSource.PlayOneShot(clickSound);
    }

    public void TakeDamage()
    {
        playerHP--;

        if (sfxSource && playerHurtSound && playerHP > 0)
        {
            sfxSource.PlayOneShot(playerHurtSound);
        }

        if (playerHP <= 0) GameOver();
    }

    public void AddKill()
    {
        killedZombies++;
    }

    void GameOver()
    {
        Time.timeScale = 0f;
        if (backgroundMusic) backgroundMusic.Stop();
        if (sfxSource && playerDeathSound) sfxSource.PlayOneShot(playerDeathSound);

        gameOver.SetActive(true);
        scoreText.text = "You killed " + killedZombies + " zombies";
    }

    public void RestartGame()
    {
        PlayUIClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        PlayUIClick();
        Application.Quit();
    }
}