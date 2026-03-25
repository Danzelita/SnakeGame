using UnityEngine;

namespace _Project.Scripts.Game.Settings.Root.Screens
{
    [CreateAssetMenu(fileName = "ScreensSettings", menuName = "GameSettings/Screens/New Screens Settings")]
    public class ScreensSettings : ScriptableObject
    {
        public ScreenSettings[] ScreenSettings;
    }
}