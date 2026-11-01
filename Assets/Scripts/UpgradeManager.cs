using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UpgradeManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject upgradePanel; // Сама панель меню

    [Header("Ссылки на игрока")]
    private AutoShooter _shooter;
    private PlayerHealth _health;

    // Настройки того, насколько улучшаем
    [Header("Сила улучшений")]
    public int damageIncrease = 5;
    public float fireRateIncrease = 0.05f;
    public int healthIncrease = 20;

    void Start()
    {
        // Находим скрипты игрока
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _shooter = player.GetComponent<AutoShooter>();
            _health = player.GetComponent<PlayerHealth>();
        }

        upgradePanel.SetActive(false); // Скрываем меню на старте
    }

    // Вызывается из PlayerStats при повышении уровня
    public void OpenMenu()
    {
        upgradePanel.SetActive(true);
        Time.timeScale = 0f; // Останавливаем игру
    }

    // Методы для кнопок
    public void ChooseDamage()
    {
        if (_shooter != null) _shooter.UpgradeDamage(damageIncrease);
        CloseMenu();
    }

    public void ChooseFireRate()
    {
        if (_shooter != null) _shooter.UpgradeFireRate(fireRateIncrease);
        CloseMenu();
    }

    public void ChooseHealth()
    {
        if (_health != null) _health.UpgradeMaxHealth(healthIncrease);
        CloseMenu();
    }

    private void CloseMenu()
    {
        upgradePanel.SetActive(false);
        Time.timeScale = 1f; // Возвращаем игру в нормальный темп
    }
}