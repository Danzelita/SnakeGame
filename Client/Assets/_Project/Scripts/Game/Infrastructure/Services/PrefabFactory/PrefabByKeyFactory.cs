using _Project.Scripts.Game.Infrastructure.AssetManagement;
using Cysharp.Threading.Tasks;
using Reflex.Core;
using Reflex.Extensions;
using Reflex.Injectors;
using UnityEngine;

namespace _Project.Scripts.Game.Infrastructure.Services.PrefabFactory
{
    public class PrefabByKeyFactory : IPrefabByKeyFactory
    {
        private readonly IAssetProvider _assetProvider;

        public PrefabByKeyFactory(IAssetProvider assetProvider)
        {
            _assetProvider = assetProvider;
        }

        public async UniTask<TComponent> InstantiateByKey<TComponent>(string key, Vector3 position, Quaternion rotation,
            Transform parent)
        {
            GameObject prefab = await _assetProvider.LoadAsync<GameObject>(key);
            GameObject newGameObject = Object.Instantiate(prefab, position, rotation, parent);
            
            GameObjectInjector.InjectObject(newGameObject, newGameObject.scene.GetSceneContainer());
            return newGameObject.GetComponent<TComponent>();
        }
    }
}