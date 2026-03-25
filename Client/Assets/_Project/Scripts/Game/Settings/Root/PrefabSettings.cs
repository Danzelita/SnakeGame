using NTC.Pool;

namespace _Project.Scripts.Game.Settings.Root
{
    [System.Serializable]
    public class PrefabSettings
    {
        public string AssetKey;
        public ushort Capacity;
        public BehaviourOnCapacityReached BehaviourOnCapacityReached;
        public DespawnType DespawnType;
    }
}