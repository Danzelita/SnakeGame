using UnityEngine;

namespace _Project.Scripts.Game.Settings.Root.Popups
{
    [CreateAssetMenu(fileName = "PopupSettings", menuName = "GameSettings/Popups/New Popup Settings")]
    public class PopupSettings : ScriptableObject
    {
        public string Type;
        public PrefabSettings PrefabSettings;
    }
}