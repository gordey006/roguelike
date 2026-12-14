using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [Header("Базовые характеристики (на старте игры)")]
    public float baseHealth = 10f;
    public float baseDamage = 2f;
    public float baseSpeed = 2f;

    [Header("Множители сложности")]
    public float healthGrowthPerMinute = 0.3f;
    public float damageGrowthPerMinute = 0.1f;
    public float speedGrowthPerMinute = 0.05f;
    public float maxSpeedCap = 7f;

    [Header("Ссылки для выпадения")]
    public GameObject expOrbPrefab;
    public GameObject heartPrefab;

    [Header("Шанс выпадения сердечка")]
    [Range(0f, 1f)]
    public float heartDropChance = 0.05f;

    private bool _isDead = false;

    public float CurrentHealth { get; private set; }
    public float MaxHealth { get; private set; }

    private float _currentDamage;
    private EnemyAI _ai;
    [Header("Звуки")]
    public AudioClip deathSound;

    void Start()
    {
        _ai = GetComponent<EnemyAI>();

        // Вычисляем, сколько времени прошло с начала игры (в минутах)
        float minutesPassed = Time.timeSinceLevelLoad / 60f;

        // Считаем текущие статы с учетом времени
        MaxHealth = baseHealth * (1f + healthGrowthPerMinute * minutesPassed);
        CurrentHealth = MaxHealth;

        _currentDamage = baseDamage * (1f + damageGrowthPerMinute * minutesPassed);

        float currentSpeed = baseSpeed * (1f + speedGrowthPerMinute * minutesPassed);
        currentSpeed = Mathf.Min(currentSpeed, maxSpeedCap);

        // Передаем скорость в ИИ
        if (_ai != null) _ai.moveSpeed = currentSpeed;
    }

    public void TakeDamage(float amount)
    {
        if (_isDead) return;

        CurrentHealth -= amount;

        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        if (_isDead) return;
        _isDead = true;
        // 1. Играем звук смерти
        if (deathSound != null)
        {
            // Используем PlayClipAtPoint, чтобы звук играл, даже когда враг удалится
            AudioSource.PlayClipAtPoint(deathSound, transform.position, 1f);
        }

        // 2. Выпадает сфера опыта и сердечка
        if (expOrbPrefab != null)
        {
            Instantiate(expOrbPrefab, transform.position, Quaternion.identity);
        }
        if (heartPrefab != null &&
            Random.value < heartDropChance)
        {
            Instantiate(
                heartPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        // 3. Анимация смерти
        Animator anim = GetComponent<Animator>();
        if (anim != null) anim.SetTrigger("Die");

        // 4. Отключаем физику и коллайдер
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = false;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // 5. Отключаем ИИ
        EnemyAI ai = GetComponent<EnemyAI>();
        if (ai != null) ai.enabled = false;

        // 6. Удаляем через полсекунды
        Destroy(gameObject, 0.5f);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(Mathf.RoundToInt(_currentDamage));
            }
        }
    }
}