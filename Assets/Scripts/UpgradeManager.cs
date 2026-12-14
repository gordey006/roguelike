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
    private UpgradeParticles _upgradeParticles;

    [Header("Сила улучшений")]
    public int damageIncrease = 5;
    public float fireRateIncrease = 0.05f;
    public int healthIncrease = 20;
    public float speedIncrease = 0.5f;
    public float pickupRadiusIncrease = 0.5f;
    public float regenerationIncrease = 1f;
    public int multishotIncrease = 1;
    public int piercingIncrease = 1;
    public int vampirismIncrease = 1;
    public float experienceIncrease = 0.2f;

    [Header("Максимальный уровень")]
    public int maxUpgradeLevel = 5;

    private enum UpgradeType
    {
        Damage,
        FireRate,
        Health,
        Speed,
        PickupRadius,
        Regeneration,
        Multishot,
        Piercing,
        Vampirism,
        Experience
    }

    private Dictionary<UpgradeType, int> upgradeLevels =
        new Dictionary<UpgradeType, int>();

    private List<UpgradeType> currentUpgrades =
        new List<UpgradeType>();

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            _shooter = playerObject.GetComponent<AutoShooter>();
            _health = playerObject.GetComponent<PlayerHealth>();
            _player = playerObject.GetComponent<Player>();
            _stats = playerObject.GetComponent<PlayerStats>();

            // Находим систему частиц на игроке или его дочерних объектах
            _upgradeParticles =
                playerObject.GetComponentInChildren<UpgradeParticles>(true);

            if (_upgradeParticles == null)
            {
                Debug.LogError(
                    "Не найден UpgradeParticles на игроке или его дочерних объектах!"
                );
            }
        }
        else
        {
            Debug.LogError("Не найден объект Player!");
        }

        foreach (UpgradeType type in
                 System.Enum.GetValues(typeof(UpgradeType)))
        {
            upgradeLevels[type] = 0;
        }

        if (upgradePanel != null)
            upgradePanel.SetActive(false);
    }

    public void OpenMenu()
    {
        Debug.Log("ОТКРЫТИЕ МЕНЮ УЛУЧШЕНИЙ");

        if (upgradePanel == null)
        {
            Debug.LogError("Не назначена панель улучшений!");
            return;
        }

        upgradePanel.SetActive(true);
        Time.timeScale = 0f;

        GenerateUpgrades();
    }

    private void GenerateUpgrades()
    {
        List<UpgradeType> availableUpgrades =
            new List<UpgradeType>();

        foreach (UpgradeType type in
                 System.Enum.GetValues(typeof(UpgradeType)))
        {
            if (upgradeLevels[type] < maxUpgradeLevel)
            {
                availableUpgrades.Add(type);
            }
        }

        if (availableUpgrades.Count == 0)
        {
            CloseMenu();
            return;
        }

        // Перемешивание списка
        for (int i = 0; i < availableUpgrades.Count; i++)
        {
            int randomIndex =
                Random.Range(i, availableUpgrades.Count);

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

        // Заполняем карточки
        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            Button button = upgradeButtons[i];

            Debug.Log("Обработка кнопки " + i);

            if (button == null)
            {
                Debug.LogError("Кнопка " + i + " не назначена!");
                continue;
            }

            button.onClick.RemoveAllListeners();

            if (i < currentUpgrades.Count)
            {
                UpgradeType type = currentUpgrades[i];

                button.gameObject.SetActive(true);

                TMP_Text text =
                    button.GetComponentInChildren<TMP_Text>();

                if (text != null)
                    text.text = GetUpgradeDescription(type);

                button.onClick.AddListener(() =>
                {
                    Debug.Log("НАЖАТА КНОПКА УЛУЧШЕНИЯ: " + type);

                    ChooseUpgrade(type);
                });
            }
            else
            {
                button.gameObject.SetActive(false);
            }
        }
    }

    private string GetUpgradeDescription(UpgradeType type)
    {
        int nextLevel = upgradeLevels[type] + 1;

        switch (type)
        {
            case UpgradeType.Damage:
                return "УРОН\n+" + damageIncrease +
                       "\nУровень " + nextLevel;

            case UpgradeType.FireRate:
                return "СКОРОСТРЕЛЬНОСТЬ\n-" +
                       fireRateIncrease + " сек.\nУровень " + nextLevel;

            case UpgradeType.Health:
                return "ЗДОРОВЬЕ\n+" + healthIncrease +
                       " HP\nУровень " + nextLevel;

            case UpgradeType.Speed:
                return "СКОРОСТЬ ПЕРЕДВИЖЕНИЯ\n+" + speedIncrease +
                       "\nУровень " + nextLevel;

            case UpgradeType.PickupRadius:
                return "РАДИУС ПОДБОРА ОПЫТА\n+" + pickupRadiusIncrease +
                       "\nУровень " + nextLevel;

            case UpgradeType.Regeneration:
                return "РЕГЕНЕРАЦИЯ\n+" + regenerationIncrease +
                       " HP/сек.\nУровень " + nextLevel;

            case UpgradeType.Multishot:
                return "МУЛЬТИВЫСТРЕЛ\n+" + multishotIncrease +
                       " пуля\nУровень " + nextLevel;

            case UpgradeType.Piercing:
                return "ПРОБИВАНИЕ\n+" + piercingIncrease +
                       " враг\nУровень " + nextLevel;

            case UpgradeType.Vampirism:
                return "ВАМПИРИЗМ\n+" + vampirismIncrease +
                       " HP за убийство\nУровень " + nextLevel;

            case UpgradeType.Experience:
                return "УВЕЛИЧЕНИЕ ОПЫТА\n+" +
                       (experienceIncrease * 100f) +
                       "% опыта\nУровень " + nextLevel;
        }

        return "";
    }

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

            case UpgradeType.Multishot:
                if (_shooter != null)
                    _shooter.UpgradeMultishot(multishotIncrease);
                break;

            case UpgradeType.Piercing:
                if (_shooter != null)
                    _shooter.UpgradePiercing(piercingIncrease);
                break;

            case UpgradeType.Vampirism:
                if (_shooter != null)
                    _shooter.UpgradeVampirism(vampirismIncrease);
                break;

            case UpgradeType.Experience:
                if (_stats != null)
                    _stats.UpgradeExperienceGain(experienceIncrease);
                break;
        }

        upgradeLevels[type]++;

        Debug.Log(
            "Улучшение: " + type +
            ". Уровень: " + upgradeLevels[type]
        );

        // Запускаем эффект частиц
        if (_upgradeParticles != null)
        {
            _upgradeParticles.PlayEffect();
            Debug.Log("Эффект частиц запущен!");
        }

        CloseMenu();
    }

    private void CloseMenu()
    {
        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        Time.timeScale = 1f;
    }
}