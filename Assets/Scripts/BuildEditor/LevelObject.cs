using UnityEngine;

namespace BuildEditor
{
    public class LevelObject : MonoBehaviour
    {
        public int GridPositionX;
        public int GridPositionZ;
        public string Id;
        public int TileSizeX;
        public int TileSizeZ;
        public bool IsFixed;
        public bool IsChair;
        public bool IsBlockingLight = true;

        private const float RotateDegrees = 90;
        private GameObject model;
        private GridBase gridBase;

        public Bounds Bounds { get; private set; }

        public int AppliedRotations { get; private set; }

        public void SetParent(GameObject parent)
        {
            model.transform.SetParent(parent.transform);
        }

        public void SetLayer(string nameToLayer)
        {
            SetLayerRecursively(model, LayerMask.NameToLayer(nameToLayer));
        }

        public void Destroy()
        {
            Destroy(gameObject);
        }

        public void ChangeRotation()
        {
            var eulerAngles = transform.eulerAngles;
            eulerAngles += new Vector3(0, RotateDegrees, 0);
            transform.localRotation = Quaternion.Euler(eulerAngles);

            var tmp = TileSizeX;
            TileSizeX = TileSizeZ;
            TileSizeZ = tmp;

            AppliedRotations++;
            AppliedRotations %= Mathf.RoundToInt(360 / RotateDegrees);

            UpdatePosition();
        }

        public void Initialize(GridTile tile, int appliedRotations, GameObject vis)
        {
            Bounds = GetMaxBounds();
            UpdatePosition(tile);
            for (var i = 0; i < appliedRotations; i++)
            {
                ChangeRotation();
            }

            model = vis;
            AddHighlighter(model.transform);
        }

        public void UpdatePosition(GridTile tile)
        {
            GridPositionX = tile.GridPositionX;
            GridPositionZ = tile.GridPositionZ;
            UpdatePosition();
        }

        public void ToggleHighlighter(Transform t, bool status)
        {
            foreach (Transform child in t)
            {
                var r = child.GetComponent<MeshRenderer>();
                if (r != null)
                {
                    var h = child.gameObject.GetComponent<Highlighter>();
                    h.KeepHighlighted = status;
                    h.RemoveHighlighted = !status;
                }
                ToggleHighlighter(child, status);
            }
        }

        private static void SetLayerRecursively(GameObject obj, int newLayer)
        {
            if (null == obj)
            {
                return;
            }

            obj.layer = newLayer;

            foreach (Transform child in obj.transform)
            {
                if (null == child)
                {
                    continue;
                }
                SetLayerRecursively(child.gameObject, newLayer);
            }
        }

        private void AddHighlighter(Transform t)
        {
            foreach (Transform child in t)
            {
                var r = child.GetComponent<MeshRenderer>();
                if (r != null)
                {
                    child.gameObject.AddComponent<Highlighter>();
                }
                AddHighlighter(child);
            }
        }

        private void UpdatePosition()
        {
            var tile = gridBase.GetTile(GridPositionX, GridPositionZ);
            var position = tile.GetWorldPosition();
            position += new Vector3(
                gridBase.Offset * TileSizeX / 2,
                Bounds.size.y / 2,
                gridBase.Offset * TileSizeZ / 2
            );
            transform.position = position;
        }

        private Bounds GetMaxBounds()
        {
            var b = new Bounds(gameObject.transform.position, Vector3.zero);
            foreach (var r in gameObject.GetComponentsInChildren<Renderer>())
            {
                b.Encapsulate(r.bounds);
            }

            return b;
        }

        private void Awake()
        {
            gridBase = GridBase.GetInstance();
        }
    }
}