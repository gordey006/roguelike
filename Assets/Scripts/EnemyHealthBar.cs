using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public Image fillImage;
    private EnemyStats _stats;

    void Start()
    {
        // Ищем скрипт EnemyStats на родительском объекте
        _stats = GetComponentInParent<EnemyStats>();
    }

    void Update()
    {
        if (_stats == null || fillImage == null) return;

        // Считаем процент здоровья (от 0 до 1)
        float percent = _stats.CurrentHealth / _stats.MaxHealth;
        fillImage.fillAmount = Mathf.Clamp01(percent);

        // Поворачиваем бар лицом к камере
        transform.rotation = Camera.main.transform.rotation;
    }
}