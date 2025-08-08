using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Memuat scene berdasarkan nama.  Sertakan file scene ke
/// File ▸ Build Settings ▸ Scenes In Build agar bisa dipanggil.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    /// <summary>
    /// Fungsi generik—panggil dari tombol dan isi parameter
    /// "Menu2", "Menu3", "Menu4", "Menu5", atau "Credit".
    /// </summary>
    /// <param name="sceneName">Nama scene persis seperti di file .unity</param>
    public void LoadScene(string sceneName)
    {
        // Cek dulu apakah scene tercantum di Build Settings
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError(
                $"[SceneLoader] Scene \"{sceneName}\" tidak ditemukan atau belum ditambahkan ke Build Settings.");
        }
    }

    // --- Wrapper praktis (opsional) ---
    public void LoadCutscene() => LoadScene("Cutscene");
    public void LoadMenu2() => LoadScene("Menu2");
    public void LoadMenu3() => LoadScene("Menu3");
    public void LoadMenu4() => LoadScene("Menu4");
    public void LoadMenu5() => LoadScene("Menu5");
    public void LoadCredit() => LoadScene("Credit");
    public void LoadDesertRun() => LoadScene("DesertRun");
    public void LoadSnowScenes() => LoadScene("SnowScenes");
    public void LoadHutan() => LoadScene("Hutan");
    public void LoadMenu() => LoadScene("MENUU");
    public void LoadMenuAkhir() => LoadScene("MENU AKHIR");
    public void LoadCreditAkhir() => LoadScene("credit2");
}
