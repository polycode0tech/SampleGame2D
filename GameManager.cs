using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Tooltip("Panel الخاص بـ Game Over (Canvas)")]
    public GameObject gameOverPanel;

    public bool IsGameOver { get; private set; } = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // لا تحتاج لعدم الإتلاف عند إعادة المشهد هنا بالضرورة،
            // إلا إذا تريد GameManager يبقى بين المشاهد.
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Time.timeScale = 0f; // يوقف التحديثات الفيزيائية (UI سيظل يعمل)
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    // ربط زر Restart في الـ Canvas على دالة RestartGame
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
