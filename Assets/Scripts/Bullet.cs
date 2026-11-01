using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 15f;
    private Rigidbody2D _rb;
    private int _damage = 1;


    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        Vector2 direction = transform.right;

        _rb.linearVelocity = direction * speed;
    }

    public void SetDamage(int amount)
    {
        _damage = amount;
    }

    // Пуля исчезает при столкновении
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Если попали во врага
        if (collision.CompareTag("Enemy"))
        {
            EnemyStats enemy = collision.GetComponent<EnemyStats>();
            if (enemy != null)
            {   
                enemy.TakeDamage(_damage);
            }
            Destroy(gameObject);
        }
    }

    // Удаляем пулю через 3 секунды, чтобы не засорять память
    void OnEnable()
    {
        Destroy(gameObject, 3f);
    }
}