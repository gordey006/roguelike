using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public Image fillImage;

    private EnemyStats _stats;

    void Start()
    {
        _stats = GetComponentInParent<EnemyStats>();
    }

    void Update()
    {
        if (_stats == null || fillImage == null)
            return;

        // Если враг умер — сразу скрываем полоску
        if (_stats.CurrentHealth <= 0)
        {
            gameObject.SetActive(false);
            return;
        }

        // Обновляем здоровье
        float percent = _stats.CurrentHealth / _stats.MaxHealth;

        fillImage.fillAmount = Mathf.Clamp01(percent);

        // Поворачиваем полоску к камере
        if (Camera.main != null)
        {
            transform.rotation = Camera.main.transform.rotation;
        }
    }
}