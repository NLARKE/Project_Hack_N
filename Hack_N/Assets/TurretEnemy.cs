using System.Collections;
using UnityEngine;

public class TurretEnemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnDelayTime = 1.0f; // ပေါ်လာပြီးချင်း စောင့်မည့်အချိန်
    private bool canAttackAndMove = false;
    private SpriteRenderer spriteRenderer;

    [Header("Target & Firing Setup")]
    [SerializeField] private GameObject enemyBulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 2.0f;

    [Header("Burst Settings (3 Bullets in a row)")]
    [SerializeField] private int bulletsPerBurst = 3;
    [SerializeField] private float burstInterval = 0.12f;

    [Header("Audio Feedback")]
    [SerializeField] private AudioClip laserSound;
    private AudioSource audioSource;

    private Transform playerTransform;
    private float nextFireTime = 0f;
    private bool isDead = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // စစချင်း မမြင်ရအောင် (Fade-in)
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 0f;
            spriteRenderer.color = color;
        }

        StartCoroutine(SpawnRoutine());

        currentHealth = maxHealth;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // ★ OnTriggerEnter2D ကို ဖယ်လိုက်ပြီ။ Damage ကို Bullet.cs ကသာ ပေးမည် (damage ၂ ခါ မဝင်တော့ဘူး)

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        Debug.Log($"Enemy hit! Remaining Hp : {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Enemy Destroyed!");

        if (StageManager.Instance != null)
        {
            StageManager.Instance.OnTurretDestroyed();
        }

        Destroy(gameObject);
    }

    void Update()
    {
        if (!canAttackAndMove) return;
        if (playerTransform == null) return;

        RotateTowardsPlayer();

        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            StartCoroutine(ShootBurstRoutine());
        }
    }

    private void RotateTowardsPlayer()
    {
        Vector2 direction = playerTransform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private IEnumerator ShootBurstRoutine()
    {
        if (laserSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(laserSound);
        }

        for (int i = 0; i < bulletsPerBurst; i++)
        {
            if (enemyBulletPrefab != null)
            {
                Transform spawnPoint = firePoint != null ? firePoint : transform;
                PoolManager.Spawn(enemyBulletPrefab, spawnPoint.position, spawnPoint.rotation); // ★ Instantiate အစား
            }

            yield return new WaitForSeconds(burstInterval);
        }
    }

    private IEnumerator SpawnRoutine()
    {
        float fadeTimer = 0f;
        float fadeDuration = 1.0f;

        while (fadeTimer < fadeDuration)
        {
            fadeTimer += Time.deltaTime;
            float alpha = Mathf.Clamp01(fadeTimer / fadeDuration);

            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = alpha;
                spriteRenderer.color = color;
            }
            yield return null;
        }

        float remainingWait = spawnDelayTime - fadeDuration;
        if (remainingWait > 0f)
        {
            yield return new WaitForSeconds(remainingWait);
        }

        // ★ Turret ၄ ခု တစ်ပြိုင်နက် မပစ်အောင် ပထမပစ်ချိန်ကို ကျပန်းထား
        nextFireTime = Time.time + Random.Range(0.3f, fireRate);

        canAttackAndMove = true;
        Debug.Log("Turret Enemy activated and ready to attack!");
    }
}