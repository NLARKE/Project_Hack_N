using UnityEngine;
using UnityEngine.Pool;

// Pool ထဲက ထုတ်ထားတဲ့ object တိုင်းမှာ PoolManager က အလိုအလျောက် ထည့်ပေးမယ်
public class PooledObject : MonoBehaviour
{
    [HideInInspector] public ObjectPool<GameObject> pool;
    private TrailRenderer[] trails;

    void Awake()
    {
        trails = GetComponentsInChildren<TrailRenderer>(true);
    }

    // ပြန်သုံးတဲ့အခါ Trail မျဉ်း အဟောင်း မကျန်အောင် ရှင်းမယ်
    public void ResetEffects()
    {
        if (trails == null) return;
        foreach (var t in trails) t.Clear();
    }
}