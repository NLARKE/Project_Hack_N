using UnityEngine;

public class FlameBullet : ProjectileBase
{
    [SerializeField] private int damage = 1;

    protected override void Move()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsDead) return;

        if (collision.CompareTag("Player"))
        {
            if (collision.TryGetComponent(out PlayerHealth playerHealth)) playerHealth.TakeDamage(damage);
            Despawn();
        }
        else if (collision.CompareTag("Wall")) // ★ အသစ် - နံရံကို ထိရင် ပျက်မယ်
        {
            Despawn();
        }
    }
}