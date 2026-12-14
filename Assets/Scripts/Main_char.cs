using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed;
    private Rigidbody2D _rigidbody2D;
    private Animator _animator;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    void Start()
    {

    }

    void Update()
    {
        Move();
        Animation();
    }

    void Move()
    {
        float hor = Input.GetAxisRaw("Horizontal");
        float ver = Input.GetAxisRaw("Vertical");

        _rigidbody2D.linearVelocity =
            new Vector2(hor, ver).normalized * speed;
    }

    void Animation()
    {
        // Если игрок умер, ничего не делаем
        if (!enabled) return;

        if (_rigidbody2D.linearVelocity == Vector2.zero)
        {
            _animator.SetBool("Run", false);
        }
        else
        {
            _animator.SetBool("Run", true);
        }
    }

    // Улучшение скорости передвижения
    public void UpgradeSpeed(float amount)
    {
        speed += amount;

        Debug.Log("Скорость увеличена! Теперь: " + speed);
    }
}