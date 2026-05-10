using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace SciFiDungeon.Core
{
    public enum CaveDecorationType
    {
        Rock,
        Stalagmite,
        BlueCrystal,
        GreenCrystal
    }

    public enum CaveSpawnPointType
    {
        PlayerStart,
        EnemySpawn,
        RangedEnemySpawn,
        PickupSpawn,
        BossSpawn,
        Exit
    }

    [Serializable]
    public class CaveRoomDefinition
    {
        public string Name;
        public Vector2Int Center;
        [Min(1)] public int RadiusX = 5;
        [Min(1)] public int RadiusY = 4;
        [Range(0f, 0.35f)] public float EdgeNoise = 0.12f;
    }

    [Serializable]
    public class CaveCorridorDefinition
    {
        public string Name;
        public Vector2Int From;
        public Vector2Int To;
        [Min(1)] public int Width = 2;
    }

    [Serializable]
    public class CaveVoidDefinition
    {
        public string Name;
        public RectInt Area;
    }

    [Serializable]
    public class CaveBridgeDefinition
    {
        public string Name;
        public RectInt Area;
    }

    [Serializable]
    public class CaveDecorationDefinition
    {
        public CaveDecorationType Type;
        public Vector2Int Position;
        public bool BlocksMovement;
    }

    [Serializable]
    public class CaveSpawnPointDefinition
    {
        public CaveSpawnPointType Type;
        public string Name;
        public Vector2Int Position;
    }

    [CreateAssetMenu(fileName = "Level_01_CrystalCaves_Layout", menuName = "Sci-Fi Dungeon/Crystal Caves Layout")]
    public class CrystalCavesLayout : ScriptableObject
    {
        [Header("Grid")]
        [SerializeField, Min(16)] private int _width = 76;
        [SerializeField, Min(16)] private int _height = 48;
        [SerializeField] private int _seed = 1711;

        [Header("Tile Assets")]
        [SerializeField] private TileBase _groundTile;
        [SerializeField] private TileBase _wallTile;
        [SerializeField] private TileBase _voidTile;
        [SerializeField] private TileBase _bridgeTile;
        [SerializeField] private TileBase _collisionTile;
        [SerializeField] private TileBase _rockTile;
        [SerializeField] private TileBase _stalagmiteTile;
        [SerializeField] private TileBase _blueCrystalTile;
        [SerializeField] private TileBase _greenCrystalTile;
        [SerializeField] private TileBase _exitTile;

        [Header("Layout")]
        [SerializeField] private List<CaveRoomDefinition> _rooms = new List<CaveRoomDefinition>();
        [SerializeField] private List<CaveCorridorDefinition> _corridors = new List<CaveCorridorDefinition>();
        [SerializeField] private List<CaveVoidDefinition> _voids = new List<CaveVoidDefinition>();
        [SerializeField] private List<CaveBridgeDefinition> _bridges = new List<CaveBridgeDefinition>();
        [SerializeField] private List<CaveDecorationDefinition> _decorations = new List<CaveDecorationDefinition>();
        [SerializeField] private List<CaveSpawnPointDefinition> _spawnPoints = new List<CaveSpawnPointDefinition>();

        public int Width => _width;
        public int Height => _height;
        public int Seed => _seed;

        public TileBase GroundTile => _groundTile;
        public TileBase WallTile => _wallTile;
        public TileBase VoidTile => _voidTile;
        public TileBase BridgeTile => _bridgeTile;
        public TileBase CollisionTile => _collisionTile != null ? _collisionTile : _wallTile;
        public TileBase RockTile => _rockTile;
        public TileBase StalagmiteTile => _stalagmiteTile;
        public TileBase BlueCrystalTile => _blueCrystalTile;
        public TileBase GreenCrystalTile => _greenCrystalTile;
        public TileBase ExitTile => _exitTile;

        public IReadOnlyList<CaveRoomDefinition> Rooms => _rooms;
        public IReadOnlyList<CaveCorridorDefinition> Corridors => _corridors;
        public IReadOnlyList<CaveVoidDefinition> Voids => _voids;
        public IReadOnlyList<CaveBridgeDefinition> Bridges => _bridges;
        public IReadOnlyList<CaveDecorationDefinition> Decorations => _decorations;
        public IReadOnlyList<CaveSpawnPointDefinition> SpawnPoints => _spawnPoints;

        [ContextMenu("Reset To Default Crystal Caves Layout")]
        public void ResetToDefault()
        {
            _width = 76;
            _height = 48;
            _seed = 1711;

            _rooms = new List<CaveRoomDefinition>
            {
                new CaveRoomDefinition { Name = "Safe Start", Center = new Vector2Int(8, 6), RadiusX = 5, RadiusY = 4, EdgeNoise = 0.08f },
                new CaveRoomDefinition { Name = "First Cover Room", Center = new Vector2Int(21, 16), RadiusX = 10, RadiusY = 7, EdgeNoise = 0.15f },
                new CaveRoomDefinition { Name = "Blue Crystal Nest", Center = new Vector2Int(23, 31), RadiusX = 9, RadiusY = 6, EdgeNoise = 0.18f },
                new CaveRoomDefinition { Name = "Bridge Approach", Center = new Vector2Int(35, 20), RadiusX = 6, RadiusY = 5, EdgeNoise = 0.12f },
                new CaveRoomDefinition { Name = "Post Bridge Arena", Center = new Vector2Int(53, 21), RadiusX = 11, RadiusY = 8, EdgeNoise = 0.17f },
                new CaveRoomDefinition { Name = "Green Crystal Boss Chamber", Center = new Vector2Int(62, 38), RadiusX = 9, RadiusY = 6, EdgeNoise = 0.12f }
            };

            _corridors = new List<CaveCorridorDefinition>
            {
                new CaveCorridorDefinition { Name = "Start Tunnel", From = new Vector2Int(11, 8), To = new Vector2Int(16, 13), Width = 2 },
                new CaveCorridorDefinition { Name = "First To Blue", From = new Vector2Int(21, 22), To = new Vector2Int(23, 26), Width = 2 },
                new CaveCorridorDefinition { Name = "First To Chasm", From = new Vector2Int(30, 17), To = new Vector2Int(35, 20), Width = 3 },
                new CaveCorridorDefinition { Name = "Bridge To Arena", From = new Vector2Int(42, 20), To = new Vector2Int(47, 20), Width = 3 },
                new CaveCorridorDefinition { Name = "Arena To Boss", From = new Vector2Int(58, 28), To = new Vector2Int(61, 33), Width = 3 },
                new CaveCorridorDefinition { Name = "Boss Exit", From = new Vector2Int(68, 40), To = new Vector2Int(72, 42), Width = 2 }
            };

            _voids = new List<CaveVoidDefinition>
            {
                new CaveVoidDefinition { Name = "Main Chasm", Area = new RectInt(38, 11, 10, 20) },
                new CaveVoidDefinition { Name = "Arena Pit", Area = new RectInt(56, 12, 8, 6) }
            };

            _bridges = new List<CaveBridgeDefinition>
            {
                new CaveBridgeDefinition { Name = "Wooden Chasm Bridge", Area = new RectInt(37, 19, 13, 3) }
            };

            _decorations = new List<CaveDecorationDefinition>
            {
                new CaveDecorationDefinition { Type = CaveDecorationType.Rock, Position = new Vector2Int(18, 15), BlocksMovement = true },
                new CaveDecorationDefinition { Type = CaveDecorationType.Rock, Position = new Vector2Int(23, 13), BlocksMovement = true },
                new CaveDecorationDefinition { Type = CaveDecorationType.Stalagmite, Position = new Vector2Int(25, 18), BlocksMovement = true },
                new CaveDecorationDefinition { Type = CaveDecorationType.Stalagmite, Position = new Vector2Int(20, 20), BlocksMovement = true },
                new CaveDecorationDefinition { Type = CaveDecorationType.BlueCrystal, Position = new Vector2Int(18, 32), BlocksMovement = false },
                new CaveDecorationDefinition { Type = CaveDecorationType.BlueCrystal, Position = new Vector2Int(23, 34), BlocksMovement = false },
                new CaveDecorationDefinition { Type = CaveDecorationType.BlueCrystal, Position = new Vector2Int(28, 30), BlocksMovement = false },
                new CaveDecorationDefinition { Type = CaveDecorationType.Rock, Position = new Vector2Int(51, 18), BlocksMovement = true },
                new CaveDecorationDefinition { Type = CaveDecorationType.Stalagmite, Position = new Vector2Int(56, 24), BlocksMovement = true },
                new CaveDecorationDefinition { Type = CaveDecorationType.Rock, Position = new Vector2Int(60, 20), BlocksMovement = true },
                new CaveDecorationDefinition { Type = CaveDecorationType.GreenCrystal, Position = new Vector2Int(58, 39), BlocksMovement = false },
                new CaveDecorationDefinition { Type = CaveDecorationType.GreenCrystal, Position = new Vector2Int(63, 41), BlocksMovement = false },
                new CaveDecorationDefinition { Type = CaveDecorationType.GreenCrystal, Position = new Vector2Int(66, 36), BlocksMovement = false }
            };

            _spawnPoints = new List<CaveSpawnPointDefinition>
            {
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.PlayerStart, Name = "PlayerStart", Position = new Vector2Int(7, 5) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.EnemySpawn, Name = "EnemySpawn_FirstRoom_01", Position = new Vector2Int(21, 17) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.EnemySpawn, Name = "EnemySpawn_FirstRoom_02", Position = new Vector2Int(27, 15) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.RangedEnemySpawn, Name = "EnemySpawn_Ranged_Blue_01", Position = new Vector2Int(20, 31) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.RangedEnemySpawn, Name = "EnemySpawn_Ranged_Blue_02", Position = new Vector2Int(27, 32) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.PickupSpawn, Name = "PickupSpawn_FirstRoom", Position = new Vector2Int(17, 19) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.EnemySpawn, Name = "EnemySpawn_Arena_01", Position = new Vector2Int(50, 22) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.EnemySpawn, Name = "EnemySpawn_Arena_02", Position = new Vector2Int(56, 17) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.RangedEnemySpawn, Name = "EnemySpawn_Arena_Ranged", Position = new Vector2Int(59, 25) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.PickupSpawn, Name = "PickupSpawn_Arena", Position = new Vector2Int(48, 18) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.EnemySpawn, Name = "EnemySpawn_FinalRoom_01", Position = new Vector2Int(58, 37) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.EnemySpawn, Name = "EnemySpawn_FinalRoom_02", Position = new Vector2Int(66, 37) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.BossSpawn, Name = "BossSpawn_GreenCrystal", Position = new Vector2Int(62, 38) },
                new CaveSpawnPointDefinition { Type = CaveSpawnPointType.Exit, Name = "Exit", Position = new Vector2Int(72, 42) }
            };
        }

        public void AssignTiles(
            TileBase ground,
            TileBase wall,
            TileBase voidTile,
            TileBase bridge,
            TileBase collision,
            TileBase rock,
            TileBase stalagmite,
            TileBase blueCrystal,
            TileBase greenCrystal,
            TileBase exit)
        {
            _groundTile = ground;
            _wallTile = wall;
            _voidTile = voidTile;
            _bridgeTile = bridge;
            _collisionTile = collision;
            _rockTile = rock;
            _stalagmiteTile = stalagmite;
            _blueCrystalTile = blueCrystal;
            _greenCrystalTile = greenCrystal;
            _exitTile = exit;
        }
    }
}
