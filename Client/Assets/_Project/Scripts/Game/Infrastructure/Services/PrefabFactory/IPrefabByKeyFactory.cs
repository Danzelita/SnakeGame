using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.Infrastructure.Services.PrefabFactory
{
    public interface IPrefabByKeyFactory
    {
        UniTask<TComponent> InstantiateByKey<TComponent>(string key, Vector3 position, Quaternion rotation, Transform parent);
    }
}