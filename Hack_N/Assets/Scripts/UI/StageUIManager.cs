using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StageUIManager : MonoBehaviour
{
    [Header("UI Overlay Panels")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TextMeshProUGUI resultTitleText;

    [Header("Stats UI Text")]
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI statsText;

    [Header("Terminal Menu (TMP စာသား ၃ ခု)")]
    [SerializeField] private TextMeshProUGUI[] menuItems;

    [Header("Scenes")]
    [Tooltip("ဥပမာ Stage2 (ဗလာထားရင် NEXT_TARGET မပေါ်)")]
    [SerializeField] private string nextSceneName = "Stage2";
    [SerializeField] private string stageSelectSceneName = "StageSelect";

    [Header("Colors")]
    [SerializeField] private Color winColor = new Color(0.2f, 1f, 0.2f);
    [SerializeField] private Color loseColor = new Color(1f, 0.2f, 0.2f);
    [SerializeField] private Color infoColor = new Color(0.4f, 1f, 0.6f);
    [SerializeField] private Color normalColor = new Color(0f, 0.55f, 0f);
    [SerializeField] private Color selectedColor = new Color(0.2f, 1f, 0.2f);
    [SerializeField] private Color disabledColor = new Color(0.35f, 0.35f, 0.35f);

    [Header("Typing")]
    [SerializeField] private float charDelay = 0.03f;

    private struct Entry
    {
        public string label;
        public Action action;
        public bool enabled;
    }

    private readonly List<Entry> entries = new List<Entry>();
    private int index;
    private bool menuActive;
    private bool shown;

    void Start()
    {
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    // ---------- ShowWinUI / ShowGameOverUI (StageManager က ခေါ်တာ၊ signature မပြောင်း) ----------
    public void ShowWinUI(float timeTaken, string turretStats)
    {
        if (shown) return;
        shown = true;

        // StageManager က Best Time ကို ဒီမခေါ်ခင် သိမ်းပြီးသား
        string timeKey = "BestTime_" + SceneManager.GetActiveScene().name;
        float best = PlayerPrefs.GetFloat(timeKey, timeTaken);
        bool newRecord = Mathf.Abs(best - timeTaken) < 0.001f;

        string line1 = "TIME: " + FormatTime(timeTaken);
        string line2 = "TURRETS: " + turretStats + "\n" +
                       "BEST: " + FormatTime(best) +
                       (newRecord ? "  <color=#FFD400>[NEW RECORD]</color>" : "");

        StartCoroutine(ResultRoutine(true, "> STAGE_CLEAR", winColor, line1, line2));
    }

    public void ShowGameOverUI()
    {
        if (shown) return;
        shown = true;

        float t = 0f;
        string turrets = "- / -";
        if (StageManager.Instance != null)
        {
            t = StageManager.Instance.GetMatchTime();
            turrets = StageManager.Instance.GetTurretStats();
        }

        StartCoroutine(ResultRoutine(false, "> GAME_OVER", loseColor,
            "SURVIVED: " + FormatTime(t),
            "TURRETS: " + turrets));
    }

    // ---------- Result Screen ----------
    private IEnumerator ResultRoutine(bool won, string title, Color titleColor, string line1, string line2)
    {
        if (resultPanel != null) resultPanel.SetActive(true);

        foreach (var m in menuItems)
        {
            if (m != null) m.gameObject.SetActive(false);
        }

        Prepare(resultTitleText, titleColor);
        Prepare(timeText, infoColor);
        Prepare(statsText, infoColor);

        // Time.timeScale = 0 ဖြစ်နေလို့ Realtime နဲ့ ရိုက်ရမယ်
        yield return Type(resultTitleText, title);
        yield return Type(timeText, line1);
        yield return Type(statsText, line2);
        yield return new WaitForSecondsRealtime(0.15f);

        BuildMenu(won);
        menuActive = true;
    }

    private void Prepare(TMP_Text t, Color c)
    {
        if (t == null) return;
        t.color = c;
        t.text = "";
    }

    private IEnumerator Type(TMP_Text t, string s)
    {
        if (t == null) yield break;

        t.text = s;
        t.maxVisibleCharacters = 0;
        t.ForceMeshUpdate();
        int total = t.textInfo.characterCount;

        for (int i = 1; i <= total; i++)
        {
            t.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(charDelay);
        }
        t.maxVisibleCharacters = 99999;
    }

    // ---------- Menu ----------
    private void BuildMenu(bool won)
    {
        entries.Clear();

        if (won && !string.IsNullOrEmpty(nextSceneName))
        {
            bool available = Application.CanStreamedLevelBeLoaded(nextSceneName);
            entries.Add(new Entry
            {
                label = available ? "NEXT_TARGET" : "NEXT_TARGET [OFFLINE]",
                action = LoadNext,
                enabled = available
            });
        }

        entries.Add(new Entry { label = "RETRY", action = Retry, enabled = true });
        entries.Add(new Entry { label = "STAGE_SELECT", action = ToStageSelect, enabled = true });

        for (int i = 0; i < menuItems.Length; i++)
        {
            if (menuItems[i] != null) menuItems[i].gameObject.SetActive(i < entries.Count);
        }

        index = entries[0].enabled ? 0 : 1;
        RefreshMenu();
    }

    private void RefreshMenu()
    {
        for (int i = 0; i < menuItems.Length && i < entries.Count; i++)
        {
            bool sel = (i == index);
            menuItems[i].text = (sel ? "> " : "  ") + "[ " + entries[i].label + " ]";
            menuItems[i].color = !entries[i].enabled ? disabledColor : (sel ? selectedColor : normalColor);
        }
    }

    void Update()
    {
        if (!menuActive) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        bool up = kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame;
        bool down = kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame;
        bool confirm = kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame;

        if (up) { index = (index - 1 + entries.Count) % entries.Count; RefreshMenu(); }
        if (down) { index = (index + 1) % entries.Count; RefreshMenu(); }

        if (confirm && entries[index].enabled)
        {
            menuActive = false;
            entries[index].action?.Invoke();
        }
    }

    // ---------- Actions ----------
    private void LoadNext() { Load(nextSceneName); }
    private void Retry() { Load(SceneManager.GetActiveScene().name); }
    private void ToStageSelect() { Load(stageSelectSceneName); }

    private void Load(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    private static string FormatTime(float t)
    {
        int m = (int)(t / 60f);
        float s = t - m * 60f;
        return m.ToString("00") + ":" + s.ToString("00.00", CultureInfo.InvariantCulture);
    }
}