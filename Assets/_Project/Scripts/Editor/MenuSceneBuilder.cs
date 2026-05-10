#if UNITY_EDITOR
using System.Collections.Generic;
using SciFiDungeon.Core;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MenuSceneBuilder
{
    private const string MainMenuPath = "Assets/_Project/Scenes/MainMenu.unity";
    private const string MissionSelectPath = "Assets/_Project/Scenes/MissionSelect.unity";
    private const string LevelOnePath = "Assets/_Project/Scenes/Level_01_CrystalCaves.unity";
    private const string LevelTwoPath = "Assets/_Project/Scenes/Level_02_CaveBridge.unity";
    private const string TestArenaPath = "Assets/_Project/Scenes/TestArena.unity";

    private static readonly Color Background = new Color(0.015f, 0.02f, 0.028f, 1f);
    private static readonly Color Panel = new Color(0.035f, 0.052f, 0.072f, 0.92f);
    private static readonly Color PanelSoft = new Color(0.06f, 0.09f, 0.115f, 0.82f);
    private static readonly Color Cyan = new Color(0.18f, 0.82f, 1f, 1f);
    private static readonly Color Green = new Color(0.28f, 1f, 0.66f, 1f);
    private static readonly Color Amber = new Color(1f, 0.68f, 0.24f, 1f);

    private static Sprite _uiSprite;

    [MenuItem("Sci-Fi Dungeon/Build Menu Scenes")]
    public static void BuildAll()
    {
        _uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        BuildMainMenu();
        BuildMissionSelect();
        EnsureBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
    }

    private static void BuildMainMenu()
    {
        EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
        EnsureCamera();
        EnsureGameSystem();
        EnsureEventSystem();

        Canvas canvas = BuildCanvas("Canvas");
        MainMenuController controller = EnsureComponent<MainMenuController>(canvas.gameObject);

        CreateImage("CaveBackdrop", canvas.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, Background);
        CreateImage("TopMist", canvas.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 190f), new Color(0.03f, 0.13f, 0.16f, 0.5f));
        CreateImage("BottomStoneBand", canvas.transform, Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 220f), new Color(0.08f, 0.06f, 0.045f, 0.82f));

        RectTransform titlePanel = CreateImage("TitlePanel", canvas.transform, new Vector2(0.5f, 0.58f), new Vector2(0.5f, 0.58f), new Vector2(0.5f, 0.5f), new Vector2(-340f, 50f), new Vector2(690f, 420f), Panel).rectTransform;
        CreateImage("TitleAccentLeft", titlePanel, Vector2.zero, new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(8f, 0f), Cyan);

        TMP_Text title = CreateText("Title", titlePanel, "SCI-FI\nDUNGEON", 78f, Color.white, TextAlignmentOptions.Left, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, 1f), new Vector2(48f, -54f), new Vector2(580f, 190f));
        title.fontStyle = FontStyles.Bold;
        title.lineSpacing = -16f;
        CreateText("Subtitle", titlePanel, "Dark cave shooter", 28f, new Color(0.75f, 0.95f, 1f, 1f), TextAlignmentOptions.Left, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, 1f), new Vector2(52f, -246f), new Vector2(560f, 44f));
        CreateImage("CrystalGlowA", titlePanel, Vector2.one, Vector2.one, Vector2.one, new Vector2(-72f, 44f), new Vector2(90f, 180f), new Color(0.1f, 0.85f, 1f, 0.42f));
        CreateImage("CrystalGlowB", titlePanel, Vector2.one, Vector2.one, Vector2.one, new Vector2(-138f, 34f), new Vector2(55f, 125f), new Color(0.12f, 1f, 0.52f, 0.32f));

        RectTransform buttonPanel = CreateImage("ButtonPanel", canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(430f, -6f), new Vector2(420f, 420f), PanelSoft).rectTransform;
        CreateText("MenuLabel", buttonPanel, "Meniu principal", 30f, new Color(0.72f, 1f, 0.9f, 1f), TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f), new Vector2(360f, 44f));

        Button start = CreateButton("Start", buttonPanel, "START", new Vector2(0f, 80f), new Vector2(320f, 70f), new Color(0.08f, 0.36f, 0.44f, 1f), Cyan);
        Button arena = CreateButton("TestArena", buttonPanel, "TEST ARENA", new Vector2(0f, -16f), new Vector2(320f, 70f), new Color(0.1f, 0.22f, 0.25f, 1f), Green);
        Button quit = CreateButton("Iesire", buttonPanel, "IESIRE", new Vector2(0f, -112f), new Vector2(320f, 70f), new Color(0.32f, 0.12f, 0.1f, 1f), Amber);

        UnityEventTools.AddPersistentListener(start.onClick, controller.StartNewGame);
        UnityEventTools.AddPersistentListener(arena.onClick, controller.OpenTestArena);
        UnityEventTools.AddPersistentListener(quit.onClick, controller.QuitGame);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), MainMenuPath);
    }

    private static void BuildMissionSelect()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EnsureCamera();
        EnsureGameSystem();
        EnsureEventSystem();

        Canvas canvas = BuildCanvas("Canvas");
        MissionSelectController controller = EnsureComponent<MissionSelectController>(canvas.gameObject);

        CreateImage("CaveBackdrop", canvas.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, Background);
        CreateImage("StoneFloorBand", canvas.transform, Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 260f), new Color(0.06f, 0.055f, 0.05f, 0.88f));
        CreateText("MissionTitle", canvas.transform, "ALEGE NIVELUL", 66f, Color.white, TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -92f), new Vector2(900f, 90f)).fontStyle = FontStyles.Bold;
        CreateText("MissionSubtitle", canvas.transform, "Selecteaza misiunea si intra in pestera", 28f, new Color(0.72f, 0.95f, 1f, 1f), TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -164f), new Vector2(840f, 44f));

        RectTransform cards = CreateImage("MissionCards", canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(1160f, 430f), new Color(0.025f, 0.04f, 0.055f, 0.7f)).rectTransform;

        RectTransform cardOne = CreateImage("CrystalCavesCard", cards, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(70f, 0f), new Vector2(480f, 300f), Panel).rectTransform;
        CreateImage("CrystalAccent", cardOne, Vector2.zero, new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(8f, 0f), Cyan);
        CreateText("CardOneTitle", cardOne, "Misiunea I", 34f, Color.white, TextAlignmentOptions.Left, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, 1f), new Vector2(38f, -34f), new Vector2(390f, 48f)).fontStyle = FontStyles.Bold;
        CreateText("CardOneName", cardOne, "Crystal Caves", 28f, new Color(0.72f, 1f, 0.92f, 1f), TextAlignmentOptions.Left, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, 1f), new Vector2(38f, -90f), new Vector2(390f, 40f));
        Button levelOne = CreateButton("LoadLevelOne", cardOne, "INTRA", new Vector2(0f, -92f), new Vector2(330f, 68f), new Color(0.08f, 0.34f, 0.42f, 1f), Cyan);

        RectTransform cardTwo = CreateImage("CaveBridgeCard", cards, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-70f, 0f), new Vector2(480f, 300f), Panel).rectTransform;
        CreateImage("BridgeAccent", cardTwo, Vector2.zero, new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(8f, 0f), Green);
        CreateText("CardTwoTitle", cardTwo, "Misiunea II", 34f, Color.white, TextAlignmentOptions.Left, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, 1f), new Vector2(38f, -34f), new Vector2(390f, 48f)).fontStyle = FontStyles.Bold;
        CreateText("CardTwoName", cardTwo, "Cave Bridge", 28f, new Color(0.76f, 1f, 0.82f, 1f), TextAlignmentOptions.Left, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, 1f), new Vector2(38f, -90f), new Vector2(390f, 40f));
        Button levelTwo = CreateButton("LoadLevelTwo", cardTwo, "INTRA", new Vector2(0f, -92f), new Vector2(330f, 68f), new Color(0.09f, 0.30f, 0.18f, 1f), Green);

        Button back = CreateButton("Back", canvas.transform, "INAPOI", new Vector2(-760f, -430f), new Vector2(240f, 62f), new Color(0.17f, 0.16f, 0.16f, 1f), Amber);

        UnityEventTools.AddPersistentListener(levelOne.onClick, controller.LoadLevelOne);
        UnityEventTools.AddPersistentListener(levelTwo.onClick, controller.LoadLevelTwo);
        UnityEventTools.AddPersistentListener(back.onClick, controller.BackToMainMenu);

        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), MissionSelectPath);
    }

    private static Button CreateButton(string name, Transform parent, string text, Vector2 anchoredPosition, Vector2 size, Color normalColor, Color highlightColor)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        RectTransform rect = obj.GetComponent<RectTransform>();
        SetRect(rect, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPosition, size);

        Image image = obj.GetComponent<Image>();
        image.sprite = _uiSprite;
        image.type = Image.Type.Sliced;
        image.color = normalColor;

        Button button = obj.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = highlightColor;
        colors.pressedColor = new Color(highlightColor.r * 0.7f, highlightColor.g * 0.7f, highlightColor.b * 0.7f, 1f);
        colors.selectedColor = highlightColor;
        colors.disabledColor = new Color(0.12f, 0.12f, 0.12f, 0.5f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        TMP_Text label = CreateText("Label", obj.transform, text, 28f, Color.white, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        label.fontStyle = FontStyles.Bold;
        label.margin = new Vector4(20f, 0f, 20f, 0f);

        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        return button;
    }

    private static Canvas BuildCanvas(string name)
    {
        GameObject canvasObject = GameObject.Find(name);
        if (canvasObject == null)
            canvasObject = new GameObject(name, typeof(RectTransform));

        Canvas canvas = EnsureComponent<Canvas>(canvasObject);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = EnsureComponent<CanvasScaler>(canvasObject);
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        EnsureComponent<GraphicRaycaster>(canvasObject);
        RectTransform rect = canvasObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        for (int i = canvasObject.transform.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(canvasObject.transform.GetChild(i).gameObject);

        return canvas;
    }

    private static Image CreateImage(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = obj.GetComponent<RectTransform>();
        SetRect(rect, parent, anchorMin, anchorMax, pivot, anchoredPosition, size);

        Image image = obj.GetComponent<Image>();
        image.sprite = _uiSprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static TMP_Text CreateText(string name, Transform parent, string text, float fontSize, Color color, TextAlignmentOptions alignment, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform rect = obj.GetComponent<RectTransform>();
        SetRect(rect, parent, anchorMin, anchorMax, pivot, anchoredPosition, size);

        TMP_Text label = obj.GetComponent<TMP_Text>();
        label.text = text;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = alignment;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.raycastTarget = false;
        return label;
    }

    private static RectTransform SetRect(RectTransform rect, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        return rect;
    }

    private static void EnsureCamera()
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
        }

        EnsureComponent<AudioListener>(camera.gameObject);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Background;
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.transform.position = new Vector3(0f, 0f, -10f);
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null)
            return;

        GameObject eventObject = new GameObject("EventSystem");
        eventObject.AddComponent<EventSystem>();
        eventObject.AddComponent<StandaloneInputModule>();
    }

    private static void EnsureGameSystem()
    {
        GameObject gameSystem = GameObject.Find("GameSystem");
        if (gameSystem == null)
            gameSystem = new GameObject("GameSystem");

        EnsureComponent<SceneBootstrapper>(gameSystem);
        EnsureComponent<GameManager>(gameSystem);
        EnsureComponent<LevelManager>(gameSystem);
        EnsureComponent<AudioManager>(gameSystem);
        EnsureComponent<UIManager>(gameSystem);
    }

    private static T EnsureComponent<T>(GameObject gameObject) where T : Component
    {
        T component = gameObject.GetComponent<T>();
        if (component == null)
            component = gameObject.AddComponent<T>();
        return component;
    }

    private static void EnsureBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        AddOrMoveEnabled(scenes, MainMenuPath, 0);
        AddOrMoveEnabled(scenes, MissionSelectPath, 1);
        AddOrMoveEnabled(scenes, LevelOnePath, 2);
        AddOrMoveEnabled(scenes, LevelTwoPath, 3);
        AddOrMoveEnabled(scenes, TestArenaPath, 4);

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void AddOrMoveEnabled(List<EditorBuildSettingsScene> scenes, string path, int targetIndex)
    {
        int existingIndex = scenes.FindIndex(scene => scene.path == path);
        EditorBuildSettingsScene sceneEntry = existingIndex >= 0
            ? scenes[existingIndex]
            : new EditorBuildSettingsScene(path, true);

        sceneEntry.enabled = true;

        if (existingIndex >= 0)
            scenes.RemoveAt(existingIndex);

        targetIndex = Mathf.Clamp(targetIndex, 0, scenes.Count);
        scenes.Insert(targetIndex, sceneEntry);
    }
}
#endif
