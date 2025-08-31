using System;

namespace BuildEditor
{
    [Serializable]
    public class Storage
    {
        public int GridPositionX;
        public int GridPositionZ;
        public string Id;
        public int Rotations;
        public Type ObjectType;

        public Storage(Storage.Type type, string id, int gridPositionX, int gridPositionZ, int rotations = 0)
        {
            ObjectType = type;
            Id = id;
            GridPositionX = gridPositionX;
            GridPositionZ = gridPositionZ;
            Rotations = rotations;
        }

        public enum Type { LevelObject = 1, Material = 2 };
    }
}