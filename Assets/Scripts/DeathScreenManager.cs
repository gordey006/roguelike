using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreenManager : MonoBehaviour
{
    [Header("Ссылки на панели")]
    public GameObject deathScreenPanel; // Экран смерти
    public GameObject pausePanel;       // Панель паузы

    private bool _isPaused = false;

    void Start()
    {
        if (deathScreenPanel != null) deathScreenPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        // Если панель смерти включена, не обрабатываем ESC
        if (deathScreenPanel != null && deathScreenPanel.activeSelf)
        {
            return; // Выходим из метода, Esc не работает
        }

        // Обработка Esc
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
        _isPaused = true;
    }

    public void ResumeGame()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        _isPaused = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // вызывать смерть через менеджер
    public void ShowDeathScreen()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (deathScreenPanel != null) deathScreenPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}