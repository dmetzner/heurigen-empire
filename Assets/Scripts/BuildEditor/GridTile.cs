using UnityEngine;

namespace BuildEditor
{
    public class GridTile
    {
        public bool BuildingIsBlocked;

        public GridTile(int gridPositionX, int gridPositionZ, GameObject modelVisualization)
        {
            Initialize(gridPositionX, gridPositionZ, modelVisualization);
        }

        public MeshRenderer Renderer { get; private set; }
        public GameObject ModelVisualization { get; private set; }
        public int GridPositionX { get; private set; }
        public int GridPositionZ { get; private set; }
        public LevelObject PlacedObject { get; private set; }

        public Vector3 GetPosition()
        {
            return ModelVisualization.transform.position;
        }

        public Vector3 GetWorldPosition()
        {
            return GetPosition() - (Renderer.bounds.size / 2);
        }

        public bool IsEmpty()
        {
            return PlacedObject == null;
        }

        public void PlaceObject(LevelObject obj)
        {
            PlacedObject = obj;
        }

        public void RemovePlacedObject()
        {
            PlacedObject = null;
        }

        private void Initialize(int gridPositionX, int gridPositionZ, GameObject modelVisualization)
        {
            ModelVisualization = modelVisualization;
            Renderer = ModelVisualization.GetComponentInChildren<MeshRenderer>();
            GridPositionX = gridPositionX;
            GridPositionZ = gridPositionZ;
        }
    }
}