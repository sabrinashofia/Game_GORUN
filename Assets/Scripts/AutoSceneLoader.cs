using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoSceneLoader : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "MainMenu"; // Ganti dengan nama scene berikutnya
    [SerializeField] private float delaySeconds = 5f;         // Durasi tunggu sebelum pindah

    void Start()
    {
        Invoke(nameof(LoadNextScene), delaySeconds);
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
