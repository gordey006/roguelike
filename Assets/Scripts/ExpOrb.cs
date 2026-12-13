using UnityEngine;

public class ExpOrb : MonoBehaviour
{
    public int expValue = 10;
    public float moveSpeed = 5f;
    
    [Header("Звук")]
    public AudioClip pickupSound;
    public float soundVolume = 0.5f;

    private Transform _player;
    private PlayerStats _playerStats;
    private bool _isCollected = false;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null)
        {
            _player = p.transform;
            _playerStats = p.GetComponent<PlayerStats>();
        }
    }

    void Update()
    {
        if (_isCollected || _player == null) return;

        float distance = Vector2.Distance(transform.position, _player.position);
        
        // Получаем текущий радиус подбора
        float radius = _playerStats != null
            ? _playerStats.pickupRadius
            : 1f;

        // Если игрок находится в радиусе, сфера начинает лететь к нему
        if (distance < radius)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                _player.position,
                moveSpeed * Time.deltaTime
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (_isCollected) return;
        _isCollected = true;

        // 1. Начисляем опыт
        PlayerStats stats = FindObjectOfType<PlayerStats>();
        if (stats != null)
        {
            stats.AddExperience(expValue);
        }

        // 2. Играем звук подбора (через PlayClipAtPoint, чтобы звук не оборвался при удалении сферы)
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, soundVolume);
        }

        // 3. Удаляем сферу
        Destroy(gameObject);
    }
}