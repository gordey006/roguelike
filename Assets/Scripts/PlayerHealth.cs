using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("UI Смерти")]
    public GameObject deathScreen;

    [Header("Здоровье")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Регенерация")]
    public float regenerationPerSecond = 0f;

    private float _regenerationAccumulator = 0f;

    [Header("Неуязвимость")]
    public float invincibilityDuration = 0.5f;
    private float _nextDamageTime = 0f;

    [Header("Ссылки")]
    private Animator animator;
    private bool isDead = false;

    [Header("Звуки")]
    public AudioClip hurtSound;
    private AudioSource _audioSource;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();

        if (_audioSource == null)
            _audioSource = gameObject.AddComponent<AudioSource>();

        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        if (Time.time < _nextDamageTime) return;

        currentHealth -= damage;

        if (hurtSound != null && _audioSource != null)
            _audioSource.PlayOneShot(hurtSound);

        _nextDamageTime = Time.time + invincibilityDuration;

        Debug.Log("Игрок получил урон: " + damage +
                  ". Осталось ХП: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (animator != null)
            animator.SetTrigger("Die");

        Player movement = GetComponent<Player>();

        if (movement != null)
            movement.enabled = false;

        AutoShooter shooter = GetComponent<AutoShooter>();

        if (shooter != null)
            shooter.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
            col.enabled = false;

        if (deathScreen != null)
        {
            deathScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    // Увеличение максимального здоровья
    public void UpgradeMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth += amount;

        Debug.Log("Макс. ХП увеличено. Теперь: " + maxHealth);
    }

    // Восстановление здоровья
    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth += amount;

        currentHealth = Mathf.Min(currentHealth, maxHealth);

        Debug.Log("Игрок восстановил " + amount +
                  " HP. Текущее здоровье: " + currentHealth);
    }

    void Update()
    {
        if (isDead) return;

        if (regenerationPerSecond <= 0f) return;

        if (currentHealth >= maxHealth)
        {
            _regenerationAccumulator = 0f;
            return;
        }

        // Накапливаем восстановление здоровья
        _regenerationAccumulator += regenerationPerSecond * Time.deltaTime;

        int healAmount = Mathf.FloorToInt(_regenerationAccumulator);

        if (healAmount > 0)
        {
            currentHealth = Mathf.Min(
                currentHealth + healAmount,
                maxHealth
            );

            _regenerationAccumulator -= healAmount;
        }
    }

    // Улучшение регенерации
    public void UpgradeRegeneration(float amount)
    {
        regenerationPerSecond += amount;

        Debug.Log(
            "Регенерация увеличена! Теперь: " +
            regenerationPerSecond + " HP/сек."
        );
    }
}