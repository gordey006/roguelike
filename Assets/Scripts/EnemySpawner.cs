using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform playerTransform;
    public GameObject enemyPrefab;

    [Header("Начальные настройки")]
    public float spawnInterval = 2f;
    public float spawnRadius = 8f;
    public float startDelay = 1f;

    [Header("Рост сложности")]
    [Tooltip("Через сколько секунд увеличивать сложность")]
    public float difficultyStepTime = 60f;

    [Tooltip("На сколько уменьшать интервал спавна")]
    public float intervalDecrease = 0.2f;

    [Tooltip("Минимальный интервал между появлениями")]
    public float minSpawnInterval = 0.8f;

    [Tooltip("Начальный максимум мобов")]
    public int startMaxEnemies = 15;

    [Tooltip("На сколько увеличивать лимит мобов")]
    public int enemiesIncreasePerStep = 10;

    [Tooltip("Максимальное количество мобов")]
    public int absoluteMaxEnemies = 75;

    private float _nextSpawnTime;
    private float _gameStartTime;

    private int _currentMaxEnemies;

    void Start()
    {
        _gameStartTime = Time.time;
        _nextSpawnTime = Time.time + startDelay;

        _currentMaxEnemies = startMaxEnemies;
    }

    void Update()
    {
        UpdateDifficulty();

        if (Time.time >= _nextSpawnTime)
        {
            SpawnEnemy();

            _nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void UpdateDifficulty()
    {
        float elapsedTime = Time.time - _gameStartTime;

        int difficultyLevel = Mathf.FloorToInt(
            elapsedTime / difficultyStepTime
        );

        spawnInterval = Mathf.Max(
            minSpawnInterval,
            2f - difficultyLevel * intervalDecrease
        );

        _currentMaxEnemies = Mathf.Min(
            absoluteMaxEnemies,
            startMaxEnemies + difficultyLevel * enemiesIncreasePerStep
        );
    }

    void SpawnEnemy()
    {
        if (playerTransform == null || enemyPrefab == null)
            return;

        // Проверяем количество существующих мобов
        int currentEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;

        if (currentEnemies >= _currentMaxEnemies)
            return;

        // Случайная позиция вокруг игрока
        float angle = Random.Range(0f, 360f);
        float rad = angle * Mathf.Deg2Rad;

        Vector3 spawnPos = new Vector3(
            playerTransform.position.x + Mathf.Cos(rad) * spawnRadius,
            playerTransform.position.y + Mathf.Sin(rad) * spawnRadius,
            0f
        );

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }

    private void OnDrawGizmosSelected()
    {
        if (playerTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(
                playerTransform.position,
                spawnRadius
            );
        }
    }
}