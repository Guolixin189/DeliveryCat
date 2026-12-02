using UnityEngine;
using UnityEngine.UI;
using TMPro;

// History (records) panel on the main menu. The HISTORY button, the
// History panel, its title, labels and reset buttons are real objects
// in the Main Menu scene (see the Hierarchy), so their layout can be
// edited in the editor. This script only wires them up: it shows the
// best stars as star images (like the ones on the level buttons),
// shows the best score, and hooks up the buttons. The old Reset Best
// Stars button in the Settings panel is hidden at runtime, since it
// now lives here. Attach to the Canvas object.
//
// Note: the History panel starts inactive, and GameObject.Find cannot
// find inactive objects, so everything is found through the Canvas
// transform hierarchy (Transform.Find finds inactive children).
public class HistoryPanel : MonoBehaviour
{
    [Header("Star images (built at runtime, like BestStarsDisplay)")]
    public float starSize = 48f;
    public float starSpacing = 10f;
    // Star row centres, in HistoryPanel local coordinates. The
    // Tutorial / Official labels sit to the left of these.
    public float tutorialStarsY = 175f;
    public float officialStarsY = 100f;
    public float starsCenterX = 28f;

    Canvas canvas;
    GameObject historyButton;
    GameObject historyPanel;
    GameObject settingPanel;
    GameObject howToPlayPanel;
    GameObject companyPanel;
    TMP_Text bestScoreText;
    Image[] tutorialStars = new Image[3];
    Image[] officialStars = new Image[3];
    Sprite filledStarSprite;
    Sprite emptyStarSprite;
    Sprite whiteSprite;
    bool wired;

    void Start()
    {
        canvas = GetComponent<Canvas>();
        if (canvas == null)
            canvas = FindFirstObjectByType<Canvas>();
        TryWire();
    }

    void Update()
    {
        if (!wired)
        {
            if (canvas == null)
            {
                canvas = GetComponent<Canvas>();
                if (canvas == null)
                    canvas = FindFirstObjectByType<Canvas>();
            }
            TryWire();
            return;
        }
        // Hide the HISTORY button while any main-menu panel is open.
        // Panels are opened by different scripts (MainMenu for Settings
        // and How To Play, CompanySelect for the company picker), so
        // watch their state here instead of patching each opener.
        UpdateHistoryButtonVisibility();
    }

    void UpdateHistoryButtonVisibility()
    {
        if (historyButton == null)
            return;
        bool anyPanelOpen = IsActive(settingPanel) || IsActive(howToPlayPanel)
            || IsActive(companyPanel) || IsActive(historyPanel);
        historyButton.SetActive(!anyPanelOpen);
    }

    static bool IsActive(GameObject go)
    {
        return go != null && go.activeSelf;
    }

    void TryWire()
    {
        if (wired || canvas == null)
            return;
        try
        {
            historyButton = FindOnCanvas("HistoryButton");
            historyPanel = FindOnCanvas("HistoryPanel");
            if (historyButton == null || historyPanel == null)
            {
                Debug.LogWarning("[HistoryPanel] HistoryButton or HistoryPanel not found in scene.");
                return;
            }
            settingPanel = FindOnCanvas("SettingPanel");
            howToPlayPanel = FindOnCanvas("HowtoPlayPanel");
            companyPanel = FindOnCanvas("CompanyPanel");
            bestScoreText = FindLabel("BestScoreLabel");
            LoadStarSprites();
            BuildStars();
            WireButtons();
            Refresh();
            wired = true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("[HistoryPanel] failed to wire: " + e.Message);
        }
    }

    // Transform.Find finds inactive children, unlike GameObject.Find.
    GameObject FindOnCanvas(string name)
    {
        Transform t = canvas.transform.Find(name);
        return t != null ? t.gameObject : null;
    }

    GameObject FindInPanel(string name)
    {
        if (historyPanel == null)
            return null;
        Transform t = historyPanel.transform.Find(name);
        return t != null ? t.gameObject : null;
    }

    TMP_Text FindLabel(string name)
    {
        GameObject go = FindInPanel(name);
        if (go == null)
            return null;
        return go.GetComponent<TMP_Text>();
    }

    void LoadStarSprites()
    {
        BestStarsDisplay display = canvas.GetComponent<BestStarsDisplay>();
        if (display != null)
        {
            filledStarSprite = display.filledStarSprite;
            emptyStarSprite = display.emptyStarSprite;
        }
        whiteSprite = MakeWhiteSprite();
        if (filledStarSprite == null)
            filledStarSprite = whiteSprite;
        if (emptyStarSprite == null)
            emptyStarSprite = whiteSprite;
    }

    // Three star images per level, parented to the History panel so
    // they sit behind nothing and move with it.
    void BuildStars()
    {
        for (int i = 0; i < 3; i++)
        {
            float x = starsCenterX + (i - 1) * (starSize + starSpacing);
            tutorialStars[i] = MakeStar("HistoryTutorialStar_" + (i + 1), x, tutorialStarsY);
            officialStars[i] = MakeStar("HistoryOfficialStar_" + (i + 1), x, officialStarsY);
        }
    }

    Image MakeStar(string name, float x, float y)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(historyPanel.transform, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(starSize, starSize);
        Image img = go.AddComponent<Image>();
        img.sprite = emptyStarSprite;
        img.color = Color.white;
        img.raycastTarget = false;
        return img;
    }

    void WireButtons()
    {
        WireButton(FindOnCanvas("HistoryButton"), OpenHistory);
        WireButton(FindInPanel("HistoryResetStarsButton"), OnResetBestStars);
        WireButton(FindInPanel("HistoryResetScoreButton"), OnResetBestScore);
        WireButton(FindInPanel("HistoryBackButton"), CloseHistory);
    }

    void WireButton(GameObject go, UnityEngine.Events.UnityAction onClick)
    {
        if (go == null)
        {
            Debug.LogWarning("[HistoryPanel] button not found for " + onClick.Method.Name);
            return;
        }
        Button button = go.GetComponent<Button>();
        if (button == null)
            return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(onClick);
    }

    public void OpenHistory()
    {
        if (historyPanel == null)
            return;
        Refresh();
        historyPanel.SetActive(true);
        if (historyButton != null)
            historyButton.SetActive(false);
    }

    public void CloseHistory()
    {
        if (historyPanel == null)
            return;
        historyPanel.SetActive(false);
        if (historyButton != null)
            historyButton.SetActive(true);
    }

    void OnResetBestStars()
    {
        GameManager.ResetBestStars();
        BestStarsDisplay display = canvas.GetComponent<BestStarsDisplay>();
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
        SetStars(tutorialStars, GameManager.GetBestStars("level_1"));
        SetStars(officialStars, GameManager.GetBestStars("level_2"));
        if (bestScoreText != null)
            bestScoreText.text = "Best Score: " + GameManager.GetBestScore();
    }

    void SetStars(Image[] stars, int best)
    {
        if (stars == null)
            return;
        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] == null)
                continue;
            stars[i].sprite = (i < best) ? filledStarSprite : emptyStarSprite;
        }
    }

    Sprite MakeWhiteSprite()
    {
        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
    }
}
