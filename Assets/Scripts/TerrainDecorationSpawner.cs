using UnityEngine;
using System.Collections.Generic;

public class TerrainDecorationSpawner : MonoBehaviour
{
    [Header("Префаб декорации")]
    public GameObject decorationPrefab;

    [Header("Спрайты травы")]
    public Sprite[] grassSprites;

    [Header("Спрайты камней")]
    public Sprite[] rockSprites;

    [Header("Количество декораций на тайл")]
    public int minDecorations = 0;
    public int maxDecorations = 3;

    [Header("Вероятность появления травы")]
    [Range(0f, 1f)]
    public float grassChance = 0.7f;

    [Header("Размер декораций")]
    public float minScale = 1.5f;
    public float maxScale = 3f;

    [Header("Настройки расположения")]
    public float tileSize = 1f;
    [Range(0f, 0.45f)]
    public float tileMargin = 0.15f;

    [Header("Отображение")]
    public int sortingOrder = -90;

    [Header("Генерация")]
    public int decorationSeed = 12345;

    // Пул объектов
    private List<GameObject> _pool = new List<GameObject>();

    // Декорации, принадлежащие каждому тайлу
    private Dictionary<Vector2Int, List<GameObject>> _activeDecorations =
        new Dictionary<Vector2Int, List<GameObject>>();

    private void OnEnable()
    {
        TerrainChunkManager.OnTileLoaded += GenerateDecorations;
        TerrainChunkManager.OnTileUnloaded += RemoveDecorations;
    }

    private void OnDisable()
    {
        TerrainChunkManager.OnTileLoaded -= GenerateDecorations;
        TerrainChunkManager.OnTileUnloaded -= RemoveDecorations;
    }

    // Создание декораций на новом тайле
    private void GenerateDecorations(Vector2Int tilePos)
    {
        if (decorationPrefab == null) return;

        if (_activeDecorations.ContainsKey(tilePos)) return;

        List<GameObject> decorations = new List<GameObject>();

        // Создаем генератор со случайностью, зависящей от координат тайла
        System.Random random = new System.Random(
            GetTileSeed(tilePos)
        );

        int count = random.Next(minDecorations, maxDecorations + 1);

        for (int i = 0; i < count; i++)
        {
            Sprite selectedSprite = GetRandomSprite(random);

            if (selectedSprite == null) continue;

            GameObject obj = GetFromPool();

            float offsetX = (float)random.NextDouble();
            float offsetY = (float)random.NextDouble();

            offsetX = Mathf.Lerp(
                -tileSize / 2f + tileMargin,
                tileSize / 2f - tileMargin,
                offsetX
            );

            offsetY = Mathf.Lerp(
                -tileSize / 2f + tileMargin,
                tileSize / 2f - tileMargin,
                offsetY
            );

            Vector3 position = new Vector3(
                tilePos.x * tileSize + offsetX,
                tilePos.y * tileSize + offsetY,
                0f
            );

            obj.transform.position = position;

            float scale = Mathf.Lerp(
                minScale,
                maxScale,
                (float)random.NextDouble()
            );

            obj.transform.localScale = Vector3.one * scale;

            obj.transform.rotation = Quaternion.identity;

            SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();

            if (sr != null)
            {
                sr.sprite = selectedSprite;
                sr.sortingOrder = sortingOrder;
                sr.color = Color.white;
            }

            obj.SetActive(true);

            decorations.Add(obj);
        }

        _activeDecorations.Add(tilePos, decorations);
    }

    // Выбор случайного спрайта
    private Sprite GetRandomSprite(System.Random random)
    {
        bool chooseGrass = random.NextDouble() < grassChance;

        Sprite[] selectedArray = chooseGrass ? grassSprites : rockSprites;

        // Если выбранная группа пустая, пробуем другую
        if (selectedArray == null || selectedArray.Length == 0)
        {
            selectedArray = chooseGrass ? rockSprites : grassSprites;
        }

        if (selectedArray == null || selectedArray.Length == 0)
            return null;

        int index = random.Next(0, selectedArray.Length);

        return selectedArray[index];
    }

    // Получение уникального сида для каждого тайла
    private int GetTileSeed(Vector2Int pos)
    {
        unchecked
        {
            return decorationSeed
                ^ (pos.x * 73856093)
                ^ (pos.y * 19349663);
        }
    }

    // Получение объекта из пула
    private GameObject GetFromPool()
    {
        if (_pool.Count > 0)
        {
            GameObject obj = _pool[_pool.Count - 1];

            _pool.RemoveAt(_pool.Count - 1);

            return obj;
        }

        return Instantiate(decorationPrefab, transform);
    }

    // Удаление декораций при выгрузке тайла
    private void RemoveDecorations(Vector2Int tilePos)
    {
        if (!_activeDecorations.ContainsKey(tilePos))
            return;

        List<GameObject> decorations = _activeDecorations[tilePos];

        foreach (GameObject obj in decorations)
        {
            obj.SetActive(false);
            _pool.Add(obj);
        }

        _activeDecorations.Remove(tilePos);
    }
}