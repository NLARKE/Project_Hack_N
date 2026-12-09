using UnityEngine;

public class EnemyBullet : ProjectileBase
{
    private Vector3 moveDirection;
    private static Transform playerTransform; // ကျည်အားလုံး မျှသုံးမယ် (ခဏခဏ မရှာတော့ဘူး)

    protected override void OnLaunch()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        moveDirection = playerTransform != null
            ? (playerTransform.position - transform.position).normalized
            : transform.up;
    }

    protected override void Move()
    {
        transform.position += moveDirection * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsDead) return;

        // Shield ကို ထိရင် ဖောက်ထွက်သွားမယ်
        if (other.CompareTag("Shield")) return;

        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent(out PlayerHealth playerHealth)) playerHealth.TakeDamage(1);
            HitAndDespawn();
        }
        else if (other.CompareTag("Wall"))
        {
            HitAndDespawn();
        }
    }
}