using UnityEngine;
using System.Collections.Generic;

public class TerrainChunkManager : MonoBehaviour
{
    // События загрузки и выгрузки тайлов
    public static event System.Action<Vector2Int> OnTileLoaded;
    public static event System.Action<Vector2Int> OnTileUnloaded;

    [Header("Ссылки")]
    [Tooltip("Трансформ игрока (персонажа)")]
    public Transform player;

    [Tooltip("Префаб тайла. Должен содержать SpriteRenderer")]
    public GameObject tilePrefab;

    [Header("Настройки ландшафта")]
    [Tooltip("Доступные спрайты ландшафта. Могут повторяться.")]
    public Sprite[] availableSprites;

    [Tooltip("Радиус видимости в тайлах. 4 = сетка 9x9 вокруг игрока")]
    public int viewRadius = 4;

    [Tooltip("Размер одного тайла в юнитах")]
    public float tileSize = 1f;

    [Tooltip("Размер пула. Должен быть >= (viewRadius*2+1)^2. С запасом лучше.")]
    public int poolSize = 200;

    [Header("Генерация (опционально)")]
    [Tooltip("Использовать случайный выбор спрайта вместо сида шума")]
    public bool useRandomSprites = true;

    [Tooltip("Seed для детерминированной генерации")]
    public int worldSeed = 12345;

    [Tooltip("Масштаб шума")]
    public float noiseScale = 0.1f;

    // Внутреннее состояние
    private List<GameObject> _pool = new List<GameObject>();

    private Dictionary<Vector2Int, GameObject> _activeTiles =
        new Dictionary<Vector2Int, GameObject>();

    private Vector2Int _lastPlayerTile;
    private bool _initialized = false;

    void Start()
    {
        if (player == null || tilePrefab == null)
        {
            Debug.LogError("[TerrainChunkManager] Не задан player или tilePrefab!");
            enabled = false;
            return;
        }

        // Создаём пул заранее
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(tilePrefab, transform);
            obj.SetActive(false);
            _pool.Add(obj);
        }

        _lastPlayerTile = GetPlayerTile();

        RefreshTiles();

        _initialized = true;
    }

    void Update()
    {
        if (!_initialized) return;

        Vector2Int currentTile = GetPlayerTile();

        if (currentTile != _lastPlayerTile)
        {
            _lastPlayerTile = currentTile;
            RefreshTiles();
        }
    }

    // Возвращает тайл-координату игрока
    private Vector2Int GetPlayerTile()
    {
        return new Vector2Int(
            Mathf.RoundToInt(player.position.x / tileSize),
            Mathf.RoundToInt(player.position.y / tileSize)
        );
    }

    // Обновляет видимые тайлы
    private void RefreshTiles()
    {
        // 1. Убираем тайлы за пределами радиуса
        List<Vector2Int> toRemove = new List<Vector2Int>();

        foreach (var kvp in _activeTiles)
        {
            if (Mathf.Abs(kvp.Key.x - _lastPlayerTile.x) > viewRadius ||
                Mathf.Abs(kvp.Key.y - _lastPlayerTile.y) > viewRadius)
            {
                toRemove.Add(kvp.Key);
            }
        }

        foreach (var key in toRemove)
        {
            // Сообщаем генератору декораций об удалении тайла
            OnTileUnloaded?.Invoke(key);

            GameObject obj = _activeTiles[key];

            obj.SetActive(false);
            _pool.Add(obj);

            _activeTiles.Remove(key);
        }

        // 2. Добавляем новые тайлы
        for (int x = -viewRadius; x <= viewRadius; x++)
        {
            for (int y = -viewRadius; y <= viewRadius; y++)
            {
                Vector2Int tilePos = new Vector2Int(
                    _lastPlayerTile.x + x,
                    _lastPlayerTile.y + y
                );

                if (_activeTiles.ContainsKey(tilePos))
                    continue;

                GameObject tile = GetFromPool();

                if (tile == null)
                    continue;

                // Устанавливаем позицию
                tile.transform.position = new Vector3(
                    tilePos.x * tileSize,
                    tilePos.y * tileSize,
                    0f
                );

                // Настраиваем спрайт
                SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();

                if (sr != null)
                {
                    sr.sprite = GetSpriteForTile(tilePos);
                    sr.sortingOrder = -100;
                }

                tile.SetActive(true);

                _activeTiles.Add(tilePos, tile);

                // Сообщаем генератору декораций о появлении тайла
                OnTileLoaded?.Invoke(tilePos);
            }
        }
    }

    // Берёт свободный объект из пула
    private GameObject GetFromPool()
    {
        if (_pool.Count > 0)
        {
            GameObject obj = _pool[0];
            _pool.RemoveAt(0);

            return obj;
        }

        // Если пул закончился — создаём новый
        Debug.LogWarning("[TerrainChunkManager] Пул пуст! Создаю новый объект.");

        GameObject newObj = Instantiate(tilePrefab, transform);
        newObj.SetActive(false);

        return newObj;
    }

    // Выбор спрайта для тайла
    private Sprite GetSpriteForTile(Vector2Int pos)
    {
        if (availableSprites == null || availableSprites.Length == 0)
            return null;

        int index;

        if (useRandomSprites)
        {
            // Детерминированный псевдослучайный выбор
            unchecked
            {
                int hash = pos.x * 73856093 ^ pos.y * 19349663 ^ worldSeed;
                index = Mathf.Abs(hash) % availableSprites.Length;
            }
        }
        else
        {
            // Генерация через шум Перлина
            float noise = Mathf.PerlinNoise(
                (pos.x + worldSeed) * noiseScale,
                (pos.y + worldSeed) * noiseScale
            );

            index = Mathf.Clamp(
                Mathf.FloorToInt(noise * availableSprites.Length),
                0,
                availableSprites.Length - 1
            );
        }

        return availableSprites[index];
    }
}