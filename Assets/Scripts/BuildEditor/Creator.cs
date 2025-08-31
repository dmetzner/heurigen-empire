using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BuildEditor
{
    public class Creator : MonoBehaviour
    {
        #region Singleton

        private static Creator _instance;

        public static Creator GetInstance()
        {
            return _instance;
        }

        #endregion Singleton

        //public Texture2D RemoveObjectsCursorTexture;

        public GameObject ObjectContainer;

        private bool objectSelected;
        private bool textureSelected;
        private bool deleteObj;
        private bool moveObj;
        private bool moving;

        private Vector3 mousePosition;

        private LevelObject previewObject;
        private string previewPrefabId;
        private string previewMaterialId;

        private GridTile oldSelectedTile;
        private Material oldTileMaterial;

        private LevelObject moveObject;
        private int moveObjectOriginalGridPositionX;
        private int moveObjectOriginalGridPositionZ;

        private List<LevelObject> inSceneObjects = new List<LevelObject>();

        private GridBase gridBase;
        private BuildManager manager;
        private ResourceManager resourceManager;
        private InterfaceManager ui;

        public void ClearScene()
        {
            Reset();

            var tmp = new List<LevelObject>();
            manager.InSceneLevelObjects.ForEach(o => tmp.Add(o));
            tmp.ForEach(DeleteSceneObject);
            tmp.Clear();

            var tiles = gridBase.Grid.Cast<GridTile>().ToList();
            tiles.ForEach(tile => tile.Renderer.material = resourceManager.GetMaterial("Default"));

            manager.ResetInventory();
        }

        public void PlaceMaterial(GridTile tile, string materialId)
        {
            tile.Renderer.material = resourceManager.GetMaterialBase(materialId).Material;
        }

        #region UIMethods

        public void EnableObjectDeletion()
        {
            Reset();
            // Cursor.SetCursor(RemoveObjectsCursorTexture, Vector2.zero, CursorMode.Auto);
            deleteObj = true;
        }

        public void EnableObjectMovement()
        {
            Reset();
            moveObj = true;
        }

        public void PassGameObjectToSelection(string id)
        {
            Reset();
            objectSelected = true;
            previewPrefabId = id;
        }

        public void PassTextureToSelection(string id)
        {
            Reset();
            textureSelected = true;
            previewMaterialId = id;
        }

        #endregion UIMethods

        public void PlaceObject(LevelObject o)
        {
            gridBase.PlaceObject(o);
        }

        public LevelObject CreateLevelObject(string prefabId, GridTile tile, int rotations)
        {
            var modelVisualization = Instantiate(
                resourceManager.GetObjectBase(prefabId).Prefab,
                Vector3.zero,
                Quaternion.identity
            );
            modelVisualization.transform.SetParent(ObjectContainer.transform);
            var obj = modelVisualization.GetComponent<LevelObject>();
            obj.Initialize(tile, rotations, modelVisualization);
            return obj;
        }

        public void Reset()
        {
            if (previewObject != null)
            {
                previewObject.Destroy();
                previewObject = null;
            }

            if (moving)
            {
                moveObject.UpdatePosition(gridBase.GetTile(moveObjectOriginalGridPositionX, moveObjectOriginalGridPositionZ));
                moveObject.ToggleHighlighter(moveObject.transform, false);
            }

            moveObj = false;
            moving = false;

            if (oldSelectedTile != null)
            {
                oldSelectedTile.Renderer.material = oldTileMaterial;
                oldSelectedTile = null;
            }

            objectSelected = false;
            textureSelected = false;
            deleteObj = false;
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }

        private static LevelObject GetLevelObjectFromMousePosition()
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            LevelObject obj = null;

            if (Physics.Raycast(ray, out var hit, Mathf.Infinity))
            {
                obj = hit.collider.GetComponentInParent<LevelObject>();
            }

            return obj;
        }

        private void DeleteObjects()
        {
            if (!deleteObj)
            {
                return;
            }

            var selectedObject = GetLevelObjectFromMousePosition();

            if (selectedObject == null || selectedObject.IsFixed)
            {
                return;
            }

            if (Input.GetMouseButton(0) && !ui.MouseOverUiElement)
            {
                DeleteSceneObject(selectedObject);
            }
        }

        private void DeleteSceneObject(LevelObject obj)
        {
            if (obj == null)
            {
                return;
            }
            gridBase.RemovePlacedObject(obj);
            manager.SellObject(obj);
        }

        private void MoveObjects()
        {
            if (!moveObj)
            {
                return;
            }

            if (!moving)
            {
                if (Input.GetMouseButton(0) && !ui.MouseOverUiElement)
                {
                    // ToDo Highlight the object
                    moveObject = GetLevelObjectFromMousePosition();
                    if (moveObject == null || moveObject.IsFixed)
                    {
                        return;
                    }
                    moving = true;
                    gridBase.RemovePlacedObject(moveObject);
                    moveObject.ToggleHighlighter(moveObject.transform, true);
                    moveObjectOriginalGridPositionX = moveObject.GridPositionX;
                    moveObjectOriginalGridPositionZ = moveObject.GridPositionZ;
                }
            }
            else
            {
                var selectedTile = GetTileFromMousePosition();
                moveObject.UpdatePosition(selectedTile);

                if (!Input.GetMouseButton(0))
                {
                    var origTile = gridBase.GetTile(moveObjectOriginalGridPositionX, moveObjectOriginalGridPositionZ);

                    moveObject.UpdatePosition(selectedTile);

                    if (!IsEnoughSpaceForObject(moveObject))
                    {
                        moveObject.UpdatePosition(origTile);
                    }
                    else
                    {
                        manager.MoveObject(moveObject, origTile);
                        PlaceObject(moveObject);
                    }
                    moveObject.ToggleHighlighter(moveObject.transform, false);
                    moveObj = true;
                    moving = false;
                }
            }
        }

        private GridTile GetTileFromMousePosition()
        {
            UpdateMousePosition();
            return gridBase.GetTileFromWorldPosition(mousePosition);
        }

        private void PlaceSelectedObject()
        {
            if (!objectSelected)
            {
                return;
            }

            var selectedTile = GetTileFromMousePosition();

            if (previewObject == null)
            {
                previewObject = CreateLevelObject(previewPrefabId, selectedTile, 0);
                previewObject.ToggleHighlighter(previewObject.transform, true);
            }

            previewObject.UpdatePosition(selectedTile);

            if (Input.GetMouseButton(0) && !ui.MouseOverUiElement)
            {
                if (!IsEnoughSpaceForObject(previewObject))
                {
                    Debug.Log("You don't have enough space, My Lord");
                    return; // ToDo highlight red; not enough space left
                }

                if (!manager.HasEnoughBudgetForObject(previewObject.Id))
                {
                    Debug.Log("You don't have enough gold, My Lord");
                    return; // ToDo highlight red; not enough money
                }

                var objectToPlace = CreateLevelObject(previewObject.Id, selectedTile, previewObject.AppliedRotations);
                manager.PurchaseObject(objectToPlace);
                PlaceObject(objectToPlace);
            }
        }

        private void PlaceSelectedMaterial()
        {
            if (!textureSelected)
            {
                return;
            }

            var selectedTile = GetTileFromMousePosition();

            var newMaterial = resourceManager.GetMaterial(previewMaterialId);

            if (oldSelectedTile != null && oldSelectedTile != selectedTile)
            {
                oldSelectedTile.Renderer.material = oldTileMaterial;
                oldSelectedTile = null;
            }

            if (oldSelectedTile == null)
            {
                oldSelectedTile = selectedTile;
                oldTileMaterial = selectedTile.Renderer.sharedMaterial;
            }

            selectedTile.Renderer.material = newMaterial;

            if (Input.GetMouseButton(0) && !ui.MouseOverUiElement)
            {
                if (!manager.HasEnoughBudgetForMaterial(previewMaterialId))
                {
                    Debug.Log("You don't have enough gold, My Lord");
                    return; // ToDo highlight red; not enough money
                }

                if (oldTileMaterial == newMaterial)
                {
                    return; // This tile already has this material -> nothing to do here
                }

                manager.PurchaseMaterial(previewMaterialId, selectedTile.GridPositionX, selectedTile.GridPositionZ);
                PlaceMaterial(selectedTile, previewMaterialId);
                oldSelectedTile = null;
            }
        }

        private bool IsEnoughSpaceForObject(LevelObject obj)
        {
            var tiles = gridBase.GetTilesUsedByObject(obj);
            return tiles.All(tile => tile.IsEmpty() && !tile.BuildingIsBlocked);
        }

        private void RotateSelectedObject()
        {
            if (objectSelected && previewObject != null && Input.GetMouseButtonUp(1))
            {
                previewObject.ChangeRotation();
            }

            if (moving && moveObject != null && Input.GetMouseButtonUp(1))
            {
                moveObject.ChangeRotation();
            }
        }

        private void UpdateMousePosition()
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, Mathf.Infinity, 1 << LayerMask.NameToLayer("Grid")))
            {
                mousePosition = hit.point;
            }
        }

        #region UnityEvents

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            resourceManager = ResourceManager.GetInstance();
            gridBase = GridBase.GetInstance();
            manager = BuildManager.GetInstance();
            ui = InterfaceManager.GetInstance();
            Reset();
        }

        private void Update()
        {
            PlaceSelectedObject();
            PlaceSelectedMaterial();
            RotateSelectedObject();
            DeleteObjects();
            MoveObjects();
        }

        #endregion UnityEvents
    }
}