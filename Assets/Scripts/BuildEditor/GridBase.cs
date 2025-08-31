using System.Collections.Generic;
using UnityEngine;

namespace BuildEditor
{
    public class GridBase : MonoBehaviour
    {
        #region Singleton

        private static GridBase _instance;

        public static GridBase GetInstance()
        {
            return _instance;
        }

        #endregion Singleton

        #region MembersVisibleToInspector

        [Tooltip("Where the tiles will be placed")]
        public GameObject Parent;

        public GameObject TilePrefab;

        public int SizeX;
        public int SizeZ;

        [Tooltip("Should be the same like the TilePrefab scale for fluid transitions between tiles")]
        public float Offset = 1;

        #endregion MembersVisibleToInspector

        public GridTile[,] Grid { get; private set; }

        public GridTile GetTile(int x, int z)
        {
            return Grid[x, z];
        }

        public GridTile GetTileFromWorldPosition(Vector3 worldPosition)
        {
            var worldX = worldPosition.x;
            var worldZ = worldPosition.z;

            worldX /= Offset;
            worldZ /= Offset;

            var x = Mathf.RoundToInt(worldX);
            var z = Mathf.RoundToInt(worldZ);

            x = x >= SizeX ? SizeX - 1 :
                x < 0 ? 0 :
                x;

            z = z >= SizeZ ? SizeZ - 1 :
                z < 0 ? 0 :
                z;

            return Grid[x, z];
        }

        public List<GridTile> GetTilesUsedByObject(LevelObject o)
        {
            var tiles = new List<GridTile>();
            for (var x = 0; x < o.TileSizeX; x++)
            {
                for (var z = 0; z < o.TileSizeZ; z++)
                {
                    tiles.Add(Grid[o.GridPositionX + x, o.GridPositionZ + z]);
                }
            }

            return tiles;
        }

        public void PlaceObject(LevelObject obj)
        {
            var tiles = GetTilesUsedByObject(obj);
            tiles.ForEach(
                tile =>
                {
                    tile.Renderer.material.SetColor("_Color", Color.red); // ToDo just for now
                    tile.PlaceObject(obj);
                    if (obj.IsBlockingLight)
                    {
                        tile.ModelVisualization.layer = LayerMask.NameToLayer("OutsideObject");
                    }
                }
            );
        }

        public void RemovePlacedObject(LevelObject obj)
        {
            var tiles = GetTilesUsedByObject(obj);
            tiles.ForEach(
                tile =>
                {
                    tile.Renderer.material.SetColor("_Color", Color.green); // ToDo just for now
                    tile.RemovePlacedObject();
                    tile.ModelVisualization.layer = LayerMask.NameToLayer("Grid");
                }
            );
        }

        #region GridCreation

        private void CreateGrid()
        {
            Grid = new GridTile[SizeX, SizeZ];

            for (var x = 0; x < SizeX; x++)
            {
                for (var z = 0; z < SizeZ; z++)
                {
                    var tileModel = CreateTileModel(x, z);
                    var tile = new GridTile(x, z, tileModel);
                    Grid[x, z] = tile;
                }
            }
        }

        private GameObject CreateTileModel(float x, float z)
        {
            var gridTileModel = Instantiate(
                TilePrefab,
                new Vector3(x * Offset, 0, z * Offset),
                Quaternion.Euler(90, 0, 0)
            );
            gridTileModel.name = "GridTile_" + x + "_" + z;
            gridTileModel.transform.SetParent(Parent.transform);

            return gridTileModel;
        }

        private void CreateBoxCollision()
        {
            var obj = new GameObject();
            obj.AddComponent<BoxCollider>();
            obj.GetComponent<BoxCollider>().size = new Vector3(SizeX * Offset, 0.1f, SizeZ * Offset);
            obj.transform.position = new Vector3(SizeX * Offset / 2 - 1, 0, SizeZ * Offset / 2 - 1);
            obj.transform.SetParent(Parent.transform);
            obj.name = "BoxCollider";
        }

        #endregion GridCreation

        #region UnityEvents

        private void Awake()
        {
            _instance = this;
            CreateGrid();
            CreateBoxCollision();
        }

        #endregion UnityEvents
    }
}