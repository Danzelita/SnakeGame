using _Project.Scripts.Game.Settings.Skins;
using UnityEngine;

namespace _Project.Scripts.Game.Gameplay.Snakes.Skins
{
    public class SkinDisplay : MonoBehaviour
    {
        [SerializeField] private MeshRenderer[] _meshRenderers;

        public void SetSkin(SkinSettings skinSettings)
        {
            foreach (MeshRenderer meshRenderer in _meshRenderers) 
                meshRenderer.material = skinSettings.Material;
        }
    }
}