using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform playerTransform;
    public GameObject enemyPrefab;

    [Header("Настройки спавна")]
    [Tooltip("Как часто спавнить врага (в секундах)")]
    public float spawnInterval = 2f;

    [Tooltip("Радиус спавна вокруг игрока (в юнитах)")]
    public float spawnRadius = 8f;

    [Tooltip("Начальная задержка перед первым спавном")]
    public float startDelay = 1f;

    private float _nextSpawnTime;

    void Start()
    {
        // Первый спавн произойдет через startDelay секунд
        _nextSpawnTime = Time.time + startDelay;
    }

    void Update()
    {
        // Если наступило время спавна
        if (Time.time >= _nextSpawnTime)
        {
            SpawnEnemy();
            // Ставим следующее время спавна
            _nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        if (playerTransform == null || enemyPrefab == null) return;

        // Выбираем случайный угол по кругу
        float angle = Random.Range(0f, 360f);
        // Переводим угол в радианы
        float rad = angle * Mathf.Deg2Rad;

        // Вычисляем позицию на окружности вокруг игрока
        Vector3 spawnPos = new Vector3(
            playerTransform.position.x + Mathf.Cos(rad) * spawnRadius,
            playerTransform.position.y + Mathf.Sin(rad) * spawnRadius,
            0f
        );

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }

    // Рисует круг радиуса спавна в редакторе, чтобы ты видел, где они появляются
    private void OnDrawGizmosSelected()
    {
        if (playerTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(playerTransform.position, spawnRadius);
        }
    }
}