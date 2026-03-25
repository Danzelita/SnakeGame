namespace _Project.Scripts.Game.Data
{
    [System.Serializable]
    public class DetailPositionsData
    {
        public string Id;
        public Vector2Data[] Ds;

        public DetailPositionsData(int size) => 
            Ds = new Vector2Data[size];
    }
}