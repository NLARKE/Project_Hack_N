using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Countdown ပြီးမှ လှုပ်ရှားနိုင်ရန် Flag
    public static bool canMove = false;

    [Header("Movement & Aiming")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private Camera mainCamera;

    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.1f;

    [SerializeField] private AudioClip shootSound;
    private AudioSource audioSource;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 mouseScreenPosition;

    private float nextFireTime = 0f;

    // ★ Start မတိုင်ခင် (အားလုံးရဲ့ Awake မှာ) reset လုပ်ရင် ပိုစိတ်ချရ
    void Awake()
    {
        canMove = false;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (mainCamera == null) mainCamera = Camera.main;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void OnMove(InputValue value)
    {
        // ★ Input ကို အမြဲမှတ်ထားမည်။ မလှုပ်စေတာကို FixedUpdate က canMove နဲ့ တားမည်
        moveInput = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        mouseScreenPosition = value.Get<Vector2>();
    }

    void Update()
    {
        if (!canMove || Time.timeScale <= 0f) return;

        RotateTowardsMouse();

        bool isHoldingLeftButton = Mouse.current != null && Mouse.current.leftButton.isPressed;

        if (isHoldingLeftButton && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    private void FixedUpdate()
    {
        if (!canMove) return;
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    private void RotateTowardsMouse()
    {
        if (mainCamera == null) return;
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);
        Vector2 direction = (Vector2)mouseWorldPosition - rb.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }

    private void Shoot()
    {
        if (bulletPrefab == null) return;
        Transform spawnPoint = firePoint != null ? firePoint : transform;
        PoolManager.Spawn(bulletPrefab, spawnPoint.position, spawnPoint.rotation); // ★ Instantiate အစား

        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
    }
}