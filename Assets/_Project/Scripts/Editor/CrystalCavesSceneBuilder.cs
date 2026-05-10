#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using SciFiDungeon.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class CrystalCavesSceneBuilder
{
    private const string ScenePath = "Assets/_Project/Scenes/Level_01_CrystalCaves.unity";
    private const string LayoutPath = "Assets/_Project/ScriptableObjects/Levels/Level_01_CrystalCaves_Layout.asset";
    private const string LevelDefinitionPath = "Assets/_Project/ScriptableObjects/Levels/Level_01_CrystalCaves.asset";
    private const string TileFolder = "Assets/_Project/Tilemaps/Generated/CrystalCaves";
    private const string ArtFolder = "Assets/_Project/Art/Generated/CrystalCaves";
    private const string MainLevelSpritesPath = "Assets/RPGW_Caves/Sliced/MainLev2.0.png";
    private const string DecorativeSpritesPath = "Assets/RPGW_Caves/Sliced/decorative.png";
    private const string BlueCrystalSpritesPath = "Assets/RPGW_Caves/Animated/LedA.png";
    private const string GreenCrystalSpritesPath = "Assets/RPGW_Caves/Animated/LedC.png";
    private const string ExitSpritesPath = "Assets/RPGW_Caves/Animated/LedD.png";

    [MenuItem("Tools/Sci-Fi Dungeon/Crystal Caves/Create Level 01 Crystal Caves")]
    public static void CreateLevel01CrystalCaves()
    {
        EnsureProjectFolders();

        CrystalCavesTiles tiles = CreateCrystalCavesTiles();
        CrystalCavesLayout layout = CreateOrUpdateLayout(tiles);
        CreateOrUpdateLevelDefinition();
        CreateScene(layout);
        AddSceneToBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Created Level_01_CrystalCaves scene, layout asset, RPGW_Caves tiles, and build settings entry.");
    }

    [MenuItem("Tools/Sci-Fi Dungeon/Crystal Caves/Rebuild Open Crystal Caves Scene")]
    public static void RebuildOpenCrystalCavesScene()
    {
        CrystalCavesMapGenerator generator = Object.FindAnyObjectByType<CrystalCavesMapGenerator>();
        if (generator == null)
        {
            Debug.LogError("No CrystalCavesMapGenerator found in the open scene.");
            return;
        }

        generator.Rebuild();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    private static void EnsureProjectFolders()
    {
        string[] folders =
        {
            "Assets/_Project",
            "Assets/_Project/Scenes",
            "Assets/_Project/ScriptableObjects",
            "Assets/_Project/ScriptableObjects/Levels",
            "Assets/_Project/Tilemaps",
            "Assets/_Project/Tilemaps/Generated",
            TileFolder,
            "Assets/_Project/Art",
            "Assets/_Project/Art/Generated",
            ArtFolder
        };

        foreach (string folder in folders)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }
    }

    private static CrystalCavesLayout CreateOrUpdateLayout(CrystalCavesTiles tiles)
    {
        CrystalCavesLayout layout = AssetDatabase.LoadAssetAtPath<CrystalCavesLayout>(LayoutPath);
        if (layout == null)
        {
            layout = ScriptableObject.CreateInstance<CrystalCavesLayout>();
            AssetDatabase.CreateAsset(layout, LayoutPath);
        }

        layout.ResetToDefault();
        layout.AssignTiles(
            tiles.Ground,
            tiles.Wall,
            tiles.Void,
            tiles.Bridge,
            tiles.Collision,
            tiles.Rock,
            tiles.Stalagmite,
            tiles.BlueCrystal,
            tiles.GreenCrystal,
            tiles.Exit
        );

        EditorUtility.SetDirty(layout);
        return layout;
    }

    private static void CreateOrUpdateLevelDefinition()
    {
        LevelDefinition levelDefinition = AssetDatabase.LoadAssetAtPath<LevelDefinition>(LevelDefinitionPath);
        if (levelDefinition == null)
        {
            levelDefinition = ScriptableObject.CreateInstance<LevelDefinition>();
            AssetDatabase.CreateAsset(levelDefinition, LevelDefinitionPath);
        }

        SerializedObject serializedLevel = new SerializedObject(levelDefinition);
        serializedLevel.FindProperty("_id").stringValue = "level_01_crystal_caves";
        serializedLevel.FindProperty("_displayName").stringValue = "Level 01 - Crystal Caves";
        serializedLevel.FindProperty("_sceneName").stringValue = "Level_01_CrystalCaves";
        serializedLevel.FindProperty("_order").intValue = 1;
        serializedLevel.FindProperty("_objective").stringValue = "Cross the crystal caves, survive the bridge arena, and defeat the green crystal spawner.";
        serializedLevel.ApplyModifiedProperties();

        EditorUtility.SetDirty(levelDefinition);
    }

    private static void CreateScene(CrystalCavesLayout layout)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 18f;
        camera.backgroundColor = Color.black;
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        GameObject bootstrapperObject = new GameObject("SceneBootstrapper");
        bootstrapperObject.AddComponent<SceneBootstrapper>();

        GameObject generatorObject = new GameObject("CrystalCavesGenerator");
        CrystalCavesMapGenerator generator = generatorObject.AddComponent<CrystalCavesMapGenerator>();

        SerializedObject serializedGenerator = new SerializedObject(generator);
        serializedGenerator.FindProperty("_layout").objectReferenceValue = layout;
        serializedGenerator.ApplyModifiedPropertiesWithoutUndo();

        generator.Rebuild();

        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    private static void AddSceneToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        bool alreadyExists = false;
        for (int i = 0; i < scenes.Count; i++)
        {
            if (scenes[i].path == ScenePath)
            {
                scenes[i] = new EditorBuildSettingsScene(ScenePath, true);
                alreadyExists = true;
                break;
            }
        }

        if (!alreadyExists)
        {
            int insertIndex = Mathf.Min(1, scenes.Count);
            scenes.Insert(insertIndex, new EditorBuildSettingsScene(ScenePath, true));
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static CrystalCavesTiles CreateCrystalCavesTiles()
    {
        return new CrystalCavesTiles
        {
            Ground = CreateTileFromSprite("CrystalCaves_Ground", LoadSprite(MainLevelSpritesPath, "MainLev2.0_1100", 1100), new Color32(83, 74, 65, 255)),
            Wall = CreateTileFromSprite("CrystalCaves_Wall", LoadSprite(MainLevelSpritesPath, "MainLev2.0_900", 900), new Color32(45, 45, 50, 255)),
            Void = CreateTile("CrystalCaves_Void", new Color32(4, 5, 9, 255)),
            Bridge = CreateTileFromSprite("CrystalCaves_Bridge", LoadSprite(MainLevelSpritesPath, "MainLev2.0_1275", 1275), new Color32(101, 64, 36, 255)),
            Collision = CreateTile("CrystalCaves_Collision", new Color32(255, 0, 0, 255)),
            Rock = CreateTileFromSprite("CrystalCaves_Rock", LoadSprite(DecorativeSpritesPath, "decorative_144", 144), new Color32(70, 68, 65, 255)),
            Stalagmite = CreateTileFromSprite("CrystalCaves_Stalagmite", LoadSprite(DecorativeSpritesPath, "decorative_0", 0), new Color32(92, 91, 88, 255)),
            BlueCrystal = CreateTileFromSprite("CrystalCaves_BlueCrystal", LoadSprite(BlueCrystalSpritesPath, "LedA_0", 0), new Color32(35, 160, 255, 255)),
            GreenCrystal = CreateTileFromSprite("CrystalCaves_GreenCrystal", LoadSprite(GreenCrystalSpritesPath, "LedC_0", 0), new Color32(45, 220, 145, 255)),
            Exit = CreateTileFromSprite("CrystalCaves_Exit", LoadSprite(ExitSpritesPath, "LedD_0", 0), new Color32(220, 230, 180, 255))
        };
    }

    private static TileBase CreateTileFromSprite(string assetName, Sprite sprite, Color32 fallbackColor)
    {
        if (sprite == null)
        {
            return CreateTile(assetName, fallbackColor);
        }

        string tilePath = $"{TileFolder}/{assetName}.asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, tilePath);
        }

        tile.sprite = sprite;
        tile.color = Color.white;
        tile.colliderType = assetName == "CrystalCaves_Collision"
            ? Tile.ColliderType.Grid
            : Tile.ColliderType.None;
        EditorUtility.SetDirty(tile);

        return tile;
    }

    private static Sprite LoadSprite(string texturePath, string spriteName, int fallbackIndex)
    {
        Object[] sprites = AssetDatabase.LoadAllAssetRepresentationsAtPath(texturePath);
        Sprite indexedFallback = null;
        int spriteIndex = 0;

        foreach (Object asset in sprites)
        {
            if (asset is not Sprite sprite)
                continue;

            if (sprite.name == spriteName)
            {
                return sprite;
            }

            if (spriteIndex == fallbackIndex)
            {
                indexedFallback = sprite;
            }

            spriteIndex++;
        }

        if (indexedFallback != null)
        {
            return indexedFallback;
        }

        Sprite singleSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
        if (singleSprite != null)
        {
            return singleSprite;
        }

        Debug.LogWarning($"Could not find sprite '{spriteName}' in '{texturePath}'. Using generated fallback tile.");
        return null;
    }

    private static TileBase CreateTile(string assetName, Color32 color)
    {
        string tilePath = $"{TileFolder}/{assetName}.asset";
        Tile existingTile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
        if (existingTile != null)
        {
            return existingTile;
        }

        string texturePath = $"{ArtFolder}/{assetName}.png";
        if (!File.Exists(texturePath))
        {
            Texture2D texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            Color32[] pixels = new Color32[16 * 16];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            File.WriteAllBytes(texturePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
        }

        AssetDatabase.ImportAsset(texturePath);
        TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;
        tile.colliderType = assetName == "CrystalCaves_Collision"
            ? Tile.ColliderType.Grid
            : Tile.ColliderType.None;
        AssetDatabase.CreateAsset(tile, tilePath);

        return tile;
    }

    private struct CrystalCavesTiles
    {
        public TileBase Ground;
        public TileBase Wall;
        public TileBase Void;
        public TileBase Bridge;
        public TileBase Collision;
        public TileBase Rock;
        public TileBase Stalagmite;
        public TileBase BlueCrystal;
        public TileBase GreenCrystal;
        public TileBase Exit;
    }
}
#endif
