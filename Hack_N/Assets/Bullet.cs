using UnityEngine;

public class Bullet : ProjectileBase
{
    protected override void Move()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (IsDead) return;

        if (other.CompareTag("Shield"))
        {
            if (other.TryGetComponent(out Shield shield)) shield.TakeDamage(1);
            HitAndDespawn();
        }
        else if (other.CompareTag("BlackCore"))
        {
            if (other.TryGetComponent(out BlackCore core)) core.TakeDamage(1);
            HitAndDespawn();
        }
        else if (other.CompareTag("Enemy"))
        {
            if (other.TryGetComponent(out TurretEnemy enemy)) enemy.TakeDamage(1);
            HitAndDespawn();
        }
        else if (other.CompareTag("Wall"))
        {
            HitAndDespawn();
        }
    }
}