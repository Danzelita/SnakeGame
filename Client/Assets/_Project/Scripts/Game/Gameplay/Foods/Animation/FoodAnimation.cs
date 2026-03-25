using _Project.Scripts.Game.Gameplay.Foods.Core;
using UnityEngine;

namespace _Project.Scripts.Game.Gameplay.Foods.Animation
{
    public class FoodAnimation : MonoBehaviour
    {
        [SerializeField] private Food _food;
        [SerializeField] private Animator _animator;

        private void OnEnable() => 
            _food.OnCollect += () => 
                _animator.SetTrigger("Collect");
    }
}