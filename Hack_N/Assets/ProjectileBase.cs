using UnityEngine;

public abstract class ProjectileBase : MonoBehaviour
{
    [SerializeField] protected float speed = 8f;
    [SerializeField] protected float lifetime = 3f;
    [SerializeField] protected GameObject hitSparksPrefab;

    private float age;
    private bool launched;

    protected bool IsDead { get; private set; }

    protected virtual void OnEnable()
    {
        age = 0f;
        launched = false;
        IsDead = false;
    }

    void Update()
    {
        if (IsDead) return;

        // ပထမ frame မှာ ဦးတည်ချက် တွက်မယ် (နေရာ သတ်မှတ်ပြီးမှ တွက်ဖို့)
        if (!launched)
        {
            launched = true;
            OnLaunch();
        }

        age += Time.deltaTime;
        if (age >= lifetime)
        {
            Despawn();
            return;
        }

        Move();
    }

    protected virtual void OnLaunch() { }
    protected abstract void Move();

    protected void Despawn()
    {
        if (IsDead) return;
        IsDead = true;
        PoolManager.Despawn(gameObject);
    }

    // တကယ်ထိမှန်တဲ့အခါမှ spark ထုတ်ပြီး ပျက်မယ်
    protected void HitAndDespawn()
    {
        if (IsDead) return;
        if (hitSparksPrefab != null)
        {
            Instantiate(hitSparksPrefab, transform.position, Quaternion.identity);
        }
        Despawn();
    }
}