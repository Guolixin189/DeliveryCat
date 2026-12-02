using UnityEngine;
using UnityEngine.UI;
using TMPro;

// History (records) panel on the main menu. Builds all UI at runtime,
// so no scene setup is needed except attaching this script to the
// Canvas object. Adds a HISTORY button below the How To Play button;
// clicking it opens a panel showing the best stars and the best score,
// with Reset Best Stars and Reset Best Score buttons. The old Reset
// Best Stars button in the Settings panel is hidden at runtime, since
// it now lives here. (Same Start-with-retry pattern as BestStarsDisplay.)
public class HistoryPanel : MonoBehaviour
{
    [Header("Main menu button")]
    public Vector2 historyButtonPosition = new Vector2(0f, -402f);
    public Vector2 historyButtonSize = new Vector2(400f, 90f);

    [Header("Panel")]
    public Vector2 panelPosition = new Vector2(0f, -31.5f);
    public Vector2 panelSize = new Vector2(1200f, 813f);

    Canvas canvas;
    GameObject historyButton;
    GameObject historyPanel;
    TMP_Text tutorialStarsText;
    TMP_Text officialStarsText;
    TMP_Text bestScoreText;
    bool uiBuilt;

    void Start()
    {
        canvas = GetComponent<Canvas>();
        if (canvas == null)
            canvas = FindFirstObjectByType<Canvas>();
        TryBuild();
    }

    void Update()
    {
        if (uiBuilt)
            return;
        if (canvas == null)
        {
            canvas = GetComponent<Canvas>();
            if (canvas == null)
                canvas = FindFirstObjectByType<Canvas>();
        }
        TryBuild();
    }

    void TryBuild()
    {
        if (uiBuilt || canvas == null)
            return;
        try
        {
            BuildHistoryButton();
            BuildHistoryPanel();
            HideSettingsResetButton();
        }
        catch (System.Exception e)
        {
            Debug.LogError("[HistoryPanel] failed to build: " + e.Message);
        }
        uiBuilt = true;
    }

