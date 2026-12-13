using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UISoundManager : MonoBehaviour
{
    public float soundVolume = 0.1f;
    public static UISoundManager Instance;
    public AudioClip clickSound;
    private AudioSource _audioSource;

    void Awake()
    {
        //если объект уже есть, удаляем только скрипт, чтобы не убить кнопку
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(this);
            return;
        }

        // Настраиваем AudioSource
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null) _audioSource = gameObject.AddComponent<AudioSource>();

        _audioSource.playOnAwake = false;
        _audioSource.spatialBlend = 0f;
        _audioSource.ignoreListenerPause = true; // звук работает даже при Time.timeScale = 0

        // Подписываемся на событие загрузки сцен
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        // Отписываемся, чтобы не было утечек
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Вызывается каждый раз при загрузке новой сцены (и меню, и игры)
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Ждем один кадр, чтобы кнопки успели создаться, и подписываем их
        Invoke(nameof(SubscribeAllButtons), 0.1f);
    }

    // Подписывает все кнопки на текущей сцене
    void SubscribeAllButtons()
    {
        Button[] allButtons = FindObjectsOfType<Button>(true); // true = искать и выключенные
        foreach (Button btn in allButtons)
        {
            btn.onClick.RemoveListener(PlayClickSound); // Убираем старые подписки
            btn.onClick.AddListener(PlayClickSound);    // Добавляем новую
        }
    }

    // Сам метод проигрывания звука
    public void PlayClickSound()
    {
        if (clickSound != null && _audioSource != null)
        {
            // Останавливаем предыдущий звук, чтобы он не перебивал сам себя
            _audioSource.Stop();
            _audioSource.PlayOneShot(clickSound);
        }
    }
}