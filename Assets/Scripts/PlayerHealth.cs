using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("UI Смерти")]
    public GameObject deathScreen;
    [Header("Здоровье")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Неуязвимость")]
    public float invincibilityDuration = 0.5f; // Полсекунды после удара нельзя получить урон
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
        if (_audioSource == null) _audioSource = gameObject.AddComponent<AudioSource>();

        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    // Вызывается из врага.
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        // Проверка на неуязвимость (если недавно получали урон, пропускаем)
        if (Time.time < _nextDamageTime) return;

        currentHealth -= damage;
        if (hurtSound != null && _audioSource != null)
            _audioSource.PlayOneShot(hurtSound);
        _nextDamageTime = Time.time + invincibilityDuration; // Включаем неуязвимость

        Debug.Log("Игрок получил урон: " + damage + ". Осталось ХП: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        // 1. Запускаем анимацию смерти
        if (animator != null) animator.SetTrigger("Die");

        // 2. Отключаем скрипт движения, чтобы он не перебивал анимацию
        Player movement = GetComponent<Player>();
        if (movement != null) movement.enabled = false;

        // 3. Отключаем стрельбу
        AutoShooter shooter = GetComponent<AutoShooter>();
        if (shooter != null) shooter.enabled = false;

        // 4. Отключаем физику и коллайдер
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;       // Это безопасно отключает физику, не ломая аниматор
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (deathScreen != null)
        {
            deathScreen.SetActive(true); // Включаем экран
            Time.timeScale = 0f;         // Останавливаем игру
        }
    }
    // Метод для увеличения максимального здоровья
    public void UpgradeMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth += amount; // Заодно лечим игрока на эту сумму
        Debug.Log("Макс. ХП увеличено! Теперь: " + maxHealth);
    }
}