using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AutoShooter : MonoBehaviour
{
    [Header("Звуки")]
    public AudioClip shootSound;
    private AudioSource _audioSource;

    [Header("Настройки стрельбы")]
    public float fireRate = 0.5f;
    public float bulletSpeed = 15f;
    public int damage = 1;
    public float detectionRadius = 10f;

    [Header("Мультивыстрел")]
    public int additionalBullets = 0;
    public float intervalBetweenBurstShots = 0.15f;

    [Header("Пробивание")]
    public int piercingBonus = 0;

    [Header("Вампиризм")]
    public int vampirismHealPerKill = 0;

    [Header("Ссылки")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public LayerMask enemyLayer;

    private float _nextFireTime = 0f;
    private bool _isBursting = false;

    private PlayerHealth _playerHealth;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();

        if (_audioSource == null)
            _audioSource = gameObject.AddComponent<AudioSource>();

        _playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (_isBursting || Time.time < _nextFireTime)
            return;

        Transform target = FindClosestEnemy();

        if (target != null)
            StartCoroutine(ShootBurst());
    }

    // Поиск ближайшего врага
    private Transform FindClosestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            detectionRadius,
            enemyLayer
        );

        Transform closestEnemy = null;
        float minDistance = Mathf.Infinity;

        HashSet<EnemyStats> checkedEnemies = new HashSet<EnemyStats>();

        foreach (Collider2D enemyCollider in enemies)
        {
            EnemyStats enemyStats =
                enemyCollider.GetComponentInParent<EnemyStats>();

            if (enemyStats == null || !checkedEnemies.Add(enemyStats))
                continue;

            if (enemyStats.CurrentHealth <= 0)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemyStats.transform.position
            );

            if (distance < minDistance)
            {
                minDistance = distance;
                closestEnemy = enemyStats.transform;
            }
        }

        return closestEnemy;
    }

    // Последовательная очередь выстрелов
    private IEnumerator ShootBurst()
    {
        _isBursting = true;

        int bulletCount = 1 + additionalBullets;

        for (int i = 0; i < bulletCount; i++)
        {
            Transform target = FindClosestEnemy();

            if (target == null)
                break;

            ShootSingleBullet(target);

            if (i < bulletCount - 1)
            {
                yield return new WaitForSeconds(
                    Mathf.Max(0.01f, intervalBetweenBurstShots)
                );
            }
        }

        _isBursting = false;
        _nextFireTime = Time.time + Mathf.Max(0.05f, fireRate);
    }

    // Создание одной пули
    private void ShootSingleBullet(Transform target)
    {
        if (bulletPrefab == null || target == null)
            return;

        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : transform.position;

        Vector2 direction = (
            (Vector2)target.position -
            (Vector2)spawnPosition
        ).normalized;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.Euler(0, 0, angle)
        );

        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.SetDamage(damage);
            bulletScript.SetPiercing(piercingBonus);
            bulletScript.SetVampirism(
                _playerHealth,
                vampirismHealPerKill
            );
        }

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
            rb.linearVelocity = direction * bulletSpeed;

        if (shootSound != null && _audioSource != null)
            _audioSource.PlayOneShot(shootSound);

        Destroy(bullet, 3f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }

    // Улучшение урона
    public void UpgradeDamage(float amount)
    {
        damage += Mathf.RoundToInt(amount);
        Debug.Log("Урон увеличен: " + damage);
    }

    // Улучшение скорострельности
    public void UpgradeFireRate(float amount)
    {
        fireRate = Mathf.Max(0.05f, fireRate - amount);
        Debug.Log("Скорострельность: " + fireRate);
    }

    // Мультивыстрел
    public void UpgradeMultishot(int amount)
    {
        additionalBullets += amount;
        Debug.Log("Дополнительных пуль: " + additionalBullets);
    }

    // Пробивание
    public void UpgradePiercing(int amount)
    {
        piercingBonus += amount;
        Debug.Log("Пробивание: " + piercingBonus);
    }

    // Вампиризм
    public void UpgradeVampirism(int amount)
    {
        vampirismHealPerKill += amount;
        Debug.Log("Вампиризм: " + vampirismHealPerKill);
    }
}