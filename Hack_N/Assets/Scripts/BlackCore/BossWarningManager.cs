using System.Collections;
using TMPro;
using UnityEngine;

public class BossWarningManager : MonoBehaviour
{
    [Header("Warning UI Setup")]
    [SerializeField] private GameObject warningTextObject;
    [SerializeField] private AudioClip warningSound;

    [Header("Warning Look")]
    [TextArea]
    [SerializeField] private string warningMessage = "> WARNING!\n> BLACK_CORE INCOMING_";
    [SerializeField] private Color warningColor = new Color(1f, 0.15f, 0.15f);
    [SerializeField] private float charsPerSecond = 25f;   // စာရိုက်မြန်နှုန်း
    [SerializeField] private float blinkRate = 6f;         // စက္ကန့်လျှင် မှိတ်တဲ့အကြိမ် (/၂)
    [SerializeField] private float duration = 4.0f;        // Warning ပေါ်နေမယ့် ကြာချိန်

    [Header("Camera Shake (CameraShake ရှိမှ အလုပ်လုပ်)")]
    [SerializeField] private float shakeTime = 0.4f;
    [SerializeField] private float shakePower = 0.15f;

    [Header("Audio Cut Settings")]
    [SerializeField] private float soundDurationLimit = 4.0f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (warningTextObject != null)
        {
            warningTextObject.SetActive(false);
        }
    }

    public void TriggerBossWarning(System.Action onWarningFinished)
    {
        StartCoroutine(ShowWarningRoutine(onWarningFinished));
    }

    private IEnumerator ShowWarningRoutine(System.Action onWarningFinished)
    {
        if (warningSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(warningSound);
            StartCoroutine(StopSoundAfterDelay(soundDurationLimit));
        }

        TMP_Text tmp = null;
        CanvasGroup canvasGroup = null;
        int total = 0;

        if (warningTextObject != null)
        {
            warningTextObject.SetActive(true);

            tmp = warningTextObject.GetComponentInChildren<TMP_Text>(true);
            canvasGroup = warningTextObject.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = warningTextObject.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 1f;

            if (tmp != null)
            {
                tmp.text = warningMessage;
                tmp.color = warningColor;
                tmp.maxVisibleCharacters = 0;
                tmp.ForceMeshUpdate();
                total = tmp.textInfo.characterCount;
            }
        }

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.ShakeNotice(shakeTime, shakePower);
        }

        float typeTime = total / Mathf.Max(1f, charsPerSecond);
        float timer = 0f;

        while (timer < duration)
        {
            // Warning အတွင်း Player သေသွားရင် Boss မပေါ်စေဘဲ ရပ်မယ်
            if (StageManager.Instance != null && StageManager.Instance.isGameOver)
            {
                HideWarning();
                yield break;
            }

            if (tmp != null)
            {
                tmp.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(timer * charsPerSecond));
            }

            if (canvasGroup != null)
            {
                if (timer < typeTime)
                {
                    canvasGroup.alpha = 1f; // ရိုက်နေတုန်း မမှိတ်ဘူး
                }
                else
                {
                    canvasGroup.alpha = (Mathf.FloorToInt(timer * blinkRate) % 2 == 0) ? 1f : 0.25f;
                }
            }

            timer += Time.deltaTime;
            yield return null;
        }

        HideWarning();
        onWarningFinished?.Invoke();
    }

    private void HideWarning()
    {
        if (warningTextObject != null)
        {
            warningTextObject.SetActive(false);
        }
    }

    private IEnumerator StopSoundAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}