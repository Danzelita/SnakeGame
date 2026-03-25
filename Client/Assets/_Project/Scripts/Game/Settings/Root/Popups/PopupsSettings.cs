using UnityEngine;

namespace _Project.Scripts.Game.Settings.Root.Popups
{
    [CreateAssetMenu(fileName = "PopupsSettings", menuName = "GameSettings/Popups/New Popups Settings")]
    public class PopupsSettings : ScriptableObject
    {
        public PopupSettings[] PopupSettings;
    }
}