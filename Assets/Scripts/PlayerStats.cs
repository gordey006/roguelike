using UnityEngine;
using UnityEngine.UI; 

public class PlayerStats : MonoBehaviour
{
    [Header("Опыт и Уровни")]
    public int currentLevel = 1;
    public float currentExp = 0;
    public float expToNextLevel = 50;

    [Header("Радиус подбора опыта")]
    public float pickupRadius = 1f;

    [Header("UI Ссылки")]
    public Image expBarFill;

    [Header("Меню улучшений")]
    public UpgradeManager upgradeManager;

    [Header("Множитель опыта")]
    public float experienceMultiplier = 1f;

    void Start()
    {
        UpdateExpBar();
    }

    public void AddExperience(float amount)
    {
        amount *= experienceMultiplier;
        currentExp += amount;

        // Проверка на повышение уровня
        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }

        UpdateExpBar();
    }

    void LevelUp()
    {
        currentLevel++;
        currentExp -= expToNextLevel; // Забираем опыт, который потратили на уровень
        expToNextLevel *= 1.2f; // Каждый следующий уровень требует больше опыта

        Debug.Log("Уровень повышен. Теперь уровень: " + currentLevel);
        
        // Вызываем меню улучшений
        if (upgradeManager != null)
        {
            upgradeManager.OpenMenu();
        }
    }

    void UpdateExpBar()
    {
        if (expBarFill != null)
        {
            // Считаем процент от 0 до 1
            float percent = currentExp / expToNextLevel;
            expBarFill.fillAmount = Mathf.Clamp01(percent);
        }
    }

    // Увеличение радиуса подбора опыта
    public void UpgradePickupRadius(float amount)
    {
        pickupRadius += amount;

        Debug.Log("Радиус подбора увеличен! Теперь: " + pickupRadius);
    }  

    // Увеличение получаемого опыта
    public void UpgradeExperienceGain(float amount)
    {
        experienceMultiplier += amount;

        Debug.Log(
            "Множитель опыта увеличен: "
            + experienceMultiplier
        );
    }
}   