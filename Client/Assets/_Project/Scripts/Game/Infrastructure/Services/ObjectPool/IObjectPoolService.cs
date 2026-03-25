using _Project.Scripts.Game.Settings;
using _Project.Scripts.Game.Settings.Root;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.Infrastructure.Services.ObjectPool
{
    public interface IObjectPoolService
    {
        UniTask<TComponent> Get<TComponent>(PrefabSettings prefabSettings, Transform parent = null, bool worldPositionStays = false) where TComponent : Component;

        void Release(GameObject instance);
    }
}