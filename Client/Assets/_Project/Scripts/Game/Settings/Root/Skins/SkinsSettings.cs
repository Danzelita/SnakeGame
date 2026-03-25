using UnityEngine;

namespace _Project.Scripts.Game.Settings.Skins
{
    [CreateAssetMenu(fileName = "SkinsSettings", menuName = "GameSettings/Skins/New Skins Settings")]
    public class SkinsSettings : ScriptableObject
    {
        public SkinSettings[] Skins;
    }
}