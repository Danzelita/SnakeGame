using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using _Project.Scripts.Game.Infrastructure.AssetManagement;
using _Project.Scripts.Game.Settings;
using _Project.Scripts.Game.Settings.Root;
using Cysharp.Threading.Tasks;
using NTC.Pool;
using Reflex.Extensions;
using Reflex.Injectors;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _Project.Scripts.Game.Infrastructure.Services.ObjectPool
{
    public class NightPoolService : IObjectPoolService, IDisposable
    {
        private readonly IAssetProvider _assetProvider;
        private readonly GameObject _rootObject;
        
        private readonly Dictionary<string, NightGameObjectPool> _pools = new();
        private readonly Dictionary<string, UniTaskCompletionSource> _poolCreationSources = new();
        
        public NightPoolService(IAssetProvider assetProvider)
        {
            _assetProvider = assetProvider;
            
            _rootObject = new GameObject("NightPool");
            Object.DontDestroyOnLoad(_rootObject);
            
            NightPool.GameObjectInstantiated.AddListener(OnObjectInstatiated);
        }

        public void Dispose() => 
            NightPool.GameObjectInstantiated.RemoveListener(OnObjectInstatiated);

        public async UniTask<TComponent> Get<TComponent>(
            PrefabSettings settings,
            Transform parent = null,
            bool worldPositionStays = false
        ) where TComponent : Component
        {
            if (_pools.ContainsKey(settings.AssetKey) == false)
            {
                await GetOrCreatePool(settings);
            }

            GameObject prefab = await GetPrefab(settings.AssetKey);
            return NightPool.Spawn(prefab, parent, worldPositionStays)
                .GetComponent<TComponent>();
        }
        
        private async UniTask GetOrCreatePool(PrefabSettings settings)
        {
            if (_pools.ContainsKey(settings.AssetKey))
                return;

            if (_poolCreationSources.TryGetValue(settings.AssetKey, out var source))
            {
                await source.Task;
                return;
            }

            var completionSource = new UniTaskCompletionSource();
            _poolCreationSources.Add(settings.AssetKey, completionSource);

            try
            {
                await CreatePool(settings);
                completionSource.TrySetResult();
            }
            catch (Exception ex)
            {
                completionSource.TrySetException(ex);
                throw;
            }
            finally
            {
                _poolCreationSources.Remove(settings.AssetKey);
            }
        }

        private async UniTask CreatePool(PrefabSettings settings)
        {
            GameObject poolObject = new($"Pool: {settings.AssetKey}");
            poolObject.transform.SetParent(_rootObject.transform);

            var pool = poolObject.AddComponent<NightGameObjectPool>();

            GameObject prefab = await GetPrefab(settings.AssetKey);

            pool.SetCapacity(settings.Capacity);
            pool.SetBehaviourOnCapacityReached(settings.BehaviourOnCapacityReached);
            pool.SetDespawnType(settings.DespawnType);
            pool.Init(prefab);

            _pools.Add(settings.AssetKey, pool);
        }

        private async UniTask<GameObject> GetPrefab(string settingsAssetKey) => 
            await _assetProvider.LoadAsync<GameObject>(settingsAssetKey);


        public void Release(GameObject instance) => 
            NightPool.Despawn(instance);

        private void OnObjectInstatiated(GameObject obj) => 
            GameObjectInjector.InjectObject(obj, obj.scene.GetSceneContainer());
    }
}