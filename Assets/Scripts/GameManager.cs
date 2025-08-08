using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int lives = 3;
    public Image[] hearts;
    public Sprite heartSprite;

    public int coins = 0;             // Menyimpan jumlah koin
    public Text coinCount;            // UI teks koin

    public float timeRemaining = 90f;
    public Text timerText;

    public GameObject gameOverPanel;
    public GameObject winPanel;

    public PlayerMovement playerMovement; // Referensi ke kontrol player

    public AudioSource gameOverSound;     // Suara saat game over
    public AudioSource winSound;          // Suara saat menang

    private bool isGameOver = false;

    void Start()
    {
        // Cek apakah harus reset koin
        if (PlayerPrefs.GetInt("ResetCoins", 0) == 1)
        {
            coins = 0;
            PlayerPrefs.SetInt("Coins", 0);
            PlayerPrefs.SetInt("ResetCoins", 0); // hapus flag
            PlayerPrefs.Save();
        }
        else
        {
            coins = PlayerPrefs.GetInt("Coins", 0);
        }

        if (coinCount != null)
            coinCount.text = "COINS: " + coins;

        UpdateHearts();
    }

    void Update()
    {
        if (isGameOver) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            WinGame();
        }

        timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
    }

    public void TakeDamage()
    {
        if (lives <= 0) return;

        lives--;
        UpdateHearts();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < lives)
            {
                hearts[i].sprite = heartSprite;
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }
        }
    }

    void GameOver()
    {
        isGameOver = true;
        gameOverPanel.SetActive(true);

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (gameOverSound != null)
            gameOverSound.Play();
    }

    void WinGame()
    {
        Debug.Log("Menang - Timer selesai!");
        isGameOver = true;
        winPanel.SetActive(true);

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (winSound != null)
            winSound.Play();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void NextLevel()
    {
        SceneManager.LoadScene("NextLevel");
    }

    // Fungsi untuk menambah koin
    public void AddCoin(int amount)
    {
        coins += amount;
        PlayerPrefs.SetInt("Coins", coins);
        PlayerPrefs.Save();

        if (coinCount != null)
            coinCount.text = "COINS: " + coins;
    }

    public void RetryLevel()
    {
        // Set flag untuk reset koin saat Start() berikutnya
        PlayerPrefs.SetInt("ResetCoins", 1);
        PlayerPrefs.Save();

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
    public void AddHearts(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (lives < hearts.Length)
            {
                lives++;
            }
        }
        UpdateHearts();
    }
}
