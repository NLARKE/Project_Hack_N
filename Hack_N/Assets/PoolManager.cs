using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    // prefab တစ်ခုချင်းစီအတွက် pool တစ်ခုစီ (scene တစ်ခုချင်းစီမှာ အသစ်ပြန်ဖြစ်မယ်)
    private readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Instantiate အစား သုံးရန်
    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (Instance == null) return Instantiate(prefab, position, rotation);
        return Instance.GetFromPool(prefab, position, rotation);
    }

    // Destroy အစား သုံးရန်
    public static void Despawn(GameObject obj)
    {
        if (obj == null || !obj.activeSelf) return; // ပျက်ပြီးသား / pool ထဲရောက်ပြီးသား

        var pooled = obj.GetComponent<PooledObject>();
        if (pooled == null || pooled.pool == null || Instance == null)
        {
            Destroy(obj); // Pool ကနေ မထွက်လာတဲ့ object (Instantiate နဲ့ ဖန်တီးထား)
            return;
        }

        pooled.pool.Release(obj);
    }

    private GameObject GetFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.TryGetValue(prefab, out var pool))
        {
            ObjectPool<GameObject> newPool = null;
            newPool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    var o = Instantiate(prefab, transform);
                    o.AddComponent<PooledObject>().pool = newPool;
                    return o;
                },
                actionOnGet: null,
                actionOnRelease: o => o.SetActive(false),
                actionOnDestroy: o => { if (o != null) Destroy(o); },
                collectionCheck: false,
                defaultCapacity: 32,
                maxSize: 300);

            pools[prefab] = newPool;
            pool = newPool;
        }

        GameObject obj = pool.Get();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        obj.GetComponent<PooledObject>().ResetEffects();
        return obj;
    }
}