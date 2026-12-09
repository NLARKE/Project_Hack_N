using System.Collections;
using UnityEngine;

public class PlayerAutoController : MonoBehaviour
{
    [Header("1. Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float minX = -7f;
    [SerializeField] private float maxX = 7f;
    [SerializeField] private float minY = -4f;
    [SerializeField] private float maxY = 4f;
    private int moveDirectionX = 1;
    private int moveDirectionY = 1;

    [Header("2. Shooting Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.15f;
    private Coroutine shootCoroutine;

    [Header("3. Aiming & Target Settings")]
    [SerializeField] private string enemyTag = "Enemy";
    [SerializeField] private string bossTag = "BlackCore";
    [SerializeField] private float aimSpeed = 20f;
    [SerializeField] private float retargetInterval = 0.25f; // ★ Target ပြန်ရှာမည့် ကြားချိန်
    private Transform currentTarget;
    private float nextTargetTime = 0f;

    void Start()
    {
        StartShooting();
    }

    void Update()
    {
        HandleMovement();

        // ★ Frame တိုင်း မရှာတော့ဘဲ အချိန်ကြားလေးတစ်ခါပဲ ရှာမည်
        if (Time.time >= nextTargetTime)
        {
            nextTargetTime = Time.time + retargetInterval;
            UpdateTargeting();
        }

        HandleAiming();
    }

    private void HandleMovement()
    {
        transform.Translate(Vector3.right * moveDirectionX * moveSpeed * Time.deltaTime, Space.World);
        transform.Translate(Vector3.up * moveDirectionY * (moveSpeed * 0.7f) * Time.deltaTime, Space.World);

        if (transform.position.x > maxX) { moveDirectionX = -1; }
        else if (transform.position.x < minX) { moveDirectionX = 1; }

        if (transform.position.y > maxY) { moveDirectionY = -1; }
        else if (transform.position.y < minY) { moveDirectionY = 1; }
    }

    private void UpdateTargeting()
    {
        Transform bestTarget = null;
        float shortestDistance = Mathf.Infinity;

        GameObject bossObj = GameObject.FindGameObjectWithTag(bossTag);
        if (bossObj != null)
        {
            float distToBoss = Vector2.Distance(transform.position, bossObj.transform.position);
            if (distToBoss < shortestDistance)
            {
                shortestDistance = distToBoss;
                bestTarget = bossObj.transform;
            }
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                float distToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
                if (distToEnemy < shortestDistance)
                {
                    shortestDistance = distToEnemy;
                    bestTarget = enemy.transform;
                }
            }
        }

        currentTarget = bestTarget;
    }

    private void HandleAiming()
    {
        if (currentTarget != null)
        {
            Vector2 direction = currentTarget.position - transform.position;
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

            Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, aimSpeed * Time.deltaTime * 100f);
        }
    }

    private void StartShooting()
    {
        if (bulletPrefab != null)
        {
            shootCoroutine = StartCoroutine(AutoShootRoutine());
        }
    }

    private IEnumerator AutoShootRoutine()
    {
        while (true)
        {
            if (bulletPrefab != null)
            {
                Transform spawnPoint = firePoint != null ? firePoint : transform;
                PoolManager.Spawn(bulletPrefab, spawnPoint.position, spawnPoint.rotation); // ★
            }
            yield return new WaitForSeconds(fireRate);
        }
    }

    // ★ God Mode အစစ်ကို PlayerHealth ထဲက "God Mode" checkbox နဲ့ လုပ်ပါ
}