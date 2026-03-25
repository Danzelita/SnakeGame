using UnityEngine;

namespace _Project.Scripts.Game.Gameplay.Snakes.Animation
{
    public class SnakeDeathParticle : MonoBehaviour
    {
        public void Init(Material material)
        {
            ParticleSystem particleSystem = GetComponent<ParticleSystem>();
            ParticleSystemRenderer renderer = particleSystem.GetComponent<ParticleSystemRenderer>();
            renderer.material = material;
        }
    }
}