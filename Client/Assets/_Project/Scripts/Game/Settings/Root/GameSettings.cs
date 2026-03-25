using _Project.Scripts.Game.Settings.Foods;
using _Project.Scripts.Game.Settings.Root.Popups;
using _Project.Scripts.Game.Settings.Root.Screens;
using _Project.Scripts.Game.Settings.Skins;
using UnityEngine;

namespace _Project.Scripts.Game.Settings.Root
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "GameSettings/New Game Settings")]
    public class GameSettings : ScriptableObject
    {
        public FoodsSettings FoodsSettings;
        public SkinsSettings SkinsSettings;
        public ScreensSettings ScreensSettings;
        public PopupsSettings PopupsSettings;
    }
}