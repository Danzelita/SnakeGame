using _Project.Scripts.Gameplay.Foods.Core;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Foods.Animation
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