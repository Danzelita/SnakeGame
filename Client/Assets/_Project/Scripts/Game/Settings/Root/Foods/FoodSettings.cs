using _Project.Scripts.Game.Gameplay.Foods.Core;
using UnityEngine;

namespace _Project.Scripts.Game.Settings.Foods
{
    [CreateAssetMenu(fileName = "FoodSettings", menuName = "GameSettings/Foods/New Food Settings")]
    public class FoodSettings : ScriptableObject
    {
        public FoodType Type = FoodType.None;
        public ushort Score;
        public Food Prefab;
    }
}