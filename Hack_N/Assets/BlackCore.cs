using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BlackCore : MonoBehaviour
{
    [Header("Core Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [Header("UI - HP Bar Setup")]
    [SerializeField] private GameObject bossHPBarObject;
    [SerializeField] private Slider bossHPBarSlider;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 1f;
    private Transform playerTransform;

    [Header("Normal Bullet Setup")]
    [SerializeField] private GameObject normalBulletPrefab;
    [SerializeField] private float normalFireInterval = 1.5f;

    [Header("Phase 2 Setup (Shield & Laser)")]
    [SerializeField] private GameObject bossShieldObject;
    [SerializeField] private GameObject overpowerLaserPrefab;
    [SerializeField] private Transform firePoint;
    private bool isPhase2Active = false;

    [Header("UI - Shield HP Bar Setup")]
    [SerializeField] private GameObject shieldHPBarObject;
    [SerializeField] private Slider shieldHPBarSlider;

    [Header("VFX & Audio Feedback")]
    [SerializeField] private GameObject explosionVFXPrefab;
    [SerializeField] private AudioClip explosionSound;
    private AudioSource audioSource;

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color hitColor = Color.red;
    private Color originalColor;
    private Coroutine flashCoroutine;

    private Collider2D coreCollider;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        if (bossHPBarObject != null)
        {
            bossHPBarObject.SetActive(true);
        }
        else if (bossHPBarSlider != null)
        {
            bossHPBarSlider.gameObject.SetActive(true);
        }

        if (bossHPBarSlider != null)
        {
            bossHPBarSlider.maxValue = maxHealth;
            bossHPBarSlider.value = currentHealth;
        }

        // ★ Shield HP Bar ကို Phase 2 မတိုင်ခင် သေချာ ဖျောက်ထားမည်
        if (shieldHPBarObject != null)
        {
            shieldHPBarObject.SetActive(false);
        }
        else if (shieldHPBarSlider != null)
        {
            shieldHPBarSlider.gameObject.SetActive(false);
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        coreCollider = GetComponent<Collider2D>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (bossShieldObject != null) bossShieldObject.SetActive(false);

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        if (normalBulletPrefab != null)
        {
            StartCoroutine(FireNormalBulletRoutine());
        }
    }

    void Update()
    {
        if (playerTransform != null && Time.timeScale > 0f && currentHealth > 0)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                playerTransform.position,
                moveSpeed * Time.deltaTime
            );
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return; // ★ သေပြီးသားဆိုရင် ထပ်မလုပ်

        if (bossShieldObject != null && bossShieldObject.activeSelf)
        {
            Debug.Log("Shield is active! Black Core is protected!");
            return;
        }

        currentHealth -= damage;
        Debug.Log($"BlackCore Hit! Remaining HP : {currentHealth} / {maxHealth}");

        if (bossHPBarSlider != null)
        {
            bossHPBarSlider.value = currentHealth;
        }

        if (spriteRenderer != null)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            flashCoroutine = StartCoroutine(FlashHitColor());
        }

        if (currentHealth > 0 && currentHealth <= maxHealth / 2 && !isPhase2Active)
        {
            TriggerPhase2();
        }

        if (currentHealth <= 0)
        {
            isDead = true; // ★ တစ်ကြိမ်သာ သေစေရန်
            StartCoroutine(DestroyCoreWithDelay());
        }
    }

    private void TriggerPhase2()
    {
        isPhase2Active = true;
        Debug.Log("<color=red>WARNING: Black Core entered PHASE 2! Shield & Laser activated!</color>");

        if (bossShieldObject != null)
        {
            bossShieldObject.SetActive(true);
        }

        if (shieldHPBarObject != null)
        {
            shieldHPBarObject.SetActive(true);
        }
        else if (shieldHPBarSlider != null)
        {
            shieldHPBarSlider.gameObject.SetActive(true);
        }

        StartCoroutine(FireOverpowerLaserRoutine());
    }

    private IEnumerator FireNormalBulletRoutine()
    {
        while (currentHealth > 0)
        {
            if (Time.timeScale > 0f)
            {
                if (normalBulletPrefab != null)
                {
                    Transform spawnPoint = firePoint != null ? firePoint : transform;
                    PoolManager.Spawn(normalBulletPrefab, spawnPoint.position, spawnPoint.rotation); // ★
                }
            }
            yield return new WaitForSeconds(normalFireInterval);
        }
    }

    private IEnumerator FireOverpowerLaserRoutine()
    {
        while (currentHealth > 0)
        {
            yield return new WaitForSeconds(1.5f);

            float breathDuration = 2.0f;
            float timer = 0f;

            while (timer < breathDuration && currentHealth > 0)
            {
                if (overpowerLaserPrefab != null)
                {
                    int laserCount = 4;
                    float angleStep = 360f / laserCount;

                    for (int i = 0; i < laserCount; i++)
                    {
                        float currentAngle = i * angleStep;
                        Quaternion rotation = Quaternion.Euler(0, 0, currentAngle);

                        Transform spawnPoint = firePoint != null ? firePoint : transform;
                        PoolManager.Spawn(overpowerLaserPrefab, spawnPoint.position, rotation); // ★
                    }
                }

                yield return new WaitForSeconds(0.15f);
                timer += 0.15f;
            }

            yield return new WaitForSeconds(3.0f);
        }
    }

    private IEnumerator FlashHitColor()
    {
        spriteRenderer.color = hitColor;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }

    // ★ ကျန်နေတဲ့ ရန်သူကျည်အားလုံး ရှင်းမည် (Win မပေါ်ခင် Player မသေစေရန်)
    private void ClearEnemyBullets()
    {
        GameObject[] bullets = GameObject.FindGameObjectsWithTag("EnemyBullet");
        foreach (GameObject b in bullets)
        {
            PoolManager.Despawn(b);
        }
    }

    private IEnumerator DestroyCoreWithDelay()
    {
        ClearEnemyBullets();

        if (explosionVFXPrefab != null)
        {
            Instantiate(explosionVFXPrefab, transform.position, Quaternion.identity);
        }

        float soundDuration = 1.0f;
        if (explosionSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(explosionSound);
            soundDuration = explosionSound.length;
        }

        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (coreCollider != null) coreCollider.enabled = false;
        if (bossShieldObject != null) bossShieldObject.SetActive(false);

        if (bossHPBarObject != null)
        {
            bossHPBarObject.SetActive(false);
        }
        else if (bossHPBarSlider != null)
        {
            bossHPBarSlider.gameObject.SetActive(false);
        }

        if (shieldHPBarObject != null) shieldHPBarObject.SetActive(false);

        Debug.Log($"Black Core Destroyed! Waiting for Explosion Sound ({soundDuration}s)...");

        yield return new WaitForSeconds(soundDuration);

        if (StageManager.Instance != null)
        {
            StageManager.Instance.TriggerStageWin();
        }

        Destroy(gameObject);
    }
}