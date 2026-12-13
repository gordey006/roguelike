using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    [Header("Звуки")]
    public AudioClip shootSound;
    private AudioSource _audioSource;

    [Header("Настройки стрельбы")]
    [Tooltip("Интервал между выстрелами в секундах")]
    public float fireRate = 0.5f;

    [Tooltip("Скорость полёта пули")]
    public float bulletSpeed = 15f;

    [Tooltip("Урон пули")]
    public int damage = 1;

    [Tooltip("Радиус, в котором оружие ищет врагов")]
    public float detectionRadius = 5f;

    [Header("Ссылки")]
    [Tooltip("Префаб пули")]
    public GameObject bulletPrefab;

    [Tooltip("Точка спавна пули (дуло). Если пусто — спавн будет из центра игрока.")]
    public Transform firePoint;

    [Tooltip("Слой, на котором находятся враги (настрой в инспекторе!)")]
    public LayerMask enemyLayer;

    private float _nextFireTime = 0f;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null) _audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        // Если пришло время стрелять
        if (Time.time >= _nextFireTime)
        {
            Transform target = FindClosestEnemy();

            // Если враг найден — стреляем
            if (target != null)
            {
                Shoot(target);
                _nextFireTime = Time.time + fireRate;
            }
        }
    }

    // Ищет ближайшего врага в радиусе
    private Transform FindClosestEnemy()
    {
        // Находим всех врагов на указанном слое в радиусе
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, detectionRadius, enemyLayer);

        Transform closestEnemy = null;
        float minDistance = Mathf.Infinity;
        Vector2 currentPos = transform.position;

        foreach (Collider2D enemy in enemies)
        {
            float distance = Vector2.Distance(currentPos, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestEnemy = enemy.transform;
            }
        }

        return closestEnemy;
    }

    // Стреляет в сторону цели
    private void Shoot(Transform target)
    {
        if (bulletPrefab == null) return;

        // Определяем точку спавна
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;

        // Вычисляем направление на врага
        Vector2 direction = (target.position - spawnPos).normalized;

        // Вычисляем угол поворота для пули
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Создаём пулю
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.Euler(0, 0, angle));
        if (shootSound != null) _audioSource.PlayOneShot(shootSound);

        // Задаём скорость пуле
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * bulletSpeed;
        }

        //Передаём урон пуле
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null) bulletScript.SetDamage(damage);

        // Если пуля должна уничтожаться сама через время (чтобы не засорять память)
        Destroy(bullet, 3f);
    }

    // Рисует круг радиуса поиска в редакторе, чтобы его было видно
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
    // Метод для увеличения урона
    public void UpgradeDamage(float amount)
    {
        damage += Mathf.RoundToInt(amount);
        Debug.Log("Урон увеличен! Теперь: " + damage);
    }

    // Метод для увеличения скорострельности (уменьшаем fireRate)
    public void UpgradeFireRate(float amount)
    {
        fireRate -= amount; 

    }
}