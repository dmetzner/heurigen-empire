using UnityEngine;

namespace BuildEditor
{
    public class FixedMapBuilder : MonoBehaviour
    {
        public GameObject HouseFacadeContainer;
        public GameObject KitchenContainer;

        public Material BorderTileMaterial;

        private GridBase gridBase;
        private Creator creator;

        private void CreateHouseFacade(GridTile tile)
        {
            if (tile.GridPositionZ == 1 && tile.GridPositionX == gridBase.SizeX / 2 - 1)
            {
                PlaceFixedObject("Door", tile, 0, HouseFacadeContainer);
            }
            else if (tile.GridPositionX == 0 || tile.GridPositionX == gridBase.SizeX - 1 ||
                tile.GridPositionZ == 0 || tile.GridPositionZ == gridBase.SizeZ - 1)
            {
                tile.BuildingIsBlocked = true;
                tile.Renderer.material = BorderTileMaterial;
                tile.ModelVisualization.layer = LayerMask.NameToLayer("OutsideObject");
            }
            else if (tile.GridPositionX == 1 || tile.GridPositionX == gridBase.SizeX - 2 ||
                     tile.GridPositionZ == 1 || tile.GridPositionZ == gridBase.SizeZ - 2)
            {
                if (tile.GridPositionZ == 1 && tile.GridPositionX >= gridBase.SizeX / 2 - 1 && tile.GridPositionX < gridBase.SizeX / 2 - 1 + 4)
                {
                    return; // no walls in the door :D
                }
                PlaceFixedObject("Wall", tile, 0, HouseFacadeContainer);
            }
        }

        private void PlaceFixedObject(string id, GridTile tile, int rotations, GameObject parent)
        {
            var obj = creator.CreateLevelObject(id, tile, rotations);
            obj.IsFixed = true;
            obj.SetParent(parent);
            //if (parent == HouseFacadeContainer)
            //{
            //    obj.SetLayer("OutsideObject");
            //}
            creator.PlaceObject(obj);
        }

        private void CreateKitchen(GridTile tile)
        {
            if (tile.GridPositionX == 4 && tile.GridPositionZ == gridBase.SizeZ - 4)
            {
                PlaceFixedObject("GasStove", tile, 2, KitchenContainer);
            }
            else if (tile.GridPositionX == 2 && tile.GridPositionZ == gridBase.SizeZ - 4 ||
                     tile.GridPositionX == 6 && tile.GridPositionZ == gridBase.SizeZ - 4)
            {
                PlaceFixedObject("KitchenCabinet", tile, 2, KitchenContainer);
            }
            else if (tile.GridPositionX == 8 && tile.GridPositionZ == gridBase.SizeZ - 4)
            {
                PlaceFixedObject("Fridge", tile, 2, KitchenContainer);
            }
            else if (tile.GridPositionX == 10 && (tile.GridPositionZ == gridBase.SizeZ - 3 ||
                                                  tile.GridPositionZ == gridBase.SizeZ - 4 ||
                                                 tile.GridPositionZ == gridBase.SizeZ - 5 ||
                                                 tile.GridPositionZ == gridBase.SizeZ - 6 ||
                                                 tile.GridPositionZ == gridBase.SizeZ - 7 ||
                                                 tile.GridPositionZ == gridBase.SizeZ - 8 ||
                                                 tile.GridPositionZ == gridBase.SizeZ - 9) ||
                     tile.GridPositionZ == gridBase.SizeZ - 9 && (tile.GridPositionX == 2 ||
                                                                  tile.GridPositionX == 3 ||
                                                                  tile.GridPositionX == 4 ||
                                                                  tile.GridPositionX == 5 ||
                                                                  tile.GridPositionX == 6 ||
                                                                  tile.GridPositionX == 7))
            {
                PlaceFixedObject("Wall", tile, 0, KitchenContainer);
            }
            else if (tile.GridPositionX == 4 && tile.GridPositionZ == gridBase.SizeZ - 8 ||
                     tile.GridPositionX == 6 && tile.GridPositionZ == gridBase.SizeZ - 8)
            {
                PlaceFixedObject("KitchenCabinet", tile, 0, KitchenContainer);
            }
            else if (tile.GridPositionX == 2 && tile.GridPositionZ == gridBase.SizeZ - 8)
            {
                PlaceFixedObject("KitchenSink", tile, 0, KitchenContainer);
            }
        }

        private void CreateFixedMapLayout()
        {
            gridBase = GridBase.GetInstance();
            creator = Creator.GetInstance();

            foreach (var tile in gridBase.Grid)
            {
                CreateHouseFacade(tile);
                CreateKitchen(tile);
            }
        }

        private void Start()
        {
            var sessionManagement = SessionManagement.GetInstance();
            sessionManagement.SubscribeToGridLoadedEvent(CreateFixedMapLayout);
        }
    }
}