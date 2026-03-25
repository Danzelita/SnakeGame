using UnityEngine;

namespace _Project.Scripts.Game.Settings.Root.Screens
{
    [CreateAssetMenu(fileName = "ScreenSettings", menuName = "GameSettings/Screens/New Screen Settings")]
    public class ScreenSettings : ScriptableObject
    {
        public string Type;
        public PrefabSettings PrefabSettings;
    }
}