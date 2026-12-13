using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [HideInInspector] public float moveSpeed; // Сюда EnemyStats будет записывать скорость

    private Transform _player;
    private Rigidbody2D _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            _player = playerObj.transform;
        }
    }

    void FixedUpdate()
    {
        if (_player == null) return;

        Vector2 direction = (_player.position - transform.position).normalized;

        _rb.linearVelocity = direction * moveSpeed;
    }
}