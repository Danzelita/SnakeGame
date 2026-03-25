using _Project.Scripts.Game.Gameplay.Snakes.Core;
using UnityEngine;

namespace _Project.Scripts.Game.Gameplay.Snakes.Animation
{
    public class SnakeHeadAnimation : MonoBehaviour
    {
        [SerializeField] private Snake _snake;
        [SerializeField] private Animator _animator;
        
        private const string Collect = "Collect";

        private void OnEnable() =>
            _snake.OnCollect += () => 
                _animator.SetTrigger(Collect);
    }
}