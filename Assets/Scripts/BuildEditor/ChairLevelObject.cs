namespace BuildEditor
{
    public class ChairLevelObject : LevelObject
    {
        public bool Occupied;

        public ChairLevelObject()
        {
            this.IsChair = true;
        }
    }
}