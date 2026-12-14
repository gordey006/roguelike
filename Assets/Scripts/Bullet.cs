using UnityEngine;
using System.Collections.Generic;

public class Bullet : MonoBehaviour
{
    public float speed = 15f;

    private Rigidbody2D _rb;
    private int _damage = 1;

    private int _maxTargets = 1;
    private int _hitTargets = 0;

    private PlayerHealth _playerHealth;
    private int _vampirismHeal = 0;

    private HashSet<EnemyStats> _hitEnemies =
        new HashSet<EnemyStats>();

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        if (_rb != null)
        {
            Vector2 direction = transform.right;
            _rb.linearVelocity = direction * speed;
        }
    }

    public void SetDamage(int amount)
    {
        _damage = amount;
    }

    // Настройка пробивания
    public void SetPiercing(int additionalTargets)
    {
        _maxTargets = 1 + additionalTargets;
    }

    // Настройка вампиризма
    public void SetVampirism(
        PlayerHealth health,
        int healAmount
    )
    {
        _playerHealth = health;
        _vampirismHeal = healAmount;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyStats enemy =
            collision.GetComponentInParent<EnemyStats>();

        if (enemy == null) return;

        // Не учитываем повторное столкновение с тем же врагом
        if (_hitEnemies.Contains(enemy)) return;

        _hitEnemies.Add(enemy);

        float healthBefore = enemy.CurrentHealth;

        enemy.TakeDamage(_damage);

        // Проверяем, убила ли именно эта пуля врага
        if (healthBefore > 0 && enemy.CurrentHealth <= 0)
        {
            if (_playerHealth != null && _vampirismHeal > 0)
            {
                _playerHealth.Heal(_vampirismHeal);
            }
        }

        _hitTargets++;

        // Если лимит поражённых врагов достигнут — уничтожаем пулю
        if (_hitTargets >= _maxTargets)
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        Destroy(gameObject, 3f);
    }
}