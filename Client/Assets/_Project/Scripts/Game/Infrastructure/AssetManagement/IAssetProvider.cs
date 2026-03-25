using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace _Project.Scripts.Game.Infrastructure.AssetManagement
{
    public interface IAssetProvider
    {
        UniTask InitializeAsync();
        UniTask<T> LoadAsync<T>(AssetReference monsterDataPrefabReference) where T : class;
        void Cleanup();
        UniTask<T> LoadAsync<T>(string address) where T : class;
    }
}