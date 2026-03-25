using _Project.Scripts.Game.Settings;
using _Project.Scripts.Game.Settings.Root;
using Cysharp.Threading.Tasks;
using UnityEngine;

using Reflex.Pooling;

namespace _Project.Scripts.Game.Infrastructure.Services.ObjectPool
{
    public class TestPool : IObjectPoolService
    {
        public UniTask<TComponent> Get<TComponent>(PrefabSettings prefabSettings, Transform parent = null, bool worldPositionStays = false) where TComponent : Component
        {
            
            throw new System.NotImplementedException();
        }

        public void Release(GameObject instance)
        {
            throw new System.NotImplementedException();
        }
    }
}