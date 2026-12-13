using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    [Header("Панель улучшений")]
    public GameObject upgradePanel;

    [Header("Три кнопки выбора")]
    public Button[] upgradeButtons = new Button[3];

    [Header("Ссылки на игрока")]
    private AutoShooter _shooter;
    private PlayerHealth _health;
    private Player _player;
    private PlayerStats _stats;

    [Header("Сила улучшений")]
    public int damageIncrease = 5;
    public float fireRateIncrease = 0.05f;
    public int healthIncrease = 20;
    public float speedIncrease = 0.5f;
    public float pickupRadiusIncrease = 0.5f;
    public float regenerationIncrease = 1f;

    [Header("Максимальный уровень улучшений")]
    public int maxUpgradeLevel = 5;

    private enum UpgradeType
    {
        Damage,
        FireRate,
        Health,
        Speed,
        PickupRadius,
        Regeneration
    }

    private Dictionary<UpgradeType, int> upgradeLevels =
        new Dictionary<UpgradeType, int>();

    private List<UpgradeType> currentUpgrades =
        new List<UpgradeType>();

    private void Start()
    {
        // Находим игрока
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            _shooter = playerObject.GetComponent<AutoShooter>();
            _health = playerObject.GetComponent<PlayerHealth>();
            _player = playerObject.GetComponent<Player>();
            _stats = playerObject.GetComponent<PlayerStats>();
        }

        // Инициализируем уровни улучшений
        foreach (UpgradeType type in System.Enum.GetValues(typeof(UpgradeType)))
        {
            upgradeLevels[type] = 0;
        }

        // Скрываем меню
        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        // Проверяем кнопки
        if (upgradeButtons == null || upgradeButtons.Length != 3)
        {
            Debug.LogError("Нужно назначить ровно 3 кнопки улучшений!");
        }
    }

    // Вызывается при повышении уровня
    public void OpenMenu()
    {
        if (upgradePanel == null) return;

        upgradePanel.SetActive(true);

        Time.timeScale = 0f;

        GenerateUpgrades();
    }

    // Генерация трех случайных улучшений
    private void GenerateUpgrades()
    {
        List<UpgradeType> availableUpgrades =
            new List<UpgradeType>();

        foreach (UpgradeType type in System.Enum.GetValues(typeof(UpgradeType)))
        {
            if (upgradeLevels[type] < maxUpgradeLevel)
            {
                availableUpgrades.Add(type);
            }
        }

        // Если доступных улучшений меньше трех
        if (availableUpgrades.Count == 0)
        {
            CloseMenu();
            return;
        }

        // Перемешиваем список
        for (int i = 0; i < availableUpgrades.Count; i++)
        {
            int randomIndex = Random.Range(i, availableUpgrades.Count);

            UpgradeType temp = availableUpgrades[i];

            availableUpgrades[i] = availableUpgrades[randomIndex];

            availableUpgrades[randomIndex] = temp;
        }

        currentUpgrades.Clear();

        int count = Mathf.Min(3, availableUpgrades.Count);

        for (int i = 0; i < count; i++)
        {
            currentUpgrades.Add(availableUpgrades[i]);
        }

        // Настраиваем кнопки
        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            Button button = upgradeButtons[i];

            if (button == null) continue;

            button.onClick.RemoveAllListeners();

            if (i < currentUpgrades.Count)
            {
                UpgradeType type = currentUpgrades[i];

                button.gameObject.SetActive(true);

                TMP_Text text = button.GetComponentInChildren<TMP_Text>();

                if (text != null)
                {
                    text.text = GetUpgradeDescription(type);
                }

                button.onClick.AddListener(() => ChooseUpgrade(type));
            }
            else
            {
                button.gameObject.SetActive(false);
            }
        }
    }

    // Названия и описания улучшений
    private string GetUpgradeDescription(UpgradeType type)
    {
        int nextLevel = upgradeLevels[type] + 1;

        switch (type)
        {
            case UpgradeType.Damage:
                return "УРОН\n+" + damageIncrease +
                       "\nУровень " + nextLevel;

            case UpgradeType.FireRate:
                return "СКОРОСТРЕЛЬНОСТЬ\n+" +
                       fireRateIncrease + "\nУровень " + nextLevel;

            case UpgradeType.Health:
                return "ЗДОРОВЬЕ\n+" + healthIncrease +
                       " HP\nУровень " + nextLevel;

            case UpgradeType.Speed:
                return "СКОРОСТЬ\n+" + speedIncrease +
                       "\nУровень " + nextLevel;

            case UpgradeType.PickupRadius:
                return "МАГНИТ ОПЫТА\n+" + pickupRadiusIncrease +
                       " к радиусу\nУровень " + nextLevel;

            case UpgradeType.Regeneration:
                return "РЕГЕНЕРАЦИЯ\n+" + regenerationIncrease +
                       " HP/сек.\nУровень " + nextLevel;
        }

        return "";
    }

    // Выбор улучшения
    private void ChooseUpgrade(UpgradeType type)
    {
        if (upgradeLevels[type] >= maxUpgradeLevel)
            return;

        switch (type)
        {
            case UpgradeType.Damage:
                if (_shooter != null)
                    _shooter.UpgradeDamage(damageIncrease);
                break;

            case UpgradeType.FireRate:
                if (_shooter != null)
                    _shooter.UpgradeFireRate(fireRateIncrease);
                break;

            case UpgradeType.Health:
                if (_health != null)
                    _health.UpgradeMaxHealth(healthIncrease);
                break;

            case UpgradeType.Speed:
                if (_player != null)
                    _player.UpgradeSpeed(speedIncrease);
                break;

            case UpgradeType.PickupRadius:
                if (_stats != null)
                    _stats.UpgradePickupRadius(pickupRadiusIncrease);
                break;

            case UpgradeType.Regeneration:
                if (_health != null)
                    _health.UpgradeRegeneration(regenerationIncrease);
                break;
        }

        upgradeLevels[type]++;

        Debug.Log("Выбрано улучшение: " + type +
                  ". Уровень: " + upgradeLevels[type]);

        CloseMenu();
    }

    // Закрытие меню
    private void CloseMenu()
    {
        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        Time.timeScale = 1f;
    }
}