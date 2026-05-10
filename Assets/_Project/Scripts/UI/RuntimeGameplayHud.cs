using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RuntimeGameplayHud : MonoBehaviour
{
    public AmmoUI AmmoUI { get; private set; }
    public PlayerHUD PlayerHUD { get; private set; }
    public ScoreUI ScoreUI { get; private set; }

    private TMP_Text _objectiveText;

    public static RuntimeGameplayHud Ensure()
    {
        RuntimeGameplayHud existing = FindAnyObjectByType<RuntimeGameplayHud>();
        if (existing != null)
            return existing;

        GameObject root = new GameObject("RuntimeGameplayHUD");
        RuntimeGameplayHud hud = root.AddComponent<RuntimeGameplayHud>();
        hud.Build();
        return hud;
    }

    private void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 4000;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        gameObject.AddComponent<GraphicRaycaster>();

        AmmoUI = CreateAmmoPanel(transform);
        ScoreUI = CreateScorePanel(transform);
        PlayerHUD = CreateHealthPanel(transform);
        SetObjective(string.Empty, false);
    }

    private static AmmoUI CreateAmmoPanel(Transform parent)
    {
        RectTransform panel = CreatePanel("WeaponPanel", parent, new Vector2(0f, 1f), new Vector2(24f, -24f), new Vector2(260f, 118f));

        Image icon = CreateImage("WeaponIcon", panel, new Vector2(0f, 1f), new Vector2(44f, -44f), new Vector2(64f, 64f));
        icon.preserveAspect = true;

        TMP_Text weaponName = CreateText("WeaponName", panel, new Vector2(0f, 1f), new Vector2(132f, -34f), new Vector2(160f, 34f), 24, TextAlignmentOptions.Left);
        TMP_Text ammoText = CreateText("AmmoText", panel, new Vector2(0f, 1f), new Vector2(132f, -70f), new Vector2(160f, 34f), 24, TextAlignmentOptions.Left);
        TMP_Text reloadText = CreateText("ReloadText", panel, new Vector2(0f, 1f), new Vector2(132f, -100f), new Vector2(160f, 26f), 18, TextAlignmentOptions.Left);
        reloadText.color = new Color(0.35f, 0.9f, 1f, 1f);

        Image progressBackground = CreateImage("ReloadProgressBackground", panel, new Vector2(0f, 0f), new Vector2(130f, 13f), new Vector2(220f, 8f));
        progressBackground.color = new Color(1f, 1f, 1f, 0.15f);

        Image progressFill = CreateImage("ReloadProgressFill", progressBackground.rectTransform, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(220f, 8f));
        progressFill.rectTransform.anchorMin = Vector2.zero;
        progressFill.rectTransform.anchorMax = Vector2.one;
        progressFill.rectTransform.offsetMin = Vector2.zero;
        progressFill.rectTransform.offsetMax = Vector2.zero;
        progressFill.type = Image.Type.Filled;
        progressFill.fillMethod = Image.FillMethod.Horizontal;
        progressFill.fillOrigin = 0;
        progressFill.color = new Color(0.35f, 0.9f, 1f, 0.9f);

        AmmoUI ammoUI = panel.gameObject.AddComponent<AmmoUI>();
        ammoUI.Bind(icon, weaponName, ammoText, reloadText, progressFill);
        return ammoUI;
    }

    private static ScoreUI CreateScorePanel(Transform parent)
    {
        RuntimeGameplayHud hud = parent.GetComponent<RuntimeGameplayHud>();
        RectTransform panel = CreatePanel("ScorePanel", parent, new Vector2(1f, 1f), new Vector2(-24f, -24f), new Vector2(360f, 108f));
        TMP_Text scoreText = CreateText("ScoreText", panel, new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(320f, 40f), 26, TextAlignmentOptions.Center);
        TMP_Text objectiveText = CreateText("ObjectiveText", panel, new Vector2(0.5f, 1f), new Vector2(0f, -76f), new Vector2(320f, 34f), 20, TextAlignmentOptions.Center);
        objectiveText.color = new Color(0.78f, 1f, 0.92f, 1f);

        if (hud != null)
            hud._objectiveText = objectiveText;

        ScoreUI scoreUI = panel.gameObject.AddComponent<ScoreUI>();
        scoreUI.Bind(scoreText);
        return scoreUI;
    }

    private static PlayerHUD CreateHealthPanel(Transform parent)
    {
        RectTransform panel = CreatePanel("HealthPanel", parent, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(520f, 70f));

        TMP_Text label = CreateText("HealthLabel", panel, new Vector2(0f, 0.5f), new Vector2(54f, 0f), new Vector2(80f, 36f), 22, TextAlignmentOptions.Center);
        label.text = "HP";
        label.color = new Color(1f, 0.9f, 0.88f, 1f);

        Image barBackground = CreateImage("HealthBarBackground", panel, new Vector2(0.5f, 0.5f), new Vector2(54f, 0f), new Vector2(360f, 24f));
        barBackground.color = new Color(0.22f, 0.04f, 0.05f, 0.9f);

        Image healthFill = CreateImage("HealthFill", barBackground.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        healthFill.rectTransform.anchorMin = Vector2.zero;
        healthFill.rectTransform.anchorMax = Vector2.one;
        healthFill.rectTransform.offsetMin = Vector2.zero;
        healthFill.rectTransform.offsetMax = Vector2.zero;
        healthFill.type = Image.Type.Filled;
        healthFill.fillMethod = Image.FillMethod.Horizontal;
        healthFill.fillOrigin = 0;
        healthFill.color = new Color(0.9f, 0.12f, 0.12f, 1f);

        TMP_Text healthText = CreateText("HealthText", panel, new Vector2(1f, 0.5f), new Vector2(-74f, 0f), new Vector2(128f, 36f), 22, TextAlignmentOptions.Center);

        PlayerHUD playerHUD = panel.gameObject.AddComponent<PlayerHUD>();
        playerHUD.BindHealthViews(panel, healthFill, null, healthText);
        return playerHUD;
    }

    public void BindPlayerHealth(PlayerHealth playerHealth)
    {
        PlayerHUD?.BindPlayerHealth(playerHealth);
    }

    public void SetObjective(string objective, bool visible)
    {
        if (_objectiveText == null)
            return;

        _objectiveText.text = objective ?? string.Empty;
        _objectiveText.gameObject.SetActive(visible && !string.IsNullOrWhiteSpace(objective));
    }

    private static RectTransform CreatePanel(string name, Transform parent, Vector2 anchor, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject panelObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObject.transform.SetParent(parent, false);

        RectTransform rect = panelObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(anchor.x, anchor.y);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Image background = panelObject.GetComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.35f);
        background.raycastTarget = false;

        return rect;
    }

    private static Image CreateImage(string name, Transform parent, Vector2 anchor, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Image image = imageObject.GetComponent<Image>();
        image.color = Color.white;
        image.raycastTarget = false;
        return image;
    }

    private static TMP_Text CreateText(string name, Transform parent, Vector2 anchor, Vector2 anchoredPosition, Vector2 size, float fontSize, TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.text = string.Empty;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }
}
