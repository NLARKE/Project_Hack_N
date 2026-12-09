using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;

    public int CurrentHealth => currentHealth;

    [Header("Heart UI Setup")]
    [SerializeField] private GameObject[] heartIcons;

    [Header("Damage Protection")]
    [Tooltip("Demo Scene ရဲ့ Player မှာ tick ပါ (Damage လုံးဝ မထိ)")]
    [SerializeField] private bool godMode = false;
    [Tooltip("Damage ယူပြီးနောက် ဘယ်နစ်စက္ကန့် မထိစေမလဲ (0 = ပိတ်)")]
    [SerializeField] private float invincibleTime = 0.5f;
    [SerializeField] private SpriteRenderer spriteRenderer; // ဗလာထားရင် အလိုအလျောက် ရှာမယ်

    private float invincibleUntil = 0f;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        UpdateHeartsUI();
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead || godMode) return;
        if (Time.time < invincibleUntil) return; // ★ မထိနိုင်သေးတဲ့ အချိန်

        currentHealth -= damageAmount;
        if (currentHealth < 0) currentHealth = 0;

        Debug.Log($"Player took {damageAmount} damage! Current Hp : {currentHealth}/{maxHealth}");

        UpdateHeartsUI();

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.ShakeNotice(0.1f, 0.08f);
        }
        else
        {
            Debug.LogWarning("CameraShake.Instance is NULL! Please check Main Camera in Scene");
        }

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (invincibleTime > 0f)
        {
            invincibleUntil = Time.time + invincibleTime;
            if (spriteRenderer != null) StartCoroutine(InvincibleBlink());
        }
    }

    private IEnumerator InvincibleBlink()
    {
        while (Time.time < invincibleUntil)
        {
            SetAlpha(0.3f);
            yield return new WaitForSeconds(0.08f);
            SetAlpha(1f);
            yield return new WaitForSeconds(0.08f);
        }
        SetAlpha(1f);
    }

    private void SetAlpha(float a)
    {
        if (spriteRenderer == null) return;
        Color c = spriteRenderer.color;
        c.a = a;
        spriteRenderer.color = c;
    }

    private void UpdateHeartsUI()
    {
        if (heartIcons == null) return;

        for (int i = 0; i < heartIcons.Length; i++)
        {
            if (heartIcons[i] != null)
            {
                heartIcons[i].SetActive(i < currentHealth);
            }
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Player Destroyed & Defeated!");

        if (StageManager.Instance != null)
        {
            StageManager.Instance.TriggerGameOver();
        }

        gameObject.SetActive(false);
    }

#if UNITY_EDITOR
    void Update()
    {
        // စမ်းသပ်ရန် - T နှိပ်ရင် Damage ၁ (Editor မှာပဲ အလုပ်လုပ်၊ Build ထဲ မပါ)
        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
        {
            TakeDamage(1);
        }
    }
#endif
}