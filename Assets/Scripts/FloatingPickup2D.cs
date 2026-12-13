using UnityEngine;

namespace FloatingPickups2D
{
    [DisallowMultipleComponent]
    public class FloatingPickup2D : MonoBehaviour
    {
        [Header("Bobbing")]
        [SerializeField] private float bobAmplitude = 0.06f;
        [SerializeField] private float bobFrequency = 0.85f;
        [SerializeField] private bool randomizePhase = true;

        [Header("Rotation")]
        [SerializeField] private bool enableSway = false;
        [SerializeField] private float swayAngle = 4f;
        [SerializeField] private float swayFrequency = 0.65f;
        [SerializeField] private bool enableSpin = false;
        [SerializeField] private float spinSpeed = 90f;

        [Header("Scale Pulse")]
        [SerializeField] private bool enableScalePulse = true;
        [SerializeField] private float scaleAmplitude = 0.03f;
        [SerializeField] private float scaleFrequency = 0.9f;

        [Header("Притягивание к игроку")]
        [SerializeField] private bool enableAttraction = true;
        [SerializeField] private float attractionRadius = 1.5f;
        [SerializeField] private float attractionSpeed = 5f;
        [SerializeField] private float collectDistance = 0.2f;

        [Header("Лечение")]
        [SerializeField] private int healAmount = 25;

        [Header("Звук")]
        [SerializeField] private AudioClip pickupSound;
        [SerializeField] private float soundVolume = 0.5f;

        [Header("Runtime")]
        [SerializeField] private bool ignoreTimeScale = false;

        // Внутренние переменные
        private Vector3 baseLocalPos;
        private Vector3 baseLocalScale;
        private float baseZRotation;
        private float phaseOffset;
        private float startTime;

        private Transform player;
        private PlayerHealth playerHealth;

        private bool isAttracted = false;
        private bool isCollected = false;

        private void Awake()
        {
            CaptureBaseTransform();

            phaseOffset = randomizePhase
                ? Random.Range(0f, Mathf.PI * 2f)
                : 0f;

            startTime = GetTime();

            FindPlayer();
        }

        private void OnEnable()
        {
            CaptureBaseTransform();
            startTime = GetTime();

            isAttracted = false;
            isCollected = false;

            FindPlayer();
        }

        private void FindPlayer()
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
                playerHealth = playerObject.GetComponent<PlayerHealth>();
            }
        }

        private void Update()
        {
            if (isCollected) return;

            float t = GetTime() - startTime;

            // Если игрок не найден, продолжаем обычную анимацию
            if (player == null || playerHealth == null)
            {
                AnimatePickup(t);
                return;
            }

            // Проверяем, жив ли игрок
            if (playerHealth.currentHealth <= 0)
            {
                isAttracted = false;
                AnimatePickup(t);
                return;
            }

            // Проверяем, есть ли необходимость в лечении
            bool needsHealing =
                playerHealth.currentHealth < playerHealth.maxHealth;

            // Если здоровье полное, не притягиваем сердечко
            if (!needsHealing)
            {
                isAttracted = false;
                AnimatePickup(t);
                return;
            }

            float distance = Vector2.Distance(
                transform.position,
                player.position
            );

            // Начинаем притягивание при приближении игрока
            if (enableAttraction &&
                distance <= attractionRadius)
            {
                isAttracted = true;
            }

            // Если сердечко притягивается
            if (isAttracted)
            {
                // Проверяем расстояние до игрока
                if (distance <= collectDistance)
                {
                    Collect();
                    return;
                }

                // Двигаем сердечко к игроку
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    player.position,
                    attractionSpeed * Time.deltaTime
                );

                // Отключаем обычную анимацию во время полёта
                return;
            }

            // Обычная анимация парения
            AnimatePickup(t);
        }

        // Анимация парения и пульсации
        private void AnimatePickup(float t)
        {
            float bob =
                Mathf.Sin(
                    (t * bobFrequency * Mathf.PI * 2f) + phaseOffset
                ) * bobAmplitude;

            Vector3 pos = baseLocalPos;
            pos.y += bob;

            transform.localPosition = pos;

            float zRot = baseZRotation;

            if (enableSway)
            {
                zRot += Mathf.Sin(
                    (t * swayFrequency * Mathf.PI * 2f) + phaseOffset
                ) * swayAngle;
            }

            if (enableSpin)
            {
                zRot += t * spinSpeed;
            }

            transform.localRotation =
                Quaternion.Euler(0f, 0f, zRot);

            if (enableScalePulse)
            {
                float pulse =
                    Mathf.Sin(
                        (t * scaleFrequency * Mathf.PI * 2f) + phaseOffset
                    ) * scaleAmplitude;

                transform.localScale =
                    baseLocalScale * (1f + pulse);
            }
            else
            {
                transform.localScale = baseLocalScale;
            }
        }

        // Подбор сердечка
        private void Collect()
        {
            if (isCollected) return;

            if (playerHealth == null) return;

            if (playerHealth.currentHealth >= playerHealth.maxHealth)
                return;

            isCollected = true;

            // Восстанавливаем здоровье
            playerHealth.Heal(healAmount);

            // Проигрываем звук подбора
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    pickupSound,
                    transform.position,
                    soundVolume
                );
            }

            // Удаляем сердечко
            Destroy(gameObject);
        }

        private void CaptureBaseTransform()
        {
            baseLocalPos = transform.localPosition;
            baseLocalScale = transform.localScale;
            baseZRotation = transform.localEulerAngles.z;
        }

        private float GetTime()
        {
            return ignoreTimeScale
                ? Time.unscaledTime
                : Time.time;
        }

        public void SetDefaultsGentle()
        {
            bobAmplitude = 0.06f;
            bobFrequency = 0.85f;
            enableSway = false;
            enableSpin = false;
            enableScalePulse = true;
        }
    }
}