    // The HISTORY button on the main menu, cloned from the Settings
    // button so the style matches exactly.
    void BuildHistoryButton()
    {
        GameObject settingButton = GameObject.Find("SettingButton");
        if (settingButton == null)
        {
            Debug.LogWarning("[HistoryPanel] SettingButton not found; skipping History button.");
            return;
        }
        historyButton = Instantiate(settingButton, canvas.transform, false);
        historyButton.name = "HistoryButton";
        RectTransform rt = historyButton.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = historyButtonPosition;
        rt.sizeDelta = historyButtonSize;
        TMP_Text label = historyButton.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
            label.text = "HISTORY";
        Button button = historyButton.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OpenHistory);
        }
        historyButton.SetActive(true);
    }

    // The History panel, styled like the Settings panel. Hidden until
    // the HISTORY button opens it.
    void BuildHistoryPanel()
    {
        GameObject settingPanel = GameObject.Find("SettingPanel");
        Color panelColor = new Color(0.79607844f, 0.9529412f, 0.6509804f, 1f);
        if (settingPanel != null)
        {
            Image settingImage = settingPanel.GetComponent<Image>();
            if (settingImage != null)
                panelColor = settingImage.color;
        }

        historyPanel = new GameObject("HistoryPanel");
        historyPanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRt = historyPanel.AddComponent<RectTransform>();
        panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.pivot = new Vector2(0.5f, 0.5f);
        panelRt.anchoredPosition = panelPosition;
        panelRt.sizeDelta = panelSize;
        Image panelImage = historyPanel.AddComponent<Image>();
        panelImage.color = panelColor;
        panelImage.raycastTarget = true;

        MakeLabel("HistoryTitle", "HISTORY", 48, new Vector2(0f, 300f), new Vector2(600f, 80f));
        tutorialStarsText = MakeLabel("TutorialBestStars", "", 32, new Vector2(0f, 170f), new Vector2(900f, 50f));
        officialStarsText = MakeLabel("OfficialBestStars", "", 32, new Vector2(0f, 100f), new Vector2(900f, 50f));
        bestScoreText = MakeLabel("BestScore", "", 32, new Vector2(0f, 30f), new Vector2(900f, 50f));

        MakeResetButton("HistoryResetStarsButton", "Reset Best Stars", new Vector2(0f, -110f), OnResetBestStars);
        MakeResetButton("HistoryResetScoreButton", "Reset Best Score", new Vector2(0f, -200f), OnResetBestScore);
        MakeBackButton();

        Refresh();
        historyPanel.SetActive(false);
    }

    TMP_Text MakeLabel(string name, string text, int fontSize, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(historyPanel.transform, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        TMP_Text label = go.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = new Color(0.19607843f, 0.19607843f, 0.19607843f, 1f);
        label.alignment = TextAlignmentOptions.Center;
        label.enableWordWrapping = false;
        label.raycastTarget = false;
        TMP_FontAsset font = FindFont(label);
        if (font != null)
            label.font = font;
        return label;
    }

    // A reset button, cloned from the Settings Reset Best Stars button
    // so the style matches exactly.
    void MakeResetButton(string name, string text, Vector2 pos, UnityEngine.Events.UnityAction onClick)
    {
        GameObject source = GameObject.Find("ResetBestStarsButton");
        if (source == null)
        {
            Debug.LogWarning("[HistoryPanel] ResetBestStarsButton not found; skipping " + name + ".");
            return;
        }
        GameObject go = Instantiate(source, historyPanel.transform, false);
        go.name = name;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(800f, 70f);
        TMP_Text label = go.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
            label.text = text;
        Button button = go.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(onClick);
        }
        go.SetActive(true);
    }

    // A Back button, cloned from the Settings panel Back button.
    void MakeBackButton()
    {
        GameObject settingPanel = GameObject.Find("SettingPanel");
        GameObject source = null;
        if (settingPanel != null)
        {
            foreach (Transform child in settingPanel.transform)
            {
                if (child.name == "BackButton")
                {
                    source = child.gameObject;
                    break;
                }
            }
        }
        if (source == null)
        {
            Debug.LogWarning("[HistoryPanel] Settings BackButton not found; skipping History Back button.");
            return;
        }
        GameObject go = Instantiate(source, historyPanel.transform, false);
        go.name = "HistoryBackButton";
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, -330f);
        rt.sizeDelta = new Vector2(260f, 70f);
        Button button = go.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(CloseHistory);
        }
        go.SetActive(true);
    }

    // The old Reset Best Stars button in the Settings panel is hidden
    // now that it lives in the History panel.
    void HideSettingsResetButton()
    {
        GameObject settingPanel = GameObject.Find("SettingPanel");
        if (settingPanel == null)
            return;
        foreach (Transform child in settingPanel.transform)
        {
            if (child.name == "ResetBestStarsButton")
            {
                child.gameObject.SetActive(false);
                return;
            }
        }
    }

    public void OpenHistory()
    {
        if (historyPanel == null)
            return;
        Refresh();
        historyPanel.SetActive(true);
    }

    public void CloseHistory()
    {
        if (historyPanel == null)
            return;
        historyPanel.SetActive(false);
    }

    void OnResetBestStars()
    {
        GameManager.ResetBestStars();
        BestStarsDisplay display = FindFirstObjectByType<BestStarsDisplay>();
        if (display != null)
            display.Refresh();
        Refresh();
    }

    void OnResetBestScore()
    {
        GameManager.ResetBestScore();
        Refresh();
    }

    public void Refresh()
    {
        if (tutorialStarsText != null)
            tutorialStarsText.text = "Tutorial Best Stars: " + GameManager.GetBestStars("level_1") + " / 3";
        if (officialStarsText != null)
            officialStarsText.text = "Official Best Stars: " + GameManager.GetBestStars("level_2") + " / 3";
        if (bestScoreText != null)
            bestScoreText.text = "Best Score: " + GameManager.GetBestScore();
    }

    TMP_FontAsset FindFont(TMP_Text exclude)
    {
        foreach (TextMeshProUGUI t in FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None))
        {
            if (t != null && t != exclude && t.font != null)
                return t.font;
        }
        return null;
    }
}
