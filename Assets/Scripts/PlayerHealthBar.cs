using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Image fillImage;          

    void Update()
    {
        if (playerHealth == null || fillImage == null) return;

        // Вычисляем процент здоровья от максимального
        float healthPercent = (float)playerHealth.currentHealth / playerHealth.maxHealth;
        fillImage.fillAmount = healthPercent;
    }
}