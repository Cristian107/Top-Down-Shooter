using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace SciFiDungeon.Core
{
    public class CrystalCavesMapGenerator : MonoBehaviour
    {
        private enum CellKind
        {
            Wall,
            Ground,
            Void,
            Bridge
        }

        [SerializeField] private CrystalCavesLayout _layout;
        [SerializeField] private bool _clearBeforeRebuild = true;
        [SerializeField] private bool _createLevelExitTrigger = true;
        [SerializeField] private Vector3 _cellOffset = new Vector3(0.5f, 0.5f, 0f);

        private Grid _grid;
        private Tilemap _groundMap;
        private Tilemap _wallMap;
        private Tilemap _voidMap;
        private Tilemap _bridgeMap;
        private Tilemap _decorationMap;
        private Tilemap _collisionMap;
        private Transform _spawnRoot;

        public CrystalCavesLayout Layout => _layout;

        [ContextMenu("Rebuild Crystal Caves Map")]
        public void Rebuild()
        {
            if (_layout == null)
            {
                Debug.LogError("CrystalCavesMapGenerator needs a CrystalCavesLayout asset.", this);
                return;
            }

            if (_clearBeforeRebuild)
            {
                ClearChildren();
            }

            CreateTilemapHierarchy();
            EnsureCollisionTileUsesGridCollider();
            _grid.transform.position = new Vector3(-_layout.Width * 0.5f, -_layout.Height * 0.5f, 0f);

            CellKind[,] cells = BuildCellMap();
            PaintBaseTilemaps(cells);
            PaintDecorations();
            PaintCollision(cells);
            CreateSpawnPoints();
        }

        private CellKind[,] BuildCellMap()
        {
            CellKind[,] cells = new CellKind[_layout.Width, _layout.Height];

            for (int x = 0; x < _layout.Width; x++)
            {
                for (int y = 0; y < _layout.Height; y++)
                {
                    cells[x, y] = CellKind.Wall;
                }
            }

            foreach (CaveRoomDefinition room in _layout.Rooms)
            {
                CarveRoom(cells, room);
            }

            foreach (CaveCorridorDefinition corridor in _layout.Corridors)
            {
                CarveCorridor(cells, corridor);
            }

            foreach (CaveVoidDefinition voidArea in _layout.Voids)
            {
                FillRect(cells, voidArea.Area, CellKind.Void);
            }

            foreach (CaveBridgeDefinition bridge in _layout.Bridges)
            {
                FillRect(cells, bridge.Area, CellKind.Bridge);
            }

            foreach (CaveSpawnPointDefinition spawnPoint in _layout.SpawnPoints)
            {
                if (spawnPoint.Type != CaveSpawnPointType.Exit)
                {
                    SetCell(cells, spawnPoint.Position, CellKind.Ground);
                }
            }

            return cells;
        }

        private void CarveRoom(CellKind[,] cells, CaveRoomDefinition room)
        {
            System.Random random = new System.Random(_layout.Seed + room.Center.x * 31 + room.Center.y * 97);
            int minX = room.Center.x - room.RadiusX - 1;
            int maxX = room.Center.x + room.RadiusX + 1;
            int minY = room.Center.y - room.RadiusY - 1;
            int maxY = room.Center.y + room.RadiusY + 1;

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    float dx = (x - room.Center.x) / (float)room.RadiusX;
                    float dy = (y - room.Center.y) / (float)room.RadiusY;
                    float edge = 1f + ((float)random.NextDouble() - 0.5f) * room.EdgeNoise;

                    if ((dx * dx + dy * dy) <= edge)
                    {
                        SetCell(cells, new Vector2Int(x, y), CellKind.Ground);
                    }
                }
            }
        }

        private void CarveCorridor(CellKind[,] cells, CaveCorridorDefinition corridor)
        {
            int steps = Mathf.Max(Mathf.Abs(corridor.To.x - corridor.From.x), Mathf.Abs(corridor.To.y - corridor.From.y));
            steps = Mathf.Max(1, steps);

            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                int x = Mathf.RoundToInt(Mathf.Lerp(corridor.From.x, corridor.To.x, t));
                int y = Mathf.RoundToInt(Mathf.Lerp(corridor.From.y, corridor.To.y, t));
                PaintBrush(cells, new Vector2Int(x, y), corridor.Width, CellKind.Ground);
            }
        }

        private void PaintBrush(CellKind[,] cells, Vector2Int center, int radius, CellKind kind)
        {
            for (int x = center.x - radius; x <= center.x + radius; x++)
            {
                for (int y = center.y - radius; y <= center.y + radius; y++)
                {
                    if (Vector2Int.Distance(center, new Vector2Int(x, y)) <= radius)
                    {
                        SetCell(cells, new Vector2Int(x, y), kind);
                    }
                }
            }
        }

        private void FillRect(CellKind[,] cells, RectInt rect, CellKind kind)
        {
            for (int x = rect.xMin; x < rect.xMax; x++)
            {
                for (int y = rect.yMin; y < rect.yMax; y++)
                {
                    SetCell(cells, new Vector2Int(x, y), kind);
                }
            }
        }

        private void SetCell(CellKind[,] cells, Vector2Int position, CellKind kind)
        {
            if (!IsInBounds(position))
                return;

            cells[position.x, position.y] = kind;
        }

        private void PaintBaseTilemaps(CellKind[,] cells)
        {
            for (int x = 0; x < _layout.Width; x++)
            {
                for (int y = 0; y < _layout.Height; y++)
                {
                    Vector3Int tilePosition = new Vector3Int(x, y, 0);

                    switch (cells[x, y])
                    {
                        case CellKind.Ground:
                            SetTile(_groundMap, tilePosition, _layout.GroundTile);
                            break;
                        case CellKind.Wall:
                            SetTile(_wallMap, tilePosition, _layout.WallTile);
                            break;
                        case CellKind.Void:
                            SetTile(_voidMap, tilePosition, _layout.VoidTile);
                            break;
                        case CellKind.Bridge:
                            SetTile(_voidMap, tilePosition, _layout.VoidTile);
                            SetTile(_bridgeMap, tilePosition, _layout.BridgeTile);
                            break;
                    }
                }
            }
        }

        private void PaintDecorations()
        {
            foreach (CaveDecorationDefinition decoration in _layout.Decorations)
            {
                TileBase tile = decoration.Type switch
                {
                    CaveDecorationType.Rock => _layout.RockTile,
                    CaveDecorationType.Stalagmite => _layout.StalagmiteTile,
                    CaveDecorationType.BlueCrystal => _layout.BlueCrystalTile,
                    CaveDecorationType.GreenCrystal => _layout.GreenCrystalTile,
                    _ => null
                };

                SetTile(_decorationMap, ToTilePosition(decoration.Position), tile);

                if (decoration.BlocksMovement)
                {
                    SetTile(_collisionMap, ToTilePosition(decoration.Position), _layout.CollisionTile);
                }
            }
        }

        private void PaintCollision(CellKind[,] cells)
        {
            for (int x = 0; x < _layout.Width; x++)
            {
                for (int y = 0; y < _layout.Height; y++)
                {
                    if (cells[x, y] == CellKind.Wall || cells[x, y] == CellKind.Void)
                    {
                        SetTile(_collisionMap, new Vector3Int(x, y, 0), _layout.CollisionTile);
                    }
                }
            }
        }

        private void CreateSpawnPoints()
        {
            foreach (CaveSpawnPointDefinition spawnPoint in _layout.SpawnPoints)
            {
                GameObject marker = new GameObject(string.IsNullOrEmpty(spawnPoint.Name) ? spawnPoint.Type.ToString() : spawnPoint.Name);
                marker.transform.SetParent(_spawnRoot);
                marker.transform.position = GridToWorld(spawnPoint.Position);

                if (spawnPoint.Type == CaveSpawnPointType.Exit)
                {
                    SetTile(_decorationMap, ToTilePosition(spawnPoint.Position), _layout.ExitTile);
                    if (_createLevelExitTrigger)
                    {
                        BoxCollider2D trigger = marker.AddComponent<BoxCollider2D>();
                        trigger.isTrigger = true;
                        LevelExit levelExit = marker.AddComponent<LevelExit>();
                        levelExit.Configure(false, false, "MainMenu");
                    }
                }
            }
        }

        private Vector3 GridToWorld(Vector2Int gridPosition)
        {
            return _grid.transform.position + new Vector3(gridPosition.x, gridPosition.y, 0f) + _cellOffset;
        }

        private Vector3Int ToTilePosition(Vector2Int gridPosition)
        {
            return new Vector3Int(gridPosition.x, gridPosition.y, 0);
        }

        private bool IsInBounds(Vector2Int position)
        {
            return position.x >= 0
                && position.x < _layout.Width
                && position.y >= 0
                && position.y < _layout.Height;
        }

        private void SetTile(Tilemap tilemap, Vector3Int position, TileBase tile)
        {
            if (tilemap != null && tile != null)
            {
                tilemap.SetTile(position, tile);
            }
        }

        private void CreateTilemapHierarchy()
        {
            _grid = CreateGrid();
            _groundMap = CreateTilemap("Ground", 0, false);
            _voidMap = CreateTilemap("Void", 1, false);
            _bridgeMap = CreateTilemap("Bridge", 2, false);
            _wallMap = CreateTilemap("Walls", 3, false);
            _decorationMap = CreateTilemap("Decorations", 4, false);
            _collisionMap = CreateTilemap("Collision", 5, true);

            GameObject spawnRootObject = new GameObject("SpawnPoints");
            spawnRootObject.transform.SetParent(transform);
            _spawnRoot = spawnRootObject.transform;
        }

        private void EnsureCollisionTileUsesGridCollider()
        {
            if (_layout.CollisionTile is Tile collisionTile)
            {
                collisionTile.colliderType = Tile.ColliderType.Grid;
            }
        }

        private Grid CreateGrid()
        {
            GameObject gridObject = new GameObject("Grid");
            gridObject.transform.SetParent(transform);
            return gridObject.AddComponent<Grid>();
        }

        private Tilemap CreateTilemap(string mapName, int sortingOrder, bool collisionOnly)
        {
            GameObject mapObject = new GameObject(mapName);
            mapObject.transform.SetParent(_grid.transform);

            if (collisionOnly)
            {
                int wallLayer = LayerMask.NameToLayer("Wall");
                if (wallLayer >= 0)
                    mapObject.layer = wallLayer;
            }

            Tilemap tilemap = mapObject.AddComponent<Tilemap>();
            TilemapRenderer renderer = mapObject.AddComponent<TilemapRenderer>();
            renderer.sortingOrder = sortingOrder;
            renderer.enabled = !collisionOnly;

            if (collisionOnly)
            {
                Rigidbody2D rigidbody2D = mapObject.AddComponent<Rigidbody2D>();
                rigidbody2D.bodyType = RigidbodyType2D.Static;

                TilemapCollider2D tilemapCollider = mapObject.AddComponent<TilemapCollider2D>();
                CompositeCollider2D compositeCollider = mapObject.AddComponent<CompositeCollider2D>();
                tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
                compositeCollider.geometryType = CompositeCollider2D.GeometryType.Polygons;
            }

            return tilemap;
        }

        private void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);

                if (Application.isPlaying)
                    Destroy(child.gameObject);
                else
                    DestroyImmediate(child.gameObject);
            }
        }
    }
}